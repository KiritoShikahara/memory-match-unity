using System.Collections.Generic;
using System.Linq;

namespace MemoryMatch.Core
{
    /// ユーザーが画像を置くフォルダと、そのモードのタイトル。
    public sealed class ImageDeck
    {
        public ImageDeck(string title, string folderName, bool paired = false)
        {
            Title = title;
            FolderName = folderName;
            Paired = paired;
        }

        public string Title { get; }
        public string FolderName { get; }
        /// true なら「N-1」と「N-2」の別画像でペア。false なら同じ画像2枚でペア。
        public bool Paired { get; }
    }

    public static class ImageDecks
    {
        public static readonly IReadOnlyList<ImageDeck> All = new[]
        {
            new ImageDeck("クロック神経衰弱", "clock"),
            new ImageDeck("ヘブンズゲート神経衰弱", "hevensgate"),
            new ImageDeck("ペア画像神経衰弱", "pair", true),
        };

        public static ImageDeck Default => All[0];

        public static ImageDeck Find(string folderName) =>
            All.FirstOrDefault(d => d.FolderName == folderName) ?? Default;
    }
}
