using MigradorEml.Contracts.Interfaces;
using MigradorEml.Exceptions;
using MigradorEml.Model.Data;
using System;
using System.IO;
using System.Runtime.InteropServices;
using Outlook = Microsoft.Office.Interop.Outlook;

namespace MigradorEml.Adapters.Targets
{
    public class OutlookPstTarget : IMailTarget
    {
        private readonly string _pstPath;
        private Outlook.Application _outlook;
        private Outlook.NameSpace _namespace;
        private Outlook.MAPIFolder _inbox;

        public OutlookPstTarget(string pstPath)
        {
            _pstPath = pstPath;
        }

        public void Initialize()
        {
            _outlook = new Outlook.Application();
            _namespace = _outlook.GetNamespace("MAPI");
            _namespace.Logon();

            _namespace.AddStore(_pstPath);

            foreach (Outlook.Store store in _namespace.Stores)
            {
                if (string.Equals(store.FilePath, _pstPath, StringComparison.OrdinalIgnoreCase))
                {
                    _inbox = store.GetRootFolder()
                                  .Folders.Add("Inbox");
                    break;
                }
            }

            if (_inbox == null)
                throw new Exception("No se pudo abrir el PST.");
        }

        public void SaveMail(MailData mail)
        {
            var item = CreateMailItem(mail);

            item.Save();
            item.Move(_inbox);

            CleanupAttachments(mail);
        }

        private void CleanupAttachments(MailData mail)
        {
            foreach (var att in mail.Attachments)
            {
                try
                {
                    if (File.Exists(att.FilePath))
                        File.Delete(att.FilePath);
                }
                catch (Exception ex)
                {
                    throw new CleanupException(
                        $"No se pudo limpiar el archivo temporal {att.FilePath}, esto puede generar archivos corruptos o cache basura: ",
                        ex);
                }
            }
        }

        private Outlook.MailItem CreateMailItem(MailData mail)
        {
            var item = (Outlook.MailItem)
                _outlook.CreateItem(Outlook.OlItemType.olMailItem);

            // =========================
            // Headers
            // =========================

            item.Subject = mail.Subject ?? string.Empty;
            item.SentOnBehalfOfName = mail.From;
            item.To = string.Join(";", mail.To);
            item.CC = string.Join(";", mail.Cc);
            item.BCC = string.Join(";", mail.Bcc);

            // =========================
            // Body
            // =========================

            if (!string.IsNullOrWhiteSpace(mail.BodyHtml))
                item.HTMLBody = mail.BodyHtml;
            else
                item.Body = mail.BodyText ?? string.Empty;

            // =========================
            // Sent date
            // =========================

            if (mail.SentDate.HasValue)
            {
                var sentUtc = DateTime.SpecifyKind(
                    mail.SentDate.Value,
                    DateTimeKind.Utc);

                // PR_CLIENT_SUBMIT_TIME
                item.PropertyAccessor.SetProperty(
                    "http://schemas.microsoft.com/mapi/proptag/0x00390040",
                    sentUtc);

                // PR_MESSAGE_DELIVERY_TIME
                item.PropertyAccessor.SetProperty(
                    "http://schemas.microsoft.com/mapi/proptag/0x0E060040",
                    sentUtc);
            }

            // =========================
            // Attachments
            // =========================

            foreach (var att in mail.Attachments)
            {
                if (!File.Exists(att.FilePath))
                    continue;

                var outlookAtt = item.Attachments.Add(
                    att.FilePath,
                    Outlook.OlAttachmentType.olByValue,
                    Type.Missing,
                    att.FileName);

                // Inline images (CID)
                if (att.IsInline && !string.IsNullOrWhiteSpace(att.ContentId))
                {
                    outlookAtt.PropertyAccessor.SetProperty(
                        "http://schemas.microsoft.com/mapi/proptag/0x3712001F",
                        att.ContentId);
                }
            }

            // =========================
            // Nested mails (RECURSIVO)
            // =========================

            foreach (var nested in mail.NestedMails)
            {
                var nestedItem = CreateMailItem(nested);

                string tempMsg = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid() + ".msg");

                nestedItem.SaveAs(
                    tempMsg,
                    Outlook.OlSaveAsType.olMSG);

                item.Attachments.Add(
                    tempMsg,
                    Outlook.OlAttachmentType.olByValue,
                    Type.Missing,
                    nested.Subject ?? "Mensaje adjunto");
            }

            return item;
        }

        public void FinalizeTarget()
        {
            try
            {
                if (_namespace != null && !string.IsNullOrEmpty(_pstPath))
                {
                    foreach (Outlook.Store store in _namespace.Stores)
                    {
                        try
                        {
                            if (string.Equals(store.FilePath, _pstPath,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                var root = store.GetRootFolder();
                                _namespace.RemoveStore(root);
                                ReleaseComObject(root);
                                break;
                            }
                        }
                        finally
                        {
                            ReleaseComObject(store);
                        }
                    }
                }
            }
            catch { }

            try
            {
                _namespace?.Logoff();
            }
            catch { }

            ReleaseComObject(_inbox);
            ReleaseComObject(_namespace);
            ReleaseComObject(_outlook);

            _inbox = null;
            _namespace = null;
            _outlook = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private void ReleaseComObject(object obj)
        {
            if (obj != null && Marshal.IsComObject(obj))
            {
                Marshal.ReleaseComObject(obj);
            }
        }
    }
}
