namespace MigradorEml.Model.Data
{
    public class AttachmentData
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string ContentType { get; set; }

        // true = imagen embebida (cid)
        public bool IsInline { get; set; }

        // Content-ID normalizado (sin < >)
        public string ContentId { get; set; }
    }
}
