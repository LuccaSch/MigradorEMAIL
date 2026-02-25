using MigradorEml.Contracts.Interfaces;
using System;
using MigradorEml.Model.Enum;

namespace MigradorEml.Model.DTO
{
    public class MigrationSpecificationDto
    {
        public string SourceDir { get; }
        public string DestinationDir { get; }
        public ConversionTypeEnum ConversionType { get; }
        public ILogger Logger { get; }
        public IProgressReporter ProgressReporter { get; }

        public MigrationSpecificationDto(
            string sourceDir,
            string destinationDir,
            ConversionTypeEnum conversionType,
            ILogger logger = null,
            IProgressReporter progressReporter = null,
            string timeStamp = null)
        {
            if (string.IsNullOrWhiteSpace(sourceDir))
                throw new ArgumentException("SourceDir es obligatorio");

            if (string.IsNullOrWhiteSpace(destinationDir))
                throw new ArgumentException("DestinationDir es obligatorio");

            SourceDir = sourceDir;
            DestinationDir = destinationDir;
            ConversionType = conversionType;

            Logger = logger ?? new NullLogger();
            ProgressReporter = progressReporter ?? new NullProgressReporter();
        }
    }

    public class NullLogger : ILogger
    {
        public void Info(string message) { }

        public void Warning(string message) { }

        public void Error(string message) { }

        public void Error(string message, System.Exception ex) { }
    }

    public class NullProgressReporter : IProgressReporter
    {
        public void Start(int total) { }

        public void Report(int processed) { }

        public void Finish() { }
    }
}