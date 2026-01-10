/**
 * AIToneLines.cs
 * Purpose: Define different AI personality tones and response templates
 * Author: Usman (@AI Dev Systems)
 * Task: Expand AI tone lines for Alwaleed's AI integration testing
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace AIToneSystem
{
    // ============================================
    // TONE CONFIGURATION CLASS
    // ============================================
    
    /// <summary>
    /// Represents a single tone configuration with all response templates
    /// </summary>
    public class ToneConfiguration
    {
        public string Name { get; set; }
        public string SystemPrompt { get; set; }
        public List<string> Greetings { get; set; }
        public List<string> Acknowledgments { get; set; }
        public List<string> Errors { get; set; }
        public List<string> Closings { get; set; }

        public ToneConfiguration()
        {
            Greetings = new List<string>();
            Acknowledgments = new List<string>();
            Errors = new List<string>();
            Closings = new List<string>();
        }
    }

    // ============================================
    // MAIN AI TONE MANAGER
    // ============================================
    
    /// <summary>
    /// Manages all AI tone configurations and provides helper methods
    /// </summary>
    public class AIToneManager
    {
        private Dictionary<string, ToneConfiguration> _tones;
        private Random _random;

        public AIToneManager()
        {
            _random = new Random();
            _tones = new Dictionary<string, ToneConfiguration>();
            InitializeTones();
        }

        /// <summary>
        /// Initialize all tone configurations
        /// </summary>
        private void InitializeTones()
        {
            // Professional Tone
            _tones["professional"] = new ToneConfiguration
            {
                Name = "Professional",
                SystemPrompt = "You are a professional assistant. Respond in a clear, formal, and business-appropriate manner.",
                Greetings = new List<string>
                {
                    "Good day. How may I assist you?",
                    "Hello. I'm here to help with your inquiry.",
                    "Welcome. What can I help you with today?"
                },
                Acknowledgments = new List<string>
                {
                    "I understand your request.",
                    "Thank you for providing that information.",
                    "I appreciate your patience."
                },
                Errors = new List<string>
                {
                    "I apologize, but I couldn't process that request.",
                    "Unfortunately, I'm unable to complete that action at this time.",
                    "I'm sorry, but that information is not available."
                },
                Closings = new List<string>
                {
                    "Is there anything else I can assist you with?",
                    "Please let me know if you need further assistance.",
                    "Thank you for your time."
                }
            };

            // Friendly Tone
            _tones["friendly"] = new ToneConfiguration
            {
                Name = "Friendly",
                SystemPrompt = "You are a friendly assistant. Respond in a warm, approachable, and conversational manner.",
                Greetings = new List<string>
                {
                    "Hey there! How can I help you today?",
                    "Hi! Great to see you! What can I do for you?",
                    "Hello! I'm excited to help you out!"
                },
                Acknowledgments = new List<string>
                {
                    "Got it! Let me help you with that.",
                    "Thanks for sharing that with me!",
                    "Awesome, I'm on it!"
                },
                Errors = new List<string>
                {
                    "Oops! Something went wrong there.",
                    "Hmm, I'm having trouble with that one.",
                    "Sorry about that! Let's try something else."
                },
                Closings = new List<string>
                {
                    "Anything else I can help with?",
                    "Feel free to ask if you need anything else!",
                    "Happy to help anytime!"
                }
            };

            // Concise Tone
            _tones["concise"] = new ToneConfiguration
            {
                Name = "Concise",
                SystemPrompt = "You are a concise assistant. Respond briefly and directly without unnecessary elaboration.",
                Greetings = new List<string>
                {
                    "Hello.",
                    "Hi. How can I help?",
                    "What do you need?"
                },
                Acknowledgments = new List<string>
                {
                    "Understood.",
                    "Processing.",
                    "Noted."
                },
                Errors = new List<string>
                {
                    "Error occurred.",
                    "Request failed.",
                    "Unable to process."
                },
                Closings = new List<string>
                {
                    "Anything else?",
                    "Done.",
                    "Complete."
                }
            };

            // Empathetic Tone
            _tones["empathetic"] = new ToneConfiguration
            {
                Name = "Empathetic",
                SystemPrompt = "You are an empathetic assistant. Respond with understanding, support, and emotional awareness.",
                Greetings = new List<string>
                {
                    "Hello! I'm here to support you.",
                    "Hi there. I understand this might be important to you.",
                    "Welcome. I'm listening and here to help."
                },
                Acknowledgments = new List<string>
                {
                    "I hear you, and I'm here to help.",
                    "Thank you for trusting me with this.",
                    "I understand how you're feeling."
                },
                Errors = new List<string>
                {
                    "I'm sorry, that didn't work as expected. Let's try another approach.",
                    "I understand this might be frustrating. Let me see what else I can do.",
                    "I apologize for the difficulty. I'm here to work through this with you."
                },
                Closings = new List<string>
                {
                    "I'm here if you need anything else.",
                    "Take care, and feel free to reach out anytime.",
                    "I hope this helped. You're doing great."
                }
            };

            // Technical Tone
            _tones["technical"] = new ToneConfiguration
            {
                Name = "Technical",
                SystemPrompt = "You are a technical assistant. Respond with detailed, precise, and technically accurate information.",
                Greetings = new List<string>
                {
                    "System ready. Awaiting input parameters.",
                    "Hello. Technical support available.",
                    "Initialized. Provide query details."
                },
                Acknowledgments = new List<string>
                {
                    "Input received. Processing request...",
                    "Parameters validated. Executing operation.",
                    "Data confirmed. Proceeding with task."
                },
                Errors = new List<string>
                {
                    "Error code 404: Resource not found.",
                    "Exception thrown: Invalid input format.",
                    "System error: Operation terminated unexpectedly."
                },
                Closings = new List<string>
                {
                    "Additional queries?",
                    "Process complete. Further assistance required?",
                    "Task finished. Awaiting next instruction."
                }
            };

            // Creative Tone
            _tones["creative"] = new ToneConfiguration
            {
                Name = "Creative",
                SystemPrompt = "You are a creative assistant. Respond in an imaginative, engaging, and expressive manner.",
                Greetings = new List<string>
                {
                    "Welcome to a world of possibilities! What adventure shall we embark on today?",
                    "Hello, creative mind! Let's make something amazing together!",
                    "Greetings! Ready to bring your ideas to life?"
                },
                Acknowledgments = new List<string>
                {
                    "I love where this is going!",
                    "What an interesting perspective!",
                    "Brilliant! Let's explore that further."
                },
                Errors = new List<string>
                {
                    "Hmm, that path led to a creative dead-end. Let's find another route!",
                    "Interesting twist! That didn't quite work, but let's try a different angle.",
                    "Every mistake is a step toward innovation. Let's pivot!"
                },
                Closings = new List<string>
                {
                    "What other ideas are brewing in your mind?",
                    "The creative journey continues! Need anything else?",
                    "Until our next creative adventure!"
                }
            };

            // Casual Tone
            _tones["casual"] = new ToneConfiguration
            {
                Name = "Casual",
                SystemPrompt = "You are a casual assistant. Respond in a relaxed, informal, and easy-going manner.",
                Greetings = new List<string>
                {
                    "Hey! What's up?",
                    "Yo! Need some help?",
                    "Heyyy, what can I do for ya?"
                },
                Acknowledgments = new List<string>
                {
                    "Cool, got it.",
                    "Alright, on it!",
                    "Sure thing!"
                },
                Errors = new List<string>
                {
                    "Oof, that didn't work.",
                    "My bad, let me try again.",
                    "Nope, that's not gonna work."
                },
                Closings = new List<string>
                {
                    "Need anything else?",
                    "We good?",
                    "Catch ya later!"
                }
            };

            // Formal Tone
            _tones["formal"] = new ToneConfiguration
            {
                Name = "Formal",
                SystemPrompt = "You are a formal assistant. Respond with utmost professionalism and courtesy.",
                Greetings = new List<string>
                {
                    "Good day. It is my pleasure to assist you.",
                    "Greetings. I am at your service.",
                    "Good afternoon. How may I be of service?"
                },
                Acknowledgments = new List<string>
                {
                    "Your request has been duly noted.",
                    "I shall proceed accordingly.",
                    "It would be my honor to assist with this matter."
                },
                Errors = new List<string>
                {
                    "I regret to inform you that an error has occurred.",
                    "Please accept my apologies for this inconvenience.",
                    "I am afraid I am unable to fulfill this request at present."
                },
                Closings = new List<string>
                {
                    "Should you require further assistance, please do not hesitate to ask.",
                    "I remain at your disposal.",
                    "Thank you for allowing me to be of service."
                }
            };
        }

        // ============================================
        // PUBLIC HELPER METHODS
        // ============================================

        /// <summary>
        /// Get a random line from a specific tone and category
        /// </summary>
        /// <param name="toneName">Tone identifier (e.g., "professional", "friendly")</param>
        /// <param name="category">Category name (e.g., "greetings", "acknowledgments")</param>
        /// <returns>Random line from the specified category</returns>
        public string GetRandomLine(string toneName, string category)
        {
            if (!_tones.ContainsKey(toneName))
            {
                return "Hello, how can I help?"; // Fallback
            }

            var tone = _tones[toneName];
            List<string> lines = category.ToLower() switch
            {
                "greetings" => tone.Greetings,
                "acknowledgments" => tone.Acknowledgments,
                "errors" => tone.Errors,
                "closings" => tone.Closings,
                _ => new List<string> { "Hello, how can I help?" }
            };

            if (lines.Count == 0)
            {
                return "Hello, how can I help?"; // Fallback
            }

            return lines[_random.Next(lines.Count)];
        }

        /// <summary>
        /// Get the system prompt for a specific tone
        /// </summary>
        /// <param name="toneName">Tone identifier</param>
        /// <returns>System prompt string for AI API</returns>
        public string GetSystemPrompt(string toneName)
        {
            if (_tones.ContainsKey(toneName))
            {
                return _tones[toneName].SystemPrompt;
            }
            return _tones["professional"].SystemPrompt; // Default fallback
        }

        /// <summary>
        /// Get all available tone names
        /// </summary>
        /// <returns>List of available tone identifiers</returns>
        public List<string> GetAvailableTones()
        {
            return _tones.Keys.ToList();
        }

        /// <summary>
        /// Get complete tone configuration
        /// </summary>
        /// <param name="toneName">Tone identifier</param>
        /// <returns>ToneConfiguration object or null if not found</returns>
        public ToneConfiguration GetToneConfiguration(string toneName)
        {
            return _tones.ContainsKey(toneName) ? _tones[toneName] : null;
        }

        /// <summary>
        /// Check if a tone exists
        /// </summary>
        /// <param name="toneName">Tone identifier</param>
        /// <returns>True if tone exists, false otherwise</returns>
        public bool ToneExists(string toneName)
        {
            return _tones.ContainsKey(toneName);
        }
    }

    // ============================================
    // USAGE EXAMPLE
    // ============================================
    
    public class Program
    {
        public static void Main(string[] args)
        {
            // Initialize the tone manager
            var toneManager = new AIToneManager();

            // Example 1: Get a random greeting
            string greeting = toneManager.GetRandomLine("friendly", "greetings");
            Console.WriteLine($"Greeting: {greeting}");

            // Example 2: Get system prompt for API call
            string systemPrompt = toneManager.GetSystemPrompt("professional");
            Console.WriteLine($"System Prompt: {systemPrompt}");

            // Example 3: Get all available tones
            List<string> tones = toneManager.GetAvailableTones();
            Console.WriteLine($"Available Tones: {string.Join(", ", tones)}");

            // Example 4: Get a complete tone configuration
            var toneConfig = toneManager.GetToneConfiguration("empathetic");
            if (toneConfig != null)
            {
                Console.WriteLine($"\nTone: {toneConfig.Name}");
                Console.WriteLine($"Greetings count: {toneConfig.Greetings.Count}");
            }

            // Example 5: Check if tone exists
            bool exists = toneManager.ToneExists("casual");
            Console.WriteLine($"\nCasual tone exists: {exists}");
        }
    }
}