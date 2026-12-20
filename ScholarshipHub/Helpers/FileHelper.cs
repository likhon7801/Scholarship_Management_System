using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace ScholarshipHub.Helpers
{
    public static class FileHelper
    {
        public static readonly string[] DocumentExtensions = { ".pdf", ".doc", ".docx" };
        public const int MaxBytes = 5 * 1024 * 1024;

        // Returns an error message, or null when the file is acceptable.
        public static string Validate(HttpPostedFileBase file, string label, bool required)
        {
            if (file == null || file.ContentLength == 0)
            {
                return required ? label + " is required." : null;
            }

            var ext = (Path.GetExtension(file.FileName) ?? "").ToLowerInvariant();
            if (!DocumentExtensions.Contains(ext))
            {
                return label + " must be a PDF or Word file (.pdf, .doc, .docx).";
            }

            if (file.ContentLength > MaxBytes)
            {
                return label + " must be 5 MB or smaller.";
            }

            return null;
        }

        // Saves the file with a safe, unique name and returns the stored file name.
        public static string Save(HttpPostedFileBase file, string folder, string prefix)
        {
            Directory.CreateDirectory(folder);

            var name = Path.GetFileNameWithoutExtension(file.FileName) ?? "file";
            name = Regex.Replace((prefix ?? "") + name, "[^A-Za-z0-9_-]", "_");
            if (name.Length > 40)
            {
                name = name.Substring(0, 40);
            }

            var ext = (Path.GetExtension(file.FileName) ?? "").ToLowerInvariant();
            var stored = name + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ext;
            file.SaveAs(Path.Combine(folder, stored));
            return stored;
        }
    }
}
