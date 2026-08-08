# Simulación Monte-Carlo de epidemias (modelo SIR)

Proyecto para la materia de Programación Paralela. Simula la propagación de una epidemia sobre una grilla 2-D usando un modelo SIR (Susceptible – Infectado – Recuperado, con un estado adicional de Muerto), y compara una versión secuencial contra una versión paralela para medir la ganancia de rendimiento.

## Estructura del proyecto

- **Backend/** – versión secuencial del simulador (`SimuladorSecuencial.cs`), usada como referencia de tiempo y para validar que el modelo se comporta correctamente antes de paralelizar.
- **Simulador Paralelo/** – versión paralela (`SimuladorParalelo.cs`), con `Parallel.For` y reducción paralela de estadísticas.
- **Frontend/** – aplicación de Windows Forms que corre ambas versiones lado a lado y las anima en pantalla.

## El modelo

Cada persona ocupa una celda de una grilla y puede estar en uno de cuatro estados:

- **Susceptible (S)** – puede contagiarse.
- **Infectado (I)** – contagia a sus vecinos y puede recuperarse o morir.
- **Recuperado (R)** – ya no se contagia ni contagia.
- **Muerto (M)** – estado final.

En cada día se recorre la grilla completa. Una persona Susceptible con `n` vecinos infectados (de los 8 vecinos alrededor, vecindad de Moore) tiene una probabilidad de contagiarse de:

```
P(contagio) = 1 − (1 − p)^n
```

donde `p` es la probabilidad de contagio por contacto individual (0.25 en nuestras pruebas). Esta fórmula viene de tratar cada contacto con un vecino infectado como un evento independiente: `(1 − p)^n` es la probabilidad de *no* contagiarse con ninguno de los `n` contactos, así que su complemento es la probabilidad de sí contagiarse.

Una persona Infectada, cada día, tiene probabilidad `ProbMuerte` de morir y `ProbRecuperacion` de recuperarse (0.02 y 0.10 respectivamente); si no ocurre ninguna de las dos, sigue infectada al día siguiente.

### Número de reproducción básico (R0)

Como estimación teórica, calculamos:

```
R0 = vecinos_promedio × ProbContagio × duración_infecciosa_promedio
```

donde `duración_infecciosa_promedio = 1 / (ProbRecuperacion + ProbMuerte)`, es decir, cuántos días se espera que una persona permanezca infectada antes de salir de ese estado (por recuperación o muerte). Con `vecinos_promedio = 8` (vecindad de Moore) y los parámetros usados, esto da una idea de si la epidemia crece o se extingue, aunque el comportamiento real de la simulación depende también de la densidad de infectados en cada zona de la grilla.

## Por qué se puede paralelizar

Cada día, para decidir el nuevo estado de una celda solo hace falta leer la grilla del día anterior (`grillaActual`), que no cambia mientras se procesa ese día — los resultados se van escribiendo en una grilla separada (`grillaSiguiente`), y al final del día se intercambian las dos referencias. Como ninguna celda depende de un cambio que ocurra el mismo día, procesar distintas filas de la grilla en distintos hilos no genera condiciones de carrera: cada hilo puede leer libremente las filas vecinas sin que otro hilo las esté modificando al mismo tiempo. Por eso no hizo falta manejar "ghost-cells" como copias separadas — la propia inmutabilidad de `grillaActual` durante el día cumple esa función.

La versión paralela usa `Parallel.For` sobre las filas de la grilla, con `Random.Shared` (el generador de números aleatorios thread-safe de .NET) en lugar de una instancia compartida de `Random`, que no es segura entre hilos.

Para las estadísticas del día (conteo de S, I, R, M) se usa una reducción paralela: cada hilo cuenta sobre un acumulador local (`int[4]`), y al terminar se combinan todos los acumuladores locales con `Interlocked.Add`. Esto evita que dos hilos incrementen el mismo contador global al mismo tiempo.

## Resultados de rendimiento

Pruebas hechas sobre una grilla de 1000×1000 celdas (1 millón de personas), corriendo 100 días:

| Configuración | Tiempo | Speedup vs. secuencial |
|---|---|---|
| Secuencial | 5,287 ms | 1.00x (referencia) |
| Paralelo, 1 hilo | 6,880 ms | 0.77x |
| Paralelo, 2 hilos | 4,027 ms | 1.31x |
| Paralelo, 4 hilos | 3,147 ms | 1.68x |
| Paralelo, 8 hilos | 3,183 ms | 1.66x |

*(Máquina de prueba: procesador con soporte de 8 hilos lógicos.)*

*Los tiempos exactos pueden variar unos cientos de milisegundos entre ejecuciones según la carga del sistema en ese momento, pero el patrón se mantiene consistente entre corridas: el paralelo con 1 hilo por debajo del secuencial, el mayor salto entre 1 y 4 hilos, y un estancamiento del speedup entre 4 y 8 hilos.*

### Lectura de los resultados

Con 1 solo hilo, la versión paralela queda por debajo del secuencial (0.77x). Esto no es un error: `Parallel.For` tiene un costo fijo de planificación de tareas que la versión secuencial simplemente no paga, así que con un único hilo ese overhead solo resta.

A partir de 2 hilos sí se nota una mejora real, y el mayor salto se da entre 1 y 4 hilos. Sin embargo, entre 4 y 8 hilos el speedup prácticamente no cambia (1.68x → 1.66x), quedando bastante lejos de un speedup ideal de 8x. Dos razones probables:

1. **Ley de Amdahl** — hay partes del trabajo que no se paralelizan (el intercambio de grillas, la sincronización de `Interlocked` en la reducción de estadísticas), y esa porción secuencial limita cuánto se puede acelerar sin importar cuántos hilos se agreguen.
2. **Ancho de banda de memoria** — cada celda hace pocas operaciones aritméticas pero varios accesos a memoria (leer 8 vecinos por celda), y con 1 millón de celdas la grilla no cabe en caché. Es probable que a partir de cierto número de hilos el cuello de botella deje de ser la CPU y pase a ser la velocidad con la que la memoria RAM puede entregar datos a todos los núcleos a la vez.

## Cómo correr el proyecto

1. Abrir `Simulacion epidemia.sln` en Visual Studio.
2. Para ver la animación comparativa: establecer **Frontend** como proyecto de inicio y ejecutar (F5). Se abre una ventana con botón "Iniciar Simulación" y dos grillas lado a lado.
3. Para repetir las pruebas de rendimiento y regenerar el CSV: establecer **Simulador Paralelo** como proyecto de inicio y ejecutar. Corre primero una validación visual en una grilla chica (10×10) y después las pruebas de tiempo en 1000×1000, guardando los resultados en `resultados_speedup.csv`.

## Validación

Antes de escalar a la grilla grande, el modelo se probó en una grilla de 10×10 con pocos infectados iniciales. La infección se propaga de forma consistente con lo esperado: los focos iniciales de infectados (`I`) contagian a sus vecinos en los días siguientes, aparecen recuperados (`R`) y algunas muertes (`X`) conforme pasan los días, y en ningún momento un recuperado o un muerto vuelve a cambiar de estado.
