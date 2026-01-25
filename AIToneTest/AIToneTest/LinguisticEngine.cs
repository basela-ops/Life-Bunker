using System;
using System.Collections.Generic;
using System.Linq;
using AIToneSystem.Models;
using AIToneSystem.Data;

namespace AIToneSystem.Engine
{
    public class LinguisticEngine
    {
        private readonly Dictionary<string, ToneProfile> _profiles;
        private readonly Dictionary<string, Queue<int>> _recentHistory = new();
        private readonly Random _random = new Random();

        public LinguisticEngine()
        {
            _profiles = ToneRepository.LoadTones();
        }

        // The "Blender" - Mathematically mixes two personas
        public string GetSystemPrompt(string primary, string secondary = "", float blend = 0.0f)
        {
            if (!_profiles.ContainsKey(primary)) return "Be helpful.";
            
            var p = _profiles[primary];
            if (string.IsNullOrEmpty(secondary) || !_profiles.ContainsKey(secondary))
                return $"{p.BaseInstruction} Focus on: Warmth({p.Traits.Warmth}), Wit({p.Traits.Wit}).";

            var s = _profiles[secondary];
            
            // Interpolate traits
            float mixedWarmth = (p.Traits.Warmth * (1 - blend)) + (s.Traits.Warmth * blend);
            float mixedWit = (p.Traits.Wit * (1 - blend)) + (s.Traits.Wit * blend);

            return $"{p.BaseInstruction} Incorporate elements of {s.Name}. Target Mood: Warmth {mixedWarmth:P0}, Wit {mixedWit:P0}.";
        }

        public string GetLine(string toneName, string category)
        {
            if (!_profiles.TryGetValue(toneName, out var profile)) return "...";
            if (!profile.DialogLibrary.TryGetValue(category, out var lines)) return "Processing.";

            string historyKey = $"{toneName}_{category}";
            if (!_recentHistory.ContainsKey(historyKey)) _recentHistory[historyKey] = new Queue<int>();

            // Find a line not used in the last 3 turns
            int index;
            int safetyNet = 0;
            do {
                index = _random.Next(lines.Count);
                safetyNet++;
            } while (_recentHistory[historyKey].Contains(index) && safetyNet < 10);

            _recentHistory[historyKey].Enqueue(index);
            if (_recentHistory[historyKey].Count > 3) _recentHistory[historyKey].Dequeue();

            return lines[index];
        }
    }
}