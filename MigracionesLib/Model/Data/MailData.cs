using System;
using System.Collections.Generic;

namespace MigradorEml.Model.Data
{
    public class MailData
    {
        // =========================
        // Origen
        // =========================
        public string Source { get; set; }   // Path del .eml si existe

        // =========================
        // Identificación / threading
        // =========================
        public string MessageId { get; set; }
        public List<string> References { get; set; } = new List<string>();

        // =========================
        // Direcciones
        // =========================
        public string From { get; set; }
        public List<string> To { get; set; } = new List<string>();
        public List<string> Cc { get; set; } = new List<string>();
        public List<string> Bcc { get; set; } = new List<string>();

        // =========================
        // Metadata
        // =========================
        public string Subject { get; set; }
        public DateTime? SentDate { get; set; }

        // =========================
        // Body
        // =========================
        public string BodyText { get; set; }
        public string BodyHtml { get; set; }

        // =========================
        // Adjuntos
        // =========================
        public List<AttachmentData> Attachments { get; set; } = new List<AttachmentData>();

        // =========================
        // Mails adjuntos (RECURSIVO)
        // =========================
        public List<MailData> NestedMails { get; set; } = new List<MailData>();

        public bool HasAttachments => Attachments.Count > 0;
    }
}
