using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Backend;

namespace Simulador_Paralelo
{
    public class SimuladorParalelo
    {
        public int Filas { get; }
        public int Columnas { get; }

        private byte[,] grillaActual;
        private byte[,] grillaSiguiente;

        public double ProbContagio { get; set; } = 0.25;
        public double ProbRecuperacion { get; set; } = 0.10;
        public double ProbMuerte { get; set; } = 0.02;

        // Propiedad para controlar la cantidad de hilos en las pruebas de escalabilidad (Strong Scaling)
        public int MaxGradoParalelismo { get; set; } = Environment.ProcessorCount;

        private int infectadosAcumulados = 0;

        public SimuladorParalelo(int filas = 1000, int columnas = 1000)
        {
            Filas = filas;
            Columnas = columnas;
            grillaActual = new byte[filas, columnas];
            grillaSiguiente = new byte[filas, columnas];
        }

        public void InicializarPoblacionAleatoria(double porcentajeInfectadosInicial = 0.001)
        {
            for (int r = 0; r < Filas; r++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    if (Random.Shared.NextDouble() < porcentajeInfectadosInicial)
                        grillaActual[r, c] = (byte)PersonaEstado.Infectado;
                    else
                        grillaActual[r, c] = (byte)PersonaEstado.Susceptible;
                }
            }

            infectadosAcumulados = 0;
            for (int r = 0; r < Filas; r++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    if (grillaActual[r, c] == (byte)PersonaEstado.Infectado)
                        infectadosAcumulados++;
                }
            }
        }

        public List<EstadisticaDia> EjecutarSimulacion(int dias = 365)
        {
            var historial = new List<EstadisticaDia>();
            historial.Add(ContarEstadoActual(0));

            for (int dia = 1; dia <= dias; dia++)
            {
                ProcesarDia();
                historial.Add(ContarEstadoActual(dia));
            }

            return historial;
        }

        public void ProcesarDia()
        {
            //  asignacion para la configuración con la cantidad máxima de hilos a usar
            var opciones = new ParallelOptions
            {
                MaxDegreeOfParallelism = MaxGradoParalelismo
            };

            // División del trabajo en paralelo por filas con lecturas seguras en bordes (Ghost-Cells)
            Parallel.For(0, Filas, opciones, r =>
            {
                for (int c = 0; c < Columnas; c++)
                {
                    byte estadoActual = grillaActual[r, c];

                    switch ((PersonaEstado)estadoActual)
                    {
                        case PersonaEstado.Susceptible:
                            int infectadosAlrededor = ContarVecinosInfectados(r, c);
                            if (infectadosAlrededor > 0)
                            {
                                double probNoContagiarse = Math.Pow(1.0 - ProbContagio, infectadosAlrededor);
                                bool seContagia = Random.Shared.NextDouble() > probNoContagiarse;
                                grillaSiguiente[r, c] = seContagia
                                    ? (byte)PersonaEstado.Infectado
                                    : (byte)PersonaEstado.Susceptible;

                                if (seContagia)
                                    Interlocked.Increment(ref infectadosAcumulados);
                            }
                            else
                            {
                                grillaSiguiente[r, c] = (byte)PersonaEstado.Susceptible;
                            }
                            break;

                        case PersonaEstado.Infectado:
                            double tiroDado = Random.Shared.NextDouble();
                            if (tiroDado < ProbMuerte)
                                grillaSiguiente[r, c] = (byte)PersonaEstado.Muerto;
                            else if (tiroDado < ProbMuerte + ProbRecuperacion)
                                grillaSiguiente[r, c] = (byte)PersonaEstado.Recuperado;
                            else
                                grillaSiguiente[r, c] = (byte)PersonaEstado.Infectado;
                            break;

                        case PersonaEstado.Recuperado:
                        case PersonaEstado.Muerto:
                            grillaSiguiente[r, c] = estadoActual;
                            break;
                    }
                }
            });

            IntercambiarGrillas();
        }

        //  Reducción paralela de estadísticas (hito 3) 
        private EstadisticaDia ContarEstadoActual(int dia)
        {
            int s = 0, i = 0, r = 0, m = 0;

            Parallel.For(0, Filas,
                () => new int[4], // acumulador local por hilo: [S, I, R, M]
                (fila, loopState, local) =>
                {
                    for (int c = 0; c < Columnas; c++)
                    {
                        switch ((PersonaEstado)grillaActual[fila, c])
                        {
                            case PersonaEstado.Susceptible: local[0]++; break;
                            case PersonaEstado.Infectado: local[1]++; break;
                            case PersonaEstado.Recuperado: local[2]++; break;
                            case PersonaEstado.Muerto: local[3]++; break;
                        }
                    }
                    return local;
                },
                local =>
                {
                    Interlocked.Add(ref s, local[0]);
                    Interlocked.Add(ref i, local[1]);
                    Interlocked.Add(ref r, local[2]);
                    Interlocked.Add(ref m, local[3]);
                });

            return new EstadisticaDia
            {
                Dia = dia,
                Susceptibles = s,
                Infectados = i,
                Recuperados = r,
                Muertos = m,
                InfectadosAcumulados = infectadosAcumulados
            };
        }

        //  Cálculo de R0 teórico (hito 3) 
        public double CalcularR0Teorico()
        {
            
            const int vecinosPromedio = 8;
            double duracionInfecciosaPromedio = 1.0 / (ProbRecuperacion + ProbMuerte);
            return vecinosPromedio * ProbContagio * duracionInfecciosaPromedio;
        }

        private int ContarVecinosInfectados(int fila, int col)
        {
            int infectados = 0;
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;

                    int nr = fila + dr;
                    int nc = col + dc;

                    if (nr >= 0 && nr < Filas && nc >= 0 && nc < Columnas)
                    {
                        if (grillaActual[nr, nc] == (byte)PersonaEstado.Infectado)
                            infectados++;
                    }
                }
            }
            return infectados;
        }

        private void IntercambiarGrillas()
        {
            (grillaActual, grillaSiguiente) = (grillaSiguiente, grillaActual);
        }

        public byte[,] ObtenerGrilla() => grillaActual;
    }
}
