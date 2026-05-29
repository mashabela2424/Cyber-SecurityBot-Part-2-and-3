using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace cybersecurity_awareness_chatbot
{
    // Delegate for sentiment detection events (meets delegate requirement)
    public delegate void SentimentDetectedHandler(string sentiment, string responseContext);

    public class ChatbotEngine
    {
        // Event using the delegate
        public event SentimentDetectedHandler OnSentimentDetected;

        // User memory storage
        private Dictionary<string, string> userMemory = new Dictionary<string, string>();
        private string currentTopic = "";
        private List<string> conversationHistory = new List<string>();

        // Keyword responses (Dictionary for efficient lookup)
        // Each keyword has a List of responses - INCLUDING original Part 1 responses
        private Dictionary<string, List<string>> keywordResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["password"] = new List<string>
            {
                // Original Part 1 response
                "Use strong passwords with letters, numbers, and symbols.",
                // New Part 2 responses
                "Use strong passwords with at least 12 characters, mixing uppercase, lowercase, numbers, and symbols!",
                "Never reuse passwords across different accounts - each account needs its own unique password!",
                "Consider using a password manager to generate and store complex passwords securely!",
                "Avoid using personal information like birthdays or pet names in your passwords!"
            },
            ["phishing"] = new List<string>
            {
                // Original Part 1 response
                "Phishing tricks you into giving personal info. Be careful of suspicious emails.",
                // New Part 2 responses
                "Check email sender addresses carefully - scammers use addresses that look similar to real ones!",
                "Never click links in suspicious emails - hover to see the actual URL first!",
                "Legitimate companies never ask for passwords or 2FA codes via email!",
                "Look for spelling mistakes and urgent language - these are common phishing tactics!"
            },
            ["safe browsing"] = new List<string>
            {
                // Original Part 1 response
                "Always check for HTTPS and avoid unknown links.",
                // New Part 2 responses
                "Always check for HTTPS and the padlock icon before entering personal information!",
                "Avoid using public WiFi for banking or shopping - use mobile data instead!",
                "Use a VPN on public networks to encrypt your traffic!",
                "Secure your home WiFi with WPA2 or WPA3 encryption and a strong password!"
            },
            ["scam"] = new List<string>
            {
                // Original Part 1 style response
                "Scams try to steal your money or information. Always verify before trusting.",
                // New Part 2 responses
                "Never share personal information with unsolicited callers or emails, even if they seem legitimate!",
                "If someone calls claiming to be from your bank, hang up and call the official number on their website!",
                "Research before investing - cryptocurrency and 'get rich quick' schemes are often scams!",
                "Never send money to someone you've only met online, no matter how convincing their story!"
            },
            ["privacy"] = new List<string>
            {
                // Original Part 1 style response
                "Protect your privacy by limiting what you share online.",
                // New Part 2 responses
                "Review your social media privacy settings regularly - set profiles to 'friends only'!",
                "Check which apps have access to your location, camera, and microphone on your devices!",
                "Use end-to-end encrypted messaging apps like Signal or WhatsApp for sensitive conversations!",
                "Consider using a VPN to protect your browsing privacy, especially on public WiFi!"
            },
            ["2fa"] = new List<string>
            {
                // Original Part 1 style response
                "Two-factor authentication adds an extra layer of security to your accounts.",
                // New Part 2 responses
                "Two-Factor Authentication adds a second verification step - enable it everywhere possible!",
                "Use authenticator apps (Google Authenticator, Authy) instead of SMS when possible!",
                "Save backup codes in a safe place in case you lose access to your 2FA device!",
                "Never share 2FA codes with anyone - not even 'tech support'!"
            },
            ["malware"] = new List<string>
            {
                // Original Part 1 style response
                "Malware is malicious software. Keep your antivirus updated.",
                // New Part 2 responses
                "Keep your antivirus software updated and run regular system scans!",
                "Don't download software from untrusted websites - use official sources only!",
                "Be cautious with email attachments, even from people you know!",
                "Keep your operating system and apps updated - patches fix security holes!"
            },
            ["update"] = new List<string>
            {
                // Original Part 1 style response
                "Keep your software updated to fix security vulnerabilities.",
                // New Part 2 responses
                "Enable automatic updates for your operating system and applications!",
                "Don't ignore update notifications - they often fix critical security vulnerabilities!",
                "Set your devices to update during off-hours to avoid interruptions!",
                "Old, unpatched software is a hacker's favorite target!"
            },
            ["wifi"] = new List<string>
            {
                // Original Part 1 style response
                "Secure your WiFi with a strong password and encryption.",
                // New Part 2 responses
                "Avoid using public WiFi for banking or shopping - use mobile data instead!",
                "Use a VPN on public networks to encrypt your traffic!",
                "Secure your home WiFi with WPA2 or WPA3 encryption and a strong password!",
                "Turn off WiFi auto-connect to prevent connecting to malicious hotspots!"
            }
        };

        // General conversation responses (including original Part 1)
        private List<string> greetingResponses = new List<string>
        {
            // Original Part 1 style
            "Hello! How can I help you stay safe online today?",
            // New Part 2 responses
            "Hi there! Ready to learn about cybersecurity?",
            "Welcome back! What cybersecurity topic would you like to explore?"
        };

        private List<string> helpResponses = new List<string>
        {
            // Original Part 1 responses
            "You can ask about passwords, phishing, and safe browsing.",
            // New Part 2 responses
            "You can ask me about: passwords, scams, privacy, phishing, 2FA, malware, updates, and WiFi security!",
            "Try asking: 'Tell me about password safety' or 'What are phishing tips?' or 'How can I protect my privacy?'",
            "I can help with cybersecurity topics! Just ask me anything about online safety."
        };

        private List<string> defaultResponses = new List<string>
        {
            // Original Part 1 response
            "I didn't quite understand that. Could you rephrase?",
            // New Part 2 responses
            "I'm not sure I understand. Could you rephrase that? Try asking about passwords, scams, or privacy!",
            "Hmm, I didn't quite get that. Would you like to know about cybersecurity topics like phishing or 2FA?",
            "I'm still learning! Could you ask me about specific topics like password safety or online privacy?"
        };

        private Random random = new Random();

        // Sentiment detection
        public enum Sentiment
        {
            Positive, Neutral, Worried, Curious, Frustrated
        }

        public Sentiment DetectSentiment(string input)
        {
            string lowerInput = input.ToLower();

            if (lowerInput.Contains("worried") || lowerInput.Contains("scared") || lowerInput.Contains("nervous") ||
                lowerInput.Contains("concerned") || lowerInput.Contains("afraid") || lowerInput.Contains("anxious"))
                return Sentiment.Worried;

            if (lowerInput.Contains("frustrated") || lowerInput.Contains("annoyed") || lowerInput.Contains("angry") ||
                lowerInput.Contains("confused") || lowerInput.Contains("difficult") || lowerInput.Contains("hard"))
                return Sentiment.Frustrated;

            if (lowerInput.Contains("curious") || lowerInput.Contains("interested") || lowerInput.Contains("want to learn") ||
                lowerInput.Contains("tell me") || lowerInput.Contains("explain"))
                return Sentiment.Curious;

            if (lowerInput.Contains("good") || lowerInput.Contains("great") || lowerInput.Contains("thanks") ||
                lowerInput.Contains("helpful") || lowerInput.Contains("awesome") || lowerInput.Contains("thank"))
                return Sentiment.Positive;

            return Sentiment.Neutral;
        }

        public string GetSentimentResponse(Sentiment sentiment, string originalResponse)
        {
            // Fire delegate event for logging/UI updates
            OnSentimentDetected?.Invoke(sentiment.ToString(), originalResponse.Length > 50 ? originalResponse.Substring(0, 50) : originalResponse);

            switch (sentiment)
            {
                case Sentiment.Worried:
                    return "It's completely understandable to feel worried. " + originalResponse +
                           " Remember, being aware is the first step to staying safe!";

                case Sentiment.Frustrated:
                    return "I understand cybersecurity can be frustrating. Let me simplify it for you: " +
                           originalResponse + " Take it one step at a time!";

                case Sentiment.Curious:
                    return "Great question! I'm glad you're curious about this. " + originalResponse +
                           " Would you like to know more? Just ask for 'more tips'!";

                case Sentiment.Positive:
                    return "I'm glad you find this helpful! " + originalResponse;

                default:
                    return originalResponse;
            }
        }

        // Memory functions
        public void RememberUserInfo(string key, string value)
        {
            if (!userMemory.ContainsKey(key))
                userMemory.Add(key, value);
            else
                userMemory[key] = value;
        }

        public string RecallUserInfo(string key)
        {
            return userMemory.ContainsKey(key) ? userMemory[key] : null;
        }

        public void SetCurrentTopic(string topic)
        {
            currentTopic = topic;
        }

        public string GetCurrentTopic()
        {
            return currentTopic;
        }

        public void AddToHistory(string message)
        {
            conversationHistory.Add(message);
            if (conversationHistory.Count > 20)
                conversationHistory.RemoveAt(0);
        }

        public bool WantsMoreInfo(string input)
        {
            string lowerInput = input.ToLower();
            return lowerInput.Contains("more") || lowerInput.Contains("another") ||
                   lowerInput.Contains("continue") || lowerInput.Contains("tell me more") ||
                   lowerInput.Contains("explain more") || lowerInput.Contains("elaborate") ||
                   lowerInput.Contains("another tip");
        }

        public bool WantsToRestart(string input)
        {
            string lowerInput = input.ToLower();
            return lowerInput.Contains("start over") || lowerInput.Contains("restart") ||
                   lowerInput.Contains("reset");
        }

        // Main response generation
        public string GetResponse(string userInput, out Sentiment detectedSentiment)
        {
            detectedSentiment = DetectSentiment(userInput);
            string lowerInput = userInput.ToLower();

            AddToHistory(userInput);

            // Check for continuation requests
            if (WantsMoreInfo(lowerInput) && !string.IsNullOrEmpty(currentTopic))
            {
                if (keywordResponses.ContainsKey(currentTopic))
                {
                    string response = GetRandomResponse(currentTopic);
                    return GetSentimentResponse(detectedSentiment,
                        $"Here's another tip about {currentTopic}: {response}");
                }
            }

            // Check for restart requests
            if (WantsToRestart(lowerInput))
            {
                currentTopic = "";
                return "Let's start over! What would you like to know about cybersecurity?";
            }

            // ========== NAME RECALL - FIX ADDED HERE ==========
            // Check if user is asking if bot remembers their name
            if (lowerInput.Contains("remember my name") || lowerInput.Contains("do you know my name") ||
                lowerInput.Contains("what is my name") || lowerInput.Contains("my name") ||
                lowerInput.Contains("do you remember") && lowerInput.Contains("name"))
            {
                string storedName = RecallUserInfo("user_name");
                if (!string.IsNullOrEmpty(storedName))
                {
                    return GetSentimentResponse(detectedSentiment,
                        $"Of course I remember you, {storedName}! You told me your name earlier. How can I help you with cybersecurity today?");
                }
                else
                {
                    return GetSentimentResponse(detectedSentiment,
                        "I don't think you've told me your name yet. What should I call you?");
                }
            }
            // ========== END OF NAME RECALL FIX ==========

            // Extract user interests for memory
            if (lowerInput.Contains("interested in") || lowerInput.Contains("like to learn about") ||
                lowerInput.Contains("i want to learn") || lowerInput.Contains("teach me about"))
            {
                foreach (var keyword in keywordResponses.Keys)
                {
                    if (lowerInput.Contains(keyword))
                    {
                        RememberUserInfo("favorite_topic", keyword);
                        return GetSentimentResponse(detectedSentiment,
                            $"Great! I'll remember that you're interested in {keyword}. " +
                            GetRandomResponse(keyword) +
                            " You can ask me for 'more tips' anytime!");
                    }
                }
            }

            // Check for personal info in memory (name) - storing the name
            if (lowerInput.Contains("my name is") || lowerInput.Contains("call me"))
            {
                var match = Regex.Match(lowerInput, @"(?:name is|call me)\s+(\w+)");
                if (match.Success)
                {
                    string name = match.Groups[1].Value;
                    string capitalizedName = char.ToUpper(name[0]) + name.Substring(1);
                    RememberUserInfo("user_name", capitalizedName);
                    return GetSentimentResponse(detectedSentiment,
                        $"Nice to meet you, {capitalizedName}! " +
                        GetRandomResponse("password"));
                }
            }

            // Check for "how are you" - Original Part 1 response
            if (lowerInput.Contains("how are you"))
            {
                return GetSentimentResponse(detectedSentiment, "I'm great! Thanks for asking. How can I help you with cybersecurity today?");
            }

            // Check for "purpose" - Original Part 1 response
            if (lowerInput.Contains("purpose") || lowerInput.Contains("what is your purpose") || lowerInput.Contains("why do you exist"))
            {
                return GetSentimentResponse(detectedSentiment, "I help you stay safe online by teaching cybersecurity. My purpose is to educate South African citizens about online threats.");
            }

            // Check for "what can i ask" or "ask" - Original Part 1 response
            if (lowerInput.Contains("what can i ask") || lowerInput.Contains("what can i say") ||
                (lowerInput.Contains("ask") && !lowerInput.Contains("password") && !lowerInput.Contains("phishing")))
            {
                return GetSentimentResponse(detectedSentiment, "You can ask about passwords, phishing, and safe browsing, plus many more topics like scams, privacy, 2FA, malware, updates, and WiFi security!");
            }

            // Greeting detection
            if (lowerInput.Contains("hello") || lowerInput.Contains("hi") || lowerInput.Contains("hey") ||
                lowerInput.Contains("good morning") || lowerInput.Contains("good afternoon"))
            {
                string name = RecallUserInfo("user_name");
                string greeting = name != null ? $"Hello again, {name}! " : "Hello! ";
                return GetSentimentResponse(detectedSentiment,
                    greeting + greetingResponses[random.Next(greetingResponses.Count)]);
            }

            // Help detection
            if (lowerInput.Contains("help") || lowerInput.Contains("what can you do") ||
                lowerInput.Contains("capabilities") || lowerInput.Contains("what do you know"))
            {
                return GetSentimentResponse(detectedSentiment,
                    helpResponses[random.Next(helpResponses.Count)]);
            }

            // Check for keywords
            foreach (var keyword in keywordResponses.Keys)
            {
                if (lowerInput.Contains(keyword))
                {
                    SetCurrentTopic(keyword);
                    string response = GetRandomResponse(keyword);

                    // Personalize based on memory
                    string favoriteTopic = RecallUserInfo("favorite_topic");
                    if (favoriteTopic != null && favoriteTopic.Equals(keyword, StringComparison.OrdinalIgnoreCase) &&
                        conversationHistory.Count > 5)
                    {
                        response = $"Since you're interested in {favoriteTopic}, here's a key tip: " + response;
                    }

                    return GetSentimentResponse(detectedSentiment, response);
                }
            }

            // Default response for unknown input
            string defaultResponse = defaultResponses[random.Next(defaultResponses.Count)];
            return GetSentimentResponse(detectedSentiment, defaultResponse);
        }

        private string GetRandomResponse(string keyword)
        {
            if (keywordResponses.ContainsKey(keyword))
            {
                var responses = keywordResponses[keyword];
                return responses[random.Next(responses.Count)];
            }
            return "Let me help you with cybersecurity. What specific topic interests you?";
        }

        public List<string> GetAvailableTopics()
        {
            return keywordResponses.Keys.ToList();
        }

        public Dictionary<string, string> GetMemoryContents()
        {
            return new Dictionary<string, string>(userMemory);
        }

        public int GetMemoryCount()
        {
            return userMemory.Count;
        }
    }
}