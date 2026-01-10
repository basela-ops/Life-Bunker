/**
 * Program.cs
 * Purpose: Main program to test AI tone lines and behavior validation
 * Author: Usman (@AI Dev Systems)
 * Instructions: Run this to test all the AI tone functionality
 */

using System;
using System.Collections.Generic;

namespace AIToneSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║     AI TONE TESTING SYSTEM - by Usman             ║");
            Console.WriteLine("║     Testing AI Options for Alwaleed               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");

            // Main menu loop
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n===== MAIN MENU =====");
                Console.WriteLine("1. Test All Tones");
                Console.WriteLine("2. Test Specific Tone");
                Console.WriteLine("3. Run Sample Tests");
                Console.WriteLine("4. View Test Results");
                Console.WriteLine("5. Export Report");
                Console.WriteLine("6. Exit");
                Console.Write("\nSelect option (1-6): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestAllTones();
                        break;
                    case "2":
                        TestSpecificTone();
                        break;
                    case "3":
                        RunSampleTests();
                        break;
                    case "4":
                        ViewTestResults();
                        break;
                    case "5":
                        ExportReport();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("\nExiting... Good luck with your testing, Usman!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        break;
                }
            }
        }

        // ============================================
        // TEST OPTION 1: Test All Tones
        // ============================================
        static void TestAllTones()
        {
            Console.WriteLine("\n========== TESTING ALL TONES ==========\n");

            var toneManager = new AIToneManager();
            var tones = toneManager.GetAvailableTones();

            foreach (var tone in tones)
            {
                Console.WriteLine($"--- {tone.ToUpper()} Tone ---");
                
                // Show greeting
                string greeting = toneManager.GetRandomLine(tone, "greetings");
                Console.WriteLine($"Greeting: {greeting}");
                
                // Show acknowledgment
                string ack = toneManager.GetRandomLine(tone, "acknowledgments");
                Console.WriteLine($"Acknowledgment: {ack}");
                
                // Show error
                string error = toneManager.GetRandomLine(tone, "errors");
                Console.WriteLine($"Error: {error}");
                
                // Show closing
                string closing = toneManager.GetRandomLine(tone, "closings");
                Console.WriteLine($"Closing: {closing}");
                
                Console.WriteLine();
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // ============================================
        // TEST OPTION 2: Test Specific Tone
        // ============================================
        static void TestSpecificTone()
        {
            var toneManager = new AIToneManager();
            var tones = toneManager.GetAvailableTones();

            Console.WriteLine("\n========== TEST SPECIFIC TONE ==========\n");
            Console.WriteLine("Available Tones:");
            for (int i = 0; i < tones.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tones[i]}");
            }

            Console.Write("\nSelect tone number: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= tones.Count)
            {
                string selectedTone = tones[choice - 1];
                var config = toneManager.GetToneConfiguration(selectedTone);

                Console.WriteLine($"\n--- {config.Name} Tone Details ---");
                Console.WriteLine($"System Prompt: {config.SystemPrompt}\n");

                Console.WriteLine("Greetings:");
                foreach (var greeting in config.Greetings)
                {
                    Console.WriteLine($"  - {greeting}");
                }

                Console.WriteLine("\nAcknowledgments:");
                foreach (var ack in config.Acknowledgments)
                {
                    Console.WriteLine($"  - {ack}");
                }

                Console.WriteLine("\nError Messages:");
                foreach (var error in config.Errors)
                {
                    Console.WriteLine($"  - {error}");
                }

                Console.WriteLine("\nClosings:");
                foreach (var closing in config.Closings)
                {
                    Console.WriteLine($"  - {closing}");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // ============================================
        // TEST OPTION 3: Run Sample Tests
        // ============================================
        static AITestingHelper testHelper = new AITestingHelper();

        static void RunSampleTests()
        {
            Console.WriteLine("\n========== RUNNING SAMPLE TESTS ==========\n");

            var toneManager = new AIToneManager();

            // Test 1: OpenAI with Professional tone
            Console.WriteLine("Test 1: OpenAI - Professional Tone");
            string input1 = "How do I reset my password?";
            string response1 = toneManager.GetRandomLine("professional", "greetings") + " " +
                              toneManager.GetRandomLine("professional", "acknowledgments");
            var test1 = testHelper.RecordTest("OpenAI", "professional", input1, response1, 1200.5);
            Console.WriteLine($"Input: {input1}");
            Console.WriteLine($"Response: {response1}");
            Console.Write("Rate this response (1-5): ");
            if (int.TryParse(Console.ReadLine(), out int rating1))
            {
                testHelper.RateTest(test1.TestId, rating1, "Test from sample run");
                Console.WriteLine($"Rated: {rating1}/5 ⭐\n");
            }

            // Test 2: Claude with Friendly tone
            Console.WriteLine("Test 2: Claude - Friendly Tone");
            string input2 = "Can you help me with my order?";
            string response2 = toneManager.GetRandomLine("friendly", "greetings") + " " +
                              toneManager.GetRandomLine("friendly", "acknowledgments");
            var test2 = testHelper.RecordTest("Claude", "friendly", input2, response2, 950.3);
            Console.WriteLine($"Input: {input2}");
            Console.WriteLine($"Response: {response2}");
            Console.Write("Rate this response (1-5): ");
            if (int.TryParse(Console.ReadLine(), out int rating2))
            {
                testHelper.RateTest(test2.TestId, rating2, "Test from sample run");
                Console.WriteLine($"Rated: {rating2}/5 ⭐\n");
            }

            // Test 3: Gemini with Technical tone
            Console.WriteLine("Test 3: Gemini - Technical Tone");
            string input3 = "What's causing the 500 error?";
            string response3 = toneManager.GetRandomLine("technical", "greetings") + " " +
                              toneManager.GetRandomLine("technical", "acknowledgments");
            var test3 = testHelper.RecordTest("Gemini", "technical", input3, response3, 1100.8);
            Console.WriteLine($"Input: {input3}");
            Console.WriteLine($"Response: {response3}");
            Console.Write("Rate this response (1-5): ");
            if (int.TryParse(Console.ReadLine(), out int rating3))
            {
                testHelper.RateTest(test3.TestId, rating3, "Test from sample run");
                Console.WriteLine($"Rated: {rating3}/5 ⭐\n");
            }

            Console.WriteLine("Sample tests completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // ============================================
        // TEST OPTION 4: View Test Results
        // ============================================
        static void ViewTestResults()
        {
            Console.WriteLine("\n========== TEST RESULTS ==========\n");

            var allTests = testHelper.GetAllTests();

            if (allTests.Count == 0)
            {
                Console.WriteLine("No tests recorded yet. Run sample tests first (Option 3).");
            }
            else
            {
                Console.WriteLine($"Total Tests: {allTests.Count}\n");

                foreach (var test in allTests)
                {
                    Console.WriteLine($"Test #{test.TestId}");
                    Console.WriteLine($"Provider: {test.Provider} | Tone: {test.Tone}");
                    Console.WriteLine($"Timestamp: {test.Timestamp}");
                    Console.WriteLine($"Rating: {new string('★', test.Rating)}{new string('☆', 5 - test.Rating)} ({test.Rating}/5)");
                    Console.WriteLine($"Response Time: {test.ResponseTimeMs}ms");
                    Console.WriteLine($"Input: {test.UserInput}");
                    Console.WriteLine($"Response: {test.AIResponse}");
                    if (!string.IsNullOrEmpty(test.Notes))
                    {
                        Console.WriteLine($"Notes: {test.Notes}");
                    }
                    Console.WriteLine("---\n");
                }

                // Show averages
                Console.WriteLine("\n--- AVERAGES ---");
                var providers = new HashSet<string>();
                foreach (var test in allTests)
                {
                    providers.Add(test.Provider);
                }

                foreach (var provider in providers)
                {
                    double avg = testHelper.GetAverageRating(provider);
                    Console.WriteLine($"{provider}: {avg:F2}/5 ⭐");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // ============================================
        // TEST OPTION 5: Export Report
        // ============================================
        static void ExportReport()
        {
            Console.WriteLine("\n========== EXPORT REPORT ==========\n");

            var allTests = testHelper.GetAllTests();

            if (allTests.Count == 0)
            {
                Console.WriteLine("No tests to export. Run sample tests first (Option 3).");
            }
            else
            {
                string filename = $"AI_Test_Report_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                testHelper.ExportReport(filename);
                Console.WriteLine($"\n✓ Report exported successfully!");
                Console.WriteLine($"File: {filename}");
                Console.WriteLine("\nYou can share this report with Alwaleed.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}