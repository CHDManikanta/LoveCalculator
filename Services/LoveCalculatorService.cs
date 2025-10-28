using LoveCalculator.Data;
using LoveCalculator.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace LoveCalculator.Services
{
    public class LoveCalculatorService : ILoveCalculatorService
    {
        private readonly LoveDbContext _db;

        public LoveCalculatorService(LoveDbContext db)
        {
            _db = db;
        }

        public async Task<LoveResult> CalculateAsync(string nameA, string nameB)
        {
            nameA = nameA?.Trim() ?? string.Empty;
            nameB = nameB?.Trim() ?? string.Empty;

            // Normalize: keep letters only, lower-case
            var normA = NormalizeName(nameA);
            var normB = NormalizeName(nameB);

            int score = ComputeScore(normA, normB);

            string text = GetResultText(score);

            var result = new LoveResult
            {
                Me = nameA,
                BoyfriendOrGirlfriend = nameB,
                Score = score,
                ResultText = text,
                CalculatedAt = DateTime.UtcNow
            };

            _db.LoveResults.Add(result);
            await _db.SaveChangesAsync();

            return result;
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            // Keep letters only, to lower
            var onlyLetters = Regex.Replace(name.ToLowerInvariant(), "[^a-z]", "");
            return onlyLetters;
        }

        // Deterministic scoring based on letter frequency overlap/difference
        private static int ComputeScore(string a, string b)
        {
            if (string.IsNullOrEmpty(a) && string.IsNullOrEmpty(b)) return 0;
            if (a == b && !string.IsNullOrEmpty(a)) return 100;

            var freqA = BuildFreq(a);
            var freqB = BuildFreq(b);

            int common = 0;
            int total = 0;

            foreach (var kv in freqA)
            {
                var letter = kv.Key;
                var countA = kv.Value;
                freqB.TryGetValue(letter, out var countB);
                common += Math.Min(countA, countB);
                total += Math.Max(countA, countB);
            }

            // include letters present only in b
            foreach (var kv in freqB)
            {
                if (!freqA.ContainsKey(kv.Key)) total += kv.Value;
            }

            // Score base: ratio of common to total (0..1)
            double ratio = total == 0 ? 0.0 : (double)common / total;

            // Add a deterministic twist based on combined name hash to spread values
            int hash = (a + "|" + b).GetHashCode();
            var rndFactor = (Math.Abs(hash) % 21) - 10; // -10..10

            int baseScore = (int)Math.Round(ratio * 100);
            int adjusted = Math.Clamp(baseScore + rndFactor, 0, 100);

            return adjusted;
        }

        private static Dictionary<char, int> BuildFreq(string s)
        {
            var d = new Dictionary<char, int>();
            foreach (var c in s)
            {
                if (!char.IsLetter(c)) continue;
                if (!d.TryGetValue(c, out var v)) v = 0;
                d[c] = v + 1;
            }
            return d;
        }

        private static string GetResultText(int score)
        {
            if (score >= 80) return "High match";
            if (score >= 50) return "Moderate match";
            if (score >= 20) return "Low match";
            return "Very low match";
        }
    }
}
