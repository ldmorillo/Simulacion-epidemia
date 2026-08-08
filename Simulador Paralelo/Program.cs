using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Backend;

namespace Simulador_Paralelo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  validacion de caso pequeño (hito 1) 
            Console.WriteLine("=== VALIDACIÓN: Simulación secuencial en grilla 10x10 ===\n");
            var simuladorPrueba = new SimuladorSecuencial(10, 10);
            simuladorPrueba.InicializarPoblacionAleatoria(0.05);

            Console.WriteLine("Día 0:");
            simuladorPrueba.ImprimirGrilla();

            for (int diaPrueba = 1; diaPrueba <= 10; diaPrueba++)
            {
                simuladorPrueba.ProcesarDia();
                Console.WriteLine($"Día {diaPrueba}:");
                simuladorPrueba.ImprimirGrilla();
            }

            Console.WriteLine("=== Fin de validación. Presiona una tecla para continuar con las pruebas de rendimiento ===");
            Console.ReadKey();
            Console.Clear();
            

            int filas = 1000;
            int columnas = 1000;
            int dias = 100;
            int[] hilos = { 1, 2, 4, 8 };
            double tiempoBase = 0;

            var csv = new StringBuilder();
            csv.AppendLine("Hilos,TiempoMs,Speedup");

            Console.WriteLine($"Prueba de Rendimiento SIR ({filas}x{columnas} celdas - {dias} dias)\n");

            Console.WriteLine("Ejecutando version SECUENCIAL (Backend)...");
            var simuladorSecuencial = new SimuladorSecuencial(filas, columnas);
            simuladorSecuencial.InicializarPoblacionAleatoria(0.001);
            var swSecuencial = Stopwatch.StartNew();
            for (int d = 0; d < dias; d++)
            {
                simuladorSecuencial.ProcesarDia();
            }
            swSecuencial.Stop();
            double tiempoSecuencialMs = swSecuencial.ElapsedMilliseconds;
            csv.AppendLine($"Secuencial,{tiempoSecuencialMs:F0},1.00");
            Console.WriteLine($"Secuencial\t{tiempoSecuencialMs:N0} ms\t\t1.00x (referencia)\n");

            Console.WriteLine("Hilos\t\tTiempo (ms)\tSpeedup vs Secuencial");
            Console.WriteLine("--------------------------------------------");

            foreach (int cantHilos in hilos)
            {
                var simulador = new SimuladorParalelo(filas, columnas)
                {
                    MaxGradoParalelismo = cantHilos
                };
                simulador.InicializarPoblacionAleatoria(0.001);

                var sw = Stopwatch.StartNew();
                simulador.EjecutarSimulacion(dias);
                sw.Stop();

                double ms = sw.ElapsedMilliseconds;

                if (cantHilos == 1)
                {
                    tiempoBase = ms;
                }

                double speedup = tiempoSecuencialMs / ms;

                Console.WriteLine($"{cantHilos}\t\t{ms:N0} ms\t\t{speedup:F2}x");
                csv.AppendLine($"{cantHilos},{ms:F0},{speedup:F2}");
            }

            Console.WriteLine("--------------------------------------------");

            string rutaCsv = Path.Combine(Directory.GetCurrentDirectory(), "resultados_speedup.csv");
            File.WriteAllText(rutaCsv, csv.ToString());
            Console.WriteLine($"\nCSV guardado en: {rutaCsv}");

            Console.WriteLine("\nPrueba finalizada. Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
