using System;
using MigradorEml.Contracts.Interfaces;

namespace MigradorEml.Utils
{
    public class ConsoleProgressReporter : IProgressReporter
    {
        private int _total;
        private ProgressBar _progressBar;

        public ConsoleProgressReporter()
        {
            _progressBar = new ProgressBar(20);
        }

        public void Start(int total)
        {
            _total = total;
        }

        public void Report(int processed)
        {
            if (_total == 0) return;

            int porcentaje = (processed * 100) / _total;
            _progressBar.MostrarProgreso(porcentaje);
        }

        public void Finish()
        {
            _progressBar.MostrarProgreso(100);
        }


        //-------------------------------------
        // Clase Interna
        //-------------------------------------

        private class ProgressBar
        {
            private readonly int _totalCasillas;
            private int _porcentajeActual = -1;

            public ProgressBar(int totalCasillas)
            {
                _totalCasillas = totalCasillas;
            }

            public void MostrarProgreso(int porcentaje)
            {
                if (porcentaje < 0) porcentaje = 0;
                if (porcentaje > 100) porcentaje = 100;

                if (_porcentajeActual == porcentaje)
                    return;

                _porcentajeActual = porcentaje;

                int casillasLlenas = (porcentaje * _totalCasillas) / 100;

                string result = "[";

                for (int i = 0; i < _totalCasillas; i++)
                {
                    result += i < casillasLlenas ? "■" : "-";
                }

                result += "]";

                Console.Write($"\r{result} {porcentaje}%");

                if (porcentaje == 100)
                    Console.WriteLine();
            }
        }
    }
}
