using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Pusula.Core.Notes
{
    /// <summary>
    /// Stok notundaki <c>## Kullanılanlar</c> bölümü (30.11.2026): stokta kullanılan her araç / yazılım için tek bilgi satırı.
    /// Yalnız bu bölümdeki, numarayla başlayan satır eklenir, değişir ya da silinir; notun geri kalanına dokunulmaz.
    /// </summary>
    public static class UsedList
    {
        /// <summary>Bölümün başlığı.</summary>
        public const string Heading = "## Kullanılanlar";

        /// <summary>
        /// <paramref name="number"/> satırını yazar; <paramref name="text"/> boşsa satırı kaldırır. Bölüm yoksa
        /// Yapılacaklar / Günlük bölümünden önce (yoksa sona) açılır. Not yoksa bir şey yapılmaz.
        /// Hata metni ya da boş döndürür.
        /// </summary>
        public static string Set(string notePath, string number, string text)
        {
            if (string.IsNullOrEmpty(notePath) || string.IsNullOrWhiteSpace(number) || !File.Exists(notePath))
            {
                return string.Empty;
            }

            try
            {
                var content = File.ReadAllText(notePath);
                var updated = Apply(content, number.Trim(), (text ?? string.Empty).Trim());
                if (updated == content)
                {
                    return string.Empty;
                }

                var bytes = File.ReadAllBytes(notePath);
                var bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
                var temp = notePath + ".tmp-" + Guid.NewGuid().ToString("N").Substring(0, 8);
                Scanning.DiskWatcher.MarkOwnWrite();
                File.WriteAllText(temp, updated, new UTF8Encoding(bom));
                File.Replace(temp, notePath, null);
                return string.Empty;
            }
            catch (IOException ex)
            {
                return ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// <paramref name="number"/> satırının başı tam olarak <paramref name="oldText"/> ise yerine <paramref name="newText"/>
        /// yazar; satırın kalanı (tarih, elle eklenenler) korunur. Satır yoksa ya da elle değiştirilmişse dokunulmaz.
        /// </summary>
        public static string Rename(string notePath, string number, string oldText, string newText)
        {
            if (string.IsNullOrEmpty(notePath) || !File.Exists(notePath))
            {
                return string.Empty;
            }

            try
            {
                var lines = File.ReadAllText(notePath).Replace("\r\n", "\n").Split('\n');
                var start = Array.FindIndex(lines, l => string.Equals(l.Trim(), Heading, StringComparison.OrdinalIgnoreCase));
                var head = "- " + number + " · " + oldText;
                for (var i = start + 1; start >= 0 && i < lines.Length && !lines[i].StartsWith("#", StringComparison.Ordinal); i++)
                {
                    var line = lines[i].TrimEnd();
                    if (line.StartsWith(head, StringComparison.Ordinal) && (line.Length == head.Length || line.Substring(head.Length).StartsWith(" · ", StringComparison.Ordinal)))
                    {
                        return Set(notePath, number, newText + line.Substring(head.Length));
                    }
                }

                return string.Empty;
            }
            catch (IOException ex)
            {
                return ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                return ex.Message;
            }
        }

        /// <summary>Metin üzerinde aynı değişiklik (dosyaya dokunmaz).</summary>
        public static string Apply(string content, string number, string text)
        {
            var newLine = content.Contains("\r\n") ? "\r\n" : "\n";
            var lines = content.Replace("\r\n", "\n").Split('\n').ToList();
            var line = text.Length == 0 ? string.Empty : "- " + number + " · " + text;

            var start = lines.FindIndex(l => string.Equals(l.Trim(), Heading, StringComparison.OrdinalIgnoreCase));
            if (start < 0)
            {
                if (line.Length == 0)
                {
                    return content;
                }

                var at = lines.FindIndex(l => l.StartsWith("## Yapılacaklar", StringComparison.OrdinalIgnoreCase) || l.StartsWith("## Günlük", StringComparison.OrdinalIgnoreCase));
                if (at < 0)
                {
                    at = lines.Count;
                    while (at > 0 && lines[at - 1].Trim().Length == 0)
                    {
                        at--;
                    }
                }

                var block = new List<string> { Heading, line, string.Empty };
                if (at > 0 && lines[at - 1].Trim().Length > 0)
                {
                    block.Insert(0, string.Empty);
                }

                lines.InsertRange(at, block);
                return string.Join(newLine, lines);
            }

            var end = start + 1;
            while (end < lines.Count && !lines[end].StartsWith("#", StringComparison.Ordinal))
            {
                end++;
            }

            var prefix = "- " + number;
            var found = -1;
            for (var i = start + 1; i < end; i++)
            {
                var l = lines[i].TrimEnd();
                if (l.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (l.Length == prefix.Length || l[prefix.Length] == ' '))
                {
                    found = i;
                    break;
                }
            }

            if (found >= 0)
            {
                if (line.Length == 0)
                {
                    lines.RemoveAt(found);
                }
                else
                {
                    lines[found] = line;
                }
            }
            else if (line.Length > 0)
            {
                // Bölümün son dolu satırının altına.
                var at = end;
                while (at > start + 1 && lines[at - 1].Trim().Length == 0)
                {
                    at--;
                }

                lines.Insert(at, line);
            }

            return string.Join(newLine, lines);
        }
    }
}
