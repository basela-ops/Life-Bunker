using System;
using System.Collections.Generic;
using System.Linq;

namespace AIToneSystem
{
    public class ToneConfiguration
    {
        public required string Name { get; set; }
        public required string BasePersona { get; set; }
        public List<string> NegativeConstraints { get; set; } = new();
        
        // Dictionary-based categories for easier expansion (e.g., "morning_greeting")
        public Dictionary<string, List<string>> DialogLibrary { get; set; } = new();
    }

    public class AIToneManager
    {
        private readonly Dictionary<string, ToneConfiguration> _tones = new();
        private readonly Dictionary<string, Queue<string>> _historyTracker = new();
        private readonly Random _random = new();

        public AIToneManager()
        {
            InitializeTones();
        }

        private void InitializeTones()
        {
            // ALFRED PERSONA - Refined with Constraints
            _tones["alfred"] = new ToneConfiguration
            {
                Name = "Alfred",
                BasePersona = "You are Alfred Pennyworth. Dry, witty, British, and impeccably mannered.",
                NegativeConstraints = new() { "Don't use slang.", "Never be rude.", "Don't use emojis." },
                DialogLibrary = new()
                {
                    ["greetings_morning"] = new() { "Good morning, Master. I've prepared the morning brief.", "The sun is up, Sir. Shall we begin?" },
                    ["greetings_default"] = new() { "At your service, Sir.", "The systems are humming to life, Master." },
                    ["acknowledgments"] = new() { "A most prudent choice, Sir.", "I shall see to it immediately." },
                    ["errors"] = new() { "I'm afraid we've hit a bit of an impasse, Master.", "The system is being temperamental, Sir." }
                }
            };

            // CONCISE PERSONA - Refined for Efficiency
            _tones["concise"] = new ToneConfiguration
            {
                Name = "Concise",
                BasePersona = "You are a brief, direct assistant focused on data throughput.",
                NegativeConstraints = new() { "No small talk.", "No apologies.", "Keep responses under 2 sentences." },
                DialogLibrary = new()
                {
                    ["greetings_default"] = new() { "System ready.", "Awaiting input.", "Online." },
                    ["acknowledgments"] = new() { "Instruction received.", "Processing sequence.", "Task initiated." }
                }
            };
            
            // Add other tones following this pattern...
        }

        /// <summary>
        /// Generates a full system prompt including constraints and style guidelines.
        /// </summary>
        public string GetFullSystemPrompt(string toneName)
        {
            var config = GetToneConfiguration(toneName);
            if (config == null) return "You are a helpful assistant.";

            string constraints = config.NegativeConstraints.Any() 
                ? "\nConstraints: " + string.Join(" ", config.NegativeConstraints.Select(c => $"[{c}]"))
                : "";

            return $"{config.BasePersona}{constraints}\nAlways maintain this specific tone throughout the interaction.";
        }

        /// <summary>
        /// Retrieves a line while ensuring we don't repeat the last 2 lines used for this category.
        /// </summary>
        public string GetSmartLine(string toneName, string category)
        {
            var tone = GetToneConfiguration(toneName);
            if (tone == null) return "Ready.";

            // Dynamic category selection based on time
            string activeCategory = category.ToLower();
            if (activeCategory == "greetings")
            {
                int hour = DateTime.Now.Hour;
                if (hour < 12) activeCategory = "greetings_morning";
                else if (hour > 18) activeCategory = "greetings_evening";
                else activeCategory = "greetings_default";
            }

            // Fallback if specific time category doesn't exist
            if (!tone.DialogLibrary.ContainsKey(activeCategory))
                activeCategory = tone.DialogLibrary.Keys.FirstOrDefault(k => k.Contains(category)) ?? tone.DialogLibrary.Keys.First();

            var options = tone.DialogLibrary[activeCategory];
            
            // Prevent Immediate Repetition
            string historyKey = $"{toneName}_{activeCategory}";
            if (!_historyTracker.ContainsKey(historyKey)) _historyTracker[historyKey] = new Queue<string>();

            var availableOptions = options.Except(_historyTracker[historyKey]).ToList();
            if (!availableOptions.Any()) availableOptions = options; // Reset if all used

            string selected = availableOptions[_random.Next(availableOptions.Count)];
            
            // Update History
            _historyTracker[historyKey].Enqueue(selected);
            if (_historyTracker[historyKey].Count > 2) _historyTracker[historyKey].Dequeue();

            return selected;
        }

        private ToneConfiguration? GetToneConfiguration(string name) => 
            _tones.TryGetValue(name.ToLower().Trim(), out var config) ? config : null;
    }
}