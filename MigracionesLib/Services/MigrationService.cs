using MigradorEml.Contracts.Interfaces;
using MigradorEml.Exceptions;
using MigradorEml.Model.Data;
using System;
using System.Collections.Generic;

namespace MigradorEml.Services
{
    public class MigrationService
    {
        private readonly IMailSource _source;
        private readonly IMailReader _reader;
        private readonly IMailTarget _target;
        private readonly ILogger _logger;
        private readonly IProgressReporter _progress;
        private readonly ITempStorage _temp;

        public MigrationService(
            IMailSource source,
            IMailReader reader,
            IMailTarget target,
            ILogger logger,
            IProgressReporter progress,
            ITempStorage temp
            )
        {
            _source = source;
            _reader = reader;
            _target = target;
            _logger = logger;
            _progress = progress;
            _temp = temp;
        }

        public void Execute(){
            try{
                _logger.Info("Iniciando migración de correos.");

                _target.Initialize();

                // Materializamos para evitar dobles lecturas
                List<string> sources = new List<string>(_source.GetMails());

                int total = sources.Count;
                _progress.Start(total);

                _logger.Info($"Se detectaron {total} correos a migrar.");

                int processed = 0;

                foreach (string source in sources)
                {
                    try
                    {
                        MailData mail = _reader.Read(source);
                        _target.SaveMail(mail);
                    }
                    catch (CleanupException ex)
                    {
                        _logger.Warning($"{ex}");
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Error migrando mail: {source}", ex);
                    }
                    finally
                    {
                        processed++;
                        _progress.Report(processed);
                    }
                }


                _target.FinalizeTarget();

                _progress.Finish();

                _logger.Info("Migración finalizada.");
            }
            finally{
                _temp.Cleanup();
            }
        }
    }
}
