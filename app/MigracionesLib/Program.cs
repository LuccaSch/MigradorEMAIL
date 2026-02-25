using System;
using System.IO;
using MigradorEml.Adapters.Readers;
using MigradorEml.Adapters.Sources;
using MigradorEml.Adapters.Targets;
using MigradorEml.Contracts.Interfaces;
using MigradorEml.Infrastructure;
using MigradorEml.Services;
using MigradorEml.Utils;

namespace MigradorEml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new ConsoleLogger();

            try
            {
                // =============================
                // PARSEO DE ARGUMENTOS
                // =============================
                string sourceDir = null;
                string destinationDir = null;

                for (int i = 0; i < args.Length; i++)
                {
                    switch (args[i])
                    {
                        case "-s":
                            if (i + 1 < args.Length)
                                sourceDir = args[++i];
                            break;

                        case "-d":
                            if (i + 1 < args.Length)
                                destinationDir = args[++i];
                            break;
                    }
                }

                // =============================
                // VALORES POR DEFECTO
                // =============================
                sourceDir ??= Directory.GetCurrentDirectory();
                destinationDir ??= Directory.GetCurrentDirectory();

                if (!Directory.Exists(sourceDir))
                    throw new DirectoryNotFoundException(
                        $"El directorio de origen no existe: {sourceDir}");

                if (!Directory.Exists(destinationDir))
                    throw new DirectoryNotFoundException(
                        $"El directorio de origen no existe: {destinationDir}");

                // =============================
                // RUTAS DE SALIDA
                // =============================
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

                string resultDir = Path.Combine(destinationDir, timestamp);
                Directory.CreateDirectory(resultDir);


                string pstFileName = $"Migracion_{timestamp}.pst";
                string pstPath = Path.Combine(resultDir, pstFileName);

                logger.Info("Tipo de migracion seleccionada EML → PST");
                logger.Info($"Origen de migracion  : {sourceDir}");
                logger.Info($"Destino de migracion : {pstPath}");

                // =============================
                // DEPENDENCIAS
                // =============================
                var source = new EmlMailSource(sourceDir);
                var reader = new EmlMailReader();
                var target = new OutlookPstTarget(pstPath);
                var progress = new ConsoleProgressReporter();

                // =============================
                // TEMP STORAGE (LIFECYCLE CONTROLADO)
                // =============================
                using ITempStorage tempStorage = new FileSystemTempStorage();

                var service = new MigrationService(
                    source,
                    reader,
                    target,
                    logger,
                    progress,
                    tempStorage
                );

                // =============================
                // EJECUCIÓN
                // =============================
                service.Execute();

                logger.Info("Migración finalizada con exito");
            }
            catch (Exception ex)
            {
                logger.Error("Error fatal durante la migración",ex);
            }
        }
    }
}
