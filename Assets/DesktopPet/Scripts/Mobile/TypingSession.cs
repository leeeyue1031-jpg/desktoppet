using System;
using System.Globalization;
using DesktopPet.Core;

namespace DesktopPet.Mobile
{
    // 按 Unicode 文本元素计算，避免把组合字符、emoji 拆成两次练习量。
    public sealed class TypingSession
    {
        public string Target { get; }
        public bool Claimed { get; private set; }
        public TypingSession(string target) { Target = target ?? ""; }
        static string[] Elements(string value)
        {
            var indexes = StringInfo.ParseCombiningCharacters(value);
            var result = new string[indexes.Length];
            for (int i = 0; i < indexes.Length; i++) result[i] = value.Substring(indexes[i], (i + 1 < indexes.Length ? indexes[i + 1] : value.Length) - indexes[i]);
            return result;
        }
        public void Score(string input, out int correct, out double accuracy)
        {
            var a = Elements(Target); var b = Elements(input ?? ""); correct = 0;
            for (int i = 0; i < Math.Min(a.Length, b.Length); i++) if (a[i] == b[i]) correct++;
            accuracy = Math.Max(a.Length, b.Length) == 0 ? 0 : (double)correct / Math.Max(a.Length, b.Length);
        }
        public bool Complete(string input, PetSimulation pet)
        {
            if (Claimed || string.IsNullOrEmpty(Target) || input != Target) return false;
            Score(input, out int correct, out double accuracy); pet.RewardPractice(correct, accuracy); Claimed = true; return true;
        }
    }
}
