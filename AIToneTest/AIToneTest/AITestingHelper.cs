/**
 * AITestingHelper.cs
 * Purpose: Helper class for testing AI behaviors and documenting results
 * Author: Usman (@AI Dev Systems)
 * Task: Validate AI behavior for Alwaleed's integration testing
 */

using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace AIToneSystem
{
    // ============================================
    // TEST RESULT CLASS
    // ============================================
    
    /// <summary>
    /// Represents a single test result with all relevant data
    /// </summary>
    public class TestResult
    {
        public int TestId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Provider { get; set; }
        public string Tone { get; set; }
        public string UserInput { get; set; }
        public string AIResponse { get; set; }
        public int Rating { get; set; } // 1-5 stars
        public string Notes { get; set; }
        public double ResponseTimeMs { get; set; }

        public TestResult()
        {
            Timestamp = DateTime.Now;
            Rating = 0;
            Notes = "";
        }

        public override string ToString()
        {
            return $"Test #{TestId} - {Provider} ({Tone}) - Rating: {Rating}/5 - {Timestamp}";
        }
    }

    // ============================================
    // AI TESTING HELPER
    // ============================================
    
    /// <summary>
    /// Helper class for conducting and documenting AI behavior tests
    /// </summary>
    public class AITestingHelper
    {
        private List<TestResult> _testResults;
        private int _nextTestId;

        public AITestingHelper()
        {
            _testResults = new List<TestResult>();
            _nextTestId = 1;
        }

        /// <summary>
        /// Record a new test result
        /// </summary>
        /// <param name="provider">AI provider name (e.g., "OpenAI", "Claude")</param>
        /// <param name="tone">Tone used (e.g., "professional", "friendly")</param>
        /// <param name="userInput">The input sent to the AI</param>
        /// <param name="aiResponse">The response received from the AI</param>
        /// <param name="responseTimeMs">Response time in milliseconds</param>
        /// <returns>The created TestResult object</returns>
        public TestResult RecordTest(string provider, string tone, string userInput, 
                                     string aiResponse, double responseTimeMs = 0)
        {
            var testResult = new TestResult
            {
                TestId = _nextTestId++,
                Provider = provider,
                Tone = tone,
                UserInput = userInput,
                AIResponse = aiResponse,
                ResponseTimeMs = responseTimeMs
            };

            _testResults.Add(testResult);
            return testResult;
        }

        /// <summary>
        /// Rate a test result
        /// </summary>
        /// <param name="testId">ID of the test to rate</param>
        /// <param name="rating">Rating from 1-5</param>
        /// <param name="notes">Optional notes about the test</param>
        public void RateTest(int testId, int rating, string notes = "")
        {
            var test = _testResults.Find(t => t.TestId == testId);
            if (test != null)
            {
                test.Rating = Math.Max(1, Math.Min(5, rating)); // Ensure 1-5 range
                if (!string.IsNullOrEmpty(notes))
                {
                    test.Notes = notes;
                }
            }
        }

        /// <summary>
        /// Get all test results
        /// </summary>
        /// <returns>List of all test results</returns>
        public List<TestResult> GetAllTests()
        {
            return new List<TestResult>(_testResults);
        }

        /// <summary>
        /// Get tests filtered by provider
        /// </summary>
        /// <param name="provider">Provider name to filter by</param>
        /// <returns>Filtered list of test results</returns>
        public List<TestResult> GetTestsByProvider(string provider)
        {
            return _testResults.FindAll(t => t.Provider.Equals(provider, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Get tests filtered by tone
        /// </summary>
        /// <param name="tone">Tone name to filter by</param>
        /// <returns>Filtered list of test results</returns>
        public List<TestResult> GetTestsByTone(string tone)
        {
            return _testResults.FindAll(t => t.Tone.Equals(tone, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Get tests filtered by rating
        /// </summary>
        /// <param name="minRating">Minimum rating (inclusive)</param>
        /// <returns>Filtered list of test results</returns>
        public List<TestResult> GetTestsByRating(int minRating)
        {
            return _testResults.FindAll(t => t.Rating >= minRating);
        }

        /// <summary>
        /// Calculate average rating for a provider
        /// </summary>
        /// <param name="provider">Provider name</param>
        /// <returns>Average rating or 0 if no tests found</returns>
        public double GetAverageRating(string provider)
        {
            var tests = GetTestsByProvider(provider);
            var ratedTests = tests.FindAll(t => t.Rating > 0);
            
            if (ratedTests.Count == 0) return 0;
            
            double sum = 0;
            foreach (var test in ratedTests)
            {
                sum += test.Rating;
            }
            return sum / ratedTests.Count;
        }

        /// <summary>
        /// Generate a summary report of all tests
        /// </summary>
        /// <returns>Formatted string report</returns>
        public string GenerateReport()
        {
            var report = new StringBuilder();
            report.AppendLine("=================================================");
            report.AppendLine("AI BEHAVIOR TEST REPORT");
            report.AppendLine($"Generated: {DateTime.Now}");
            report.AppendLine($"Total Tests: {_testResults.Count}");
            report.AppendLine("=================================================\n");

            // Summary by provider
            var providers = new HashSet<string>();
            foreach (var test in _testResults)
            {
                providers.Add(test.Provider);
            }

            report.AppendLine("SUMMARY BY PROVIDER:");
            foreach (var provider in providers)
            {
                var providerTests = GetTestsByProvider(provider);
                var avgRating = GetAverageRating(provider);
                report.AppendLine($"  {provider}: {providerTests.Count} tests, Avg Rating: {avgRating:F2}/5");
            }

            // Summary by tone
            var tones = new HashSet<string>();
            foreach (var test in _testResults)
            {
                tones.Add(test.Tone);
            }

            report.AppendLine("\nSUMMARY BY TONE:");
            foreach (var tone in tones)
            {
                var toneTests = GetTestsByTone(tone);
                report.AppendLine($"  {tone}: {toneTests.Count} tests");
            }

            // Best performing tests
            var bestTests = GetTestsByRating(5);
            report.AppendLine($"\nBEST PERFORMING TESTS (5 stars): {bestTests.Count}");
            foreach (var test in bestTests)
            {
                report.AppendLine($"  - {test}");
            }

            // Detailed test results
            report.AppendLine("\n=================================================");
            report.AppendLine("DETAILED TEST RESULTS:");
            report.AppendLine("=================================================\n");

            foreach (var test in _testResults)
            {
                report.AppendLine($"Test #{test.TestId}");
                report.AppendLine($"Provider: {test.Provider} | Tone: {test.Tone}");
                report.AppendLine($"Timestamp: {test.Timestamp}");
                report.AppendLine($"Rating: {new string('★', test.Rating)}{new string('☆', 5 - test.Rating)} ({test.Rating}/5)");
                report.AppendLine($"Response Time: {test.ResponseTimeMs}ms");
                report.AppendLine($"Input: {test.UserInput}");
                report.AppendLine($"Response: {test.AIResponse}");
                if (!string.IsNullOrEmpty(test.Notes))
                {
                    report.AppendLine($"Notes: {test.Notes}");
                }
                report.AppendLine("---\n");
            }

            return report.ToString();
        }

        /// <summary>
        /// Export report to a text file
        /// </summary>
        /// <param name="filename">Output filename</param>
        public void ExportReport(string filename)
        {
            string report = GenerateReport();
            File.WriteAllText(filename, report);
            Console.WriteLine($"Report exported to: {filename}");
        }

        /// <summary>
        /// Clear all test results
        /// </summary>
        public void ClearTests()
        {
            _testResults.Clear();
            _nextTestId = 1;
        }
    }

    // ============================================
    // USAGE EXAMPLE
    // ============================================
    
    public class TestingExample
    {
        public static void RunExample()
        {
            // Initialize helper
            var testHelper = new AITestingHelper();

            // Record some tests
            var test1 = testHelper.RecordTest(
                "OpenAI", 
                "professional", 
                "How do I reset my password?",
                "I understand your request. To reset your password, please visit our password recovery page.",
                1250.5
            );
            testHelper.RateTest(test1.TestId, 5, "Clear and professional response");

            var test2 = testHelper.RecordTest(
                "Claude", 
                "friendly", 
                "How do I reset my password?",
                "Hey there! Let me help you with that. Just head over to the password reset page!",
                980.3
            );
            testHelper.RateTest(test2.TestId, 4, "Friendly but could be more detailed");

            var test3 = testHelper.RecordTest(
                "OpenAI", 
                "concise", 
                "How do I reset my password?",
                "Visit password reset page.",
                750.2
            );
            testHelper.RateTest(test3.TestId, 3, "Too brief, lacks guidance");

            // Generate and display report
            Console.WriteLine(testHelper.GenerateReport());

            // Get specific data
            Console.WriteLine($"\nOpenAI average rating: {testHelper.GetAverageRating("OpenAI"):F2}");
            Console.WriteLine($"Tests with professional tone: {testHelper.GetTestsByTone("professional").Count}");

            // Export to file
            testHelper.ExportReport("ai_test_report.txt");
        }
    }
}