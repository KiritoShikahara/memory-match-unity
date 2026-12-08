using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MemoryMatch.Core
{
    /// フォルダ内のファイルから、カードの柄に使う画像を選ぶ。
    public static class ImageCatalog
    {
        static readonly string[] Extensions = { ".jpg", ".jpeg", ".png" };

        public static string[] Select(IEnumerable<string> paths) =>
            paths.Where(p => Extensions.Contains(Path.GetExtension(p), StringComparer.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(p => Path.GetFileName(p), StringComparer.OrdinalIgnoreCase)
                .ToArray();

        /// 「N-1」「N-2」の2枚がそろった組を N の昇順で返す。片方しかない組は除く。
        public static string[][] SelectPairs(IEnumerable<string> paths) =>
            Select(paths)
                .Select(p => (path: p, parts: Path.GetFileNameWithoutExtension(p).Split('-')))
                .Where(x => x.parts.Length == 2 && int.TryParse(x.parts[0], out _) && (x.parts[1] == "1" || x.parts[1] == "2"))
                .GroupBy(x => int.Parse(x.parts[0]))
                .Where(g => g.Select(x => x.parts[1]).Distinct().Count() == 2)
                .OrderBy(g => g.Key)
                .Select(g => g.OrderBy(x => x.parts[1]).GroupBy(x => x.parts[1]).Select(s => s.First().path).ToArray())
                .ToArray();

        public static string[][] SelectFaces(IEnumerable<string> paths, bool paired) =>
            paired ? SelectPairs(paths) : Select(paths).Select(p => new[] { p }).ToArray();
    }
}
