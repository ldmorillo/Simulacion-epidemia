using Backend;
using System.Diagnostics;

namespace Frontend
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            //  prueba temporal 
            var sim = new SimuladorSecuencial(filas: 20, columnas: 20);
            sim.InicializarPoblacionAleatoria(0.05);
            var resultados = sim.EjecutarSimulacion(30);

            foreach (var d in resultados)
            {
                Debug.WriteLine($"Día {d.Dia}: S={d.Susceptibles} I={d.Infectados} R={d.Recuperados} M={d.Muertos} (Acum={d.InfectadosAcumulados})");
            }
            //  fin prueba temporal

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
