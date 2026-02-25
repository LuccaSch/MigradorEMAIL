using System;
using System.IO;
using MimeKit;
using MigradorEml.Contracts.Interfaces;
using MigradorEml.Model.Data;

namespace MigradorEml.Adapters.Readers
{
    public class EmlMailReader : IMailReader
    {
        private readonly string _tempDir;

        public EmlMailReader()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), ".MigradorEml");
            Directory.CreateDirectory(_tempDir);
        }

        // =========================================================
        // ENTRY POINT
        // Lee un .eml raíz y lo convierte en MailData
        // =========================================================
        public MailData Read(string source)
        {
            if (!File.Exists(source))
                throw new FileNotFoundException("Archivo EML no encontrado", source);

            var message = MimeMessage.Load(source);

            var mail = CreateBaseMail(message);
            mail.Source = source;

            ParseMimeMessage(message, mail);

            return mail;
        }

        // =========================================================
        // Crea un MailData COMPLETO desde un MimeMessage
        // (headers + direcciones + metadata)
        // =========================================================
        private MailData CreateBaseMail(MimeMessage message)
        {
            var mail = new MailData
            {
                MessageId = message.MessageId,
                Subject = message.Subject,
                From = message.From.ToString(),
                SentDate = message.Date != DateTimeOffset.MinValue
                    ? DateTime.SpecifyKind(
                        message.Date.UtcDateTime,
                        DateTimeKind.Utc)
                    : (DateTime?)null
            };

            foreach (var m in message.To.Mailboxes)
                mail.To.Add(m.ToString());

            foreach (var m in message.Cc.Mailboxes)
                mail.Cc.Add(m.ToString());

            foreach (var m in message.Bcc.Mailboxes)
                mail.Bcc.Add(m.ToString());

            return mail;
        }

        // =========================================================
        // PARSEO MIME (RECURSIVO REAL)
        // Procesa body, adjuntos e-mails anidados
        // =========================================================
        private void ParseMimeMessage(MimeMessage message, MailData mail)
        {
            // -------------------------
            // Threading (RV / References)
            // -------------------------
            if (!string.IsNullOrWhiteSpace(message.InReplyTo))
                mail.References.Add(message.InReplyTo);

            foreach (var r in message.References)
                if (!mail.References.Contains(r))
                    mail.References.Add(r);

            // -------------------------
            // Body
            // -------------------------
            mail.BodyText = message.TextBody ?? string.Empty;
            mail.BodyHtml = message.HtmlBody ?? string.Empty;

            // -------------------------
            // MIME PARTS
            // -------------------------
            foreach (var entity in message.BodyParts)
            {
                // ===== MAIL ADJUNTO (.eml dentro de otro mail) =====
                if (entity is MessagePart msgPart)
                {
                    // Tratamos el mail anidado como un mail completo
                    var nestedMail = CreateBaseMail(msgPart.Message);

                    ParseMimeMessage(msgPart.Message, nestedMail);

                    mail.NestedMails.Add(nestedMail);
                    continue;
                }

                // ===== ADJUNTO NORMAL =====
                if (entity is MimePart part && part.IsAttachment)
                {
                    SaveAttachment(part, mail, isInline: false);
                    continue;
                }

                // ===== INLINE (imagenes embebidas por CID) =====
                if (entity is MimePart inlinePart &&
                    !inlinePart.IsAttachment &&
                    !string.IsNullOrEmpty(inlinePart.ContentId))
                {
                    SaveAttachment(inlinePart, mail, isInline: true);
                }
            }
        }

        // =========================================================
        // Guarda adjuntos (inline y normales) en temp
        // =========================================================
        private void SaveAttachment(
            MimePart part,
            MailData mail,
            bool isInline)
        {
            var originalName = string.IsNullOrWhiteSpace(part.FileName)
                ? Guid.NewGuid().ToString()
                : part.FileName;

            var safeName = $"{Guid.NewGuid()}_{SanitizeFileName(originalName)}";

            var filePath = Path.Combine(_tempDir, safeName);

            using (var stream = File.Create(filePath))
            {
                part.Content.DecodeTo(stream);
            }

            mail.Attachments.Add(new AttachmentData
            {
                FileName = safeName,
                FilePath = filePath,
                ContentType = part.ContentType.MimeType,
                IsInline = isInline,
                ContentId = NormalizeCid(part.ContentId)
            });
        }

        //Helper para limpiar caracteres no válidos en nombres de archivos

        private static string SanitizeFileName(string fileName)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c, '_');
            }

            return fileName;
        }

        private static string NormalizeCid(string cid)
        {
            if (string.IsNullOrWhiteSpace(cid))
                return null;

            return cid.Trim('<', '>');
        }
    }
}
