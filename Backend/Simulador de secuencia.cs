using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend
{
    public class SimuladorSecuencial
    {
        public int Filas { get; }
        public int Columnas { get; }

        private byte[,] grillaActual;
        private byte[,] grillaSiguiente;

        public double ProbContagio { get; set; } = 0.25;
        public double ProbRecuperacion { get; set; } = 0.10;
        public double ProbMuerte { get; set; } = 0.02;

        private readonly Random random = new();

        private int infectadosAcumulados = 0;

        public SimuladorSecuencial(int filas = 1000, int columnas = 1000)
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
                    if (random.NextDouble() < porcentajeInfectadosInicial)
                        grillaActual[r, c] = (byte)PersonaEstado.Infectado;
                    else
                        grillaActual[r, c] = (byte)PersonaEstado.Susceptible;
                }
            }

            // Los infectados iniciales cuentan como parte de los infectados acumulados
            infectadosAcumulados = 0;
            for (int r = 0; r < Filas; r++)
                for (int c = 0; c < Columnas; c++)
                    if (grillaActual[r, c] == (byte)PersonaEstado.Infectado)
                        infectadosAcumulados++;
        }

        public List<EstadisticaDia> EjecutarSimulacion(int dias = 365)
        {
            var historial = new List<EstadisticaDia>();

            // Día 0: estado inicial (después de InicializarPoblacionAleatoria)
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
            for (int r = 0; r < Filas; r++)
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
                                bool seContagia = random.NextDouble() > probNoContagiarse;
                                grillaSiguiente[r, c] = seContagia
                                    ? (byte)PersonaEstado.Infectado
                                    : (byte)PersonaEstado.Susceptible;
                                if (seContagia)
                                    infectadosAcumulados++;
                            }
                            else
                            {
                                grillaSiguiente[r, c] = (byte)PersonaEstado.Susceptible;
                            }
                            break;

                        case PersonaEstado.Infectado:
                            double tiroDado = random.NextDouble();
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
            }

            IntercambiarGrillas();
        }

        private EstadisticaDia ContarEstadoActual(int dia)
        {
            int s = 0, i = 0, r = 0, m = 0;

            for (int fr = 0; fr < Filas; fr++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    switch ((PersonaEstado)grillaActual[fr, c])
                    {
                        case PersonaEstado.Susceptible: s++; break;
                        case PersonaEstado.Infectado: i++; break;
                        case PersonaEstado.Recuperado: r++; break;
                        case PersonaEstado.Muerto: m++; break;
                    }
                }
            }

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

        public void ImprimirGrilla()
        {
            for (int r = 0; r < Filas; r++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    char simbolo = (PersonaEstado)grillaActual[r, c] switch
                    {
                        PersonaEstado.Susceptible => '.',
                        PersonaEstado.Infectado => 'I',
                        PersonaEstado.Recuperado => 'R',
                        PersonaEstado.Muerto => 'X',
                        _ => '?'
                    };
                    Console.Write(simbolo);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    public struct EstadisticaDia
    {
        public int Dia;
        public int Susceptibles;
        public int Infectados;
        public int Recuperados;
        public int Muertos;
        public int InfectadosAcumulados;
    }
}
