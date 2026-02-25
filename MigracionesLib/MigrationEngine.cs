using System;
using System.IO;
using MigradorEml.Adapters.Readers;
using MigradorEml.Adapters.Sources;
using MigradorEml.Adapters.Targets;
using MigradorEml.Contracts.Interfaces;
using MigradorEml.Infrastructure;
using MigradorEml.Model.DTO;
using MigradorEml.Model.Enum;
using MigradorEml.Services;

namespace MigradorEml
{
    public class MigrationEngine
    {
        public void Run(MigrationSpecificationDto migration)
        {
            if (migration == null)
                throw new ArgumentNullException(nameof(migration));

            ILogger logger = migration.Logger;
            IProgressReporter progress = migration.ProgressReporter;
            string sourceDir = migration.SourceDir;
            string destinationDir = migration.DestinationDir;
            ConversionTypeEnum conversionType = migration.ConversionType;

            if (!Directory.Exists(sourceDir))
                throw new DirectoryNotFoundException(
                    $"El directorio de origen no existe: {sourceDir}");

            if (!Directory.Exists(destinationDir))
                throw new DirectoryNotFoundException(
                    $"El directorio de destino no existe: {destinationDir}");

            IMailSource source;
            IMailReader reader;
            IMailTarget target;

            logger.Info($"Tipo de migración seleccionada: {conversionType}");
            logger.Info($"Origen: {sourceDir}");

            switch (conversionType)
            {
                case ConversionTypeEnum.EmlToPst:

                    string pstFileName = "Migracion_EML-PST.pst";
                    string pstPath = Path.Combine(destinationDir, pstFileName);

                    logger.Info($"Destino: {pstPath}");

                    source = new EmlMailSource(sourceDir);
                    reader = new EmlMailReader();
                    target = new OutlookPstTarget(pstPath);

                    break;

                default:
                    throw new NotSupportedException(
                        $"No se encontró la conversión seleccionada: {conversionType}");
            }

            using (ITempStorage tempStorage = new FileSystemTempStorage())
            {
                var service = new MigrationService(
                    source,
                    reader,
                    target,
                    logger,
                    progress,
                    tempStorage
                );

                service.Execute();
            }

            logger.Info("Migración finalizada con éxito.");
        }
    }
}
