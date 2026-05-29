using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace cybersecurity_awareness_chatbot
{
    public partial class MainWindow : Window
    {
        private ChatbotEngine chatbot;
        private bool isProcessing = false;
        private string UserName;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Initialize chatbot
            chatbot = new ChatbotEngine();

            // Subscribe to sentiment delegate event
            chatbot.OnSentimentDetected += Chatbot_OnSentimentDetected;

            // Step 1: Play audio greeting (from Part 1)
            await PlayVoiceGreeting();

            // Step 2: Load and display JPEG logo
            LoadLogoImage();

            // Step 3: Ask for user name
            await AskUserName();

            // Step 4: Show welcome message
            await ShowWelcomeMessage();

            // Store user name in memory
            chatbot.RememberUserInfo("user_name", UserName);

            // Update status bar
            UpdateMemoryStatus();
            UserStatusText.Text = $"User: {UserName}";
            StatusText.Text = "Ready to assist with cybersecurity";

            // Update topic count
            TopicCountText.Text = $"{chatbot.GetAvailableTopics().Count} Topics";

            // Enable input
            InputTextBox.IsEnabled = true;
            SendButton.IsEnabled = true;
            InputTextBox.Focus();
        }

        private void Chatbot_OnSentimentDetected(string sentiment, string responseContext)
        {
            // Delegate event handler - logs sentiment changes (meets delegate requirement)
            System.Diagnostics.Debug.WriteLine($"[Sentiment Event] {sentiment} detected. Response starts with: {responseContext}");
        }

        private void LoadLogoImage()
        {
            try
            {
                // Try multiple possible locations for the logo
                string[] possiblePaths = {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "chatbotlogo.jpeg"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "chatbotlogo.jpg"),
                    Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "chatbotlogo.jpeg"),
                    Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "chatbotlogo.jpg")
                };

                string imagePath = null;
                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        imagePath = path;
                        break;
                    }
                }

                if (imagePath != null && File.Exists(imagePath))
                {
                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath);
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    LogoImage.Source = bitmap;
                    LogoImage.Visibility = Visibility.Visible;
                    StatusText.Text = "Logo loaded successfully";
                }
                else
                {
                    LogoImage.Visibility = Visibility.Collapsed;
                    StatusText.Text = "Logo file not found";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logo error: {ex.Message}");
                LogoImage.Visibility = Visibility.Collapsed;
                StatusText.Text = "Logo loading failed";
            }
        }

        private async Task PlayVoiceGreeting()
        {
            try
            {
                // Try multiple possible locations for the audio file
                string[] possiblePaths = {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav"),
                    Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "greeting.wav")
                };

                string soundPath = null;
                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        soundPath = path;
                        break;
                    }
                }

                if (soundPath != null && File.Exists(soundPath))
                {
                    StatusText.Text = "Playing audio greeting...";

                    using (SoundPlayer player = new SoundPlayer(soundPath))
                    {
                        player.PlaySync();
                    }

                    StatusText.Text = "Audio greeting completed";
                    await Task.Delay(500);
                }
                else
                {
                    StatusText.Text = "Audio file not found, continuing with text";
                    AddBotMessage("(Voice greeting unavailable - text mode only)");
                    await Task.Delay(1000);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Audio error: {ex.Message}");
                StatusText.Text = "Audio playback failed";
                await Task.Delay(1000);
            }
        }

        private async Task AskUserName()
        {
            InputTextBox.IsEnabled = false;
            SendButton.IsEnabled = false;

            string name = await ShowNameInputDialog();

            while (string.IsNullOrWhiteSpace(name))
            {
                AddBotMessage("Name cannot be empty. Please enter your name.");
                name = await ShowNameInputDialog();
            }

            UserName = name.Trim();

            AddUserMessage(UserName);
            AddBotMessage($"Thank you, {UserName}! I'll remember your name.");
        }

        private async Task<string> ShowNameInputDialog()
        {
            var tcs = new TaskCompletionSource<string>();

            Window dialog = new Window
            {
                Title = "Welcome - Enter Your Name",
                Width = 400,
                Height = 180,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Colors.White)
            };

            StackPanel panel = new StackPanel { Margin = new Thickness(20) };

            TextBlock instruction = new TextBlock
            {
                Text = "Please enter your name:",
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 15),
                Foreground = new SolidColorBrush(Colors.Black)
            };

            TextBox nameBox = new TextBox
            {
                FontSize = 14,
                Padding = new Thickness(8),
                Margin = new Thickness(0, 0, 0, 15),
                MinHeight = 35
            };

            StackPanel buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            Button okButton = new Button
            {
                Content = "Start Chatting",
                Width = 120,
                Height = 35,
                Margin = new Thickness(5, 0, 0, 0),
                //aBackground = new SolidColorBrush(Color.FromRgb(74, 144, 226)),
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeights.Bold,
                Cursor = Cursors.Hand
            };

            okButton.Click += (s, e) =>
            {
                tcs.TrySetResult(nameBox.Text);
                dialog.Close();
            };

            nameBox.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    tcs.TrySetResult(nameBox.Text);
                    dialog.Close();
                }
            };

            buttonPanel.Children.Add(okButton);
            panel.Children.Add(instruction);
            panel.Children.Add(nameBox);
            panel.Children.Add(buttonPanel);

            dialog.Content = panel;
            dialog.ShowDialog();

            string result = await tcs.Task;
            return result ?? "";
        }

        private async Task ShowWelcomeMessage()
        {
            AddBotMessage($"Welcome to the Cybersecurity Awareness Chatbot, {UserName}!");
            AddBotMessage("I can assist you with passwords, scams, privacy, phishing, two-factor authentication, malware, updates, and WiFi security.");
            AddBotMessage("What cybersecurity topic would you like to learn about? (Try 'Tell me about password safety')");
            await Task.Delay(500);
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await ProcessUserInput();
        }

        private async void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !isProcessing && InputTextBox.IsEnabled)
            {
                e.Handled = true;
                await ProcessUserInput();
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ChatStackPanel.Children.Clear();
            AddBotMessage("Chat history cleared. How can I assist you with cybersecurity today?");
            StatusText.Text = "Chat history cleared";
        }

        private void TopicsButton_Click(object sender, RoutedEventArgs e)
        {
            var topics = chatbot.GetAvailableTopics();
            string topicsList = "Available topics: " + string.Join(", ", topics) +
                               "\n\nTry asking: 'Tell me about [topic]' or 'Give me tips on [topic]'";
            AddBotMessage(topicsList);
        }

        private async Task ProcessUserInput()
        {
            if (isProcessing || string.IsNullOrEmpty(UserName)) return;

            string input = InputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                AddBotMessage("Please enter a message or question about cybersecurity.");
                return;
            }

            isProcessing = true;
            InputTextBox.IsEnabled = false;
            SendButton.IsEnabled = false;

            AddUserMessage(input);
            InputTextBox.Clear();

            await Task.Delay(100);

            if (input.ToLower().Contains("exit") || input.ToLower().Contains("quit") || input.ToLower().Contains("bye"))
            {
                AddBotMessage($"Stay safe online, {UserName}! Remember to use strong passwords and enable two-factor authentication. Goodbye!");
                await Task.Delay(1500);
                Application.Current.Shutdown();
                return;
            }

            var sentiment = ChatbotEngine.Sentiment.Neutral;
            string response = chatbot.GetResponse(input, out sentiment);

            UpdateSentimentDisplay(sentiment);
            await TypeBotResponse(response);

            StatusText.Text = $"Last response: {DateTime.Now.ToShortTimeString()}";
            UpdateMemoryStatus();

            InputTextBox.IsEnabled = true;
            SendButton.IsEnabled = true;
            isProcessing = false;
            InputTextBox.Focus();
        }

        private async Task TypeBotResponse(string message)
        {
            var border = new Border
            {
                Style = (Style)FindResource("BotMessageStyle")
            };

            var textBlock = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };

            border.Child = textBlock;
            ChatStackPanel.Children.Add(border);

            for (int i = 0; i <= message.Length; i++)
            {
                textBlock.Text = $"Bot: {message.Substring(0, i)}";
                await Task.Delay(8);
                ScrollToBottom();
            }
        }

        private void AddUserMessage(string message)
        {
            var border = new Border
            {
                Style = (Style)FindResource("UserMessageStyle")
            };

            var textBlock = new TextBlock
            {
                Text = $"You: {message}",
                TextWrapping = TextWrapping.Wrap,
                Foreground = System.Windows.Media.Brushes.White,
                FontSize = 13
            };

            border.Child = textBlock;
            ChatStackPanel.Children.Add(border);
            ScrollToBottom();
        }

        private void AddBotMessage(string message)
        {
            var border = new Border
            {
                Style = (Style)FindResource("BotMessageStyle")
            };

            var textBlock = new TextBlock
            {
                Text = $"Bot: {message}",
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13
            };

            border.Child = textBlock;
            ChatStackPanel.Children.Add(border);
            ScrollToBottom();
        }

        private void UpdateSentimentDisplay(ChatbotEngine.Sentiment sentiment)
        {
            switch (sentiment)
            {
                case ChatbotEngine.Sentiment.Positive:
                    SentimentText.Text = "Positive";
                    SentimentText.Foreground = new SolidColorBrush(Colors.Green);
                    break;
                case ChatbotEngine.Sentiment.Worried:
                    SentimentText.Text = "Worried";
                    SentimentText.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case ChatbotEngine.Sentiment.Curious:
                    SentimentText.Text = "Curious";
                    SentimentText.Foreground = new SolidColorBrush(Colors.Blue);
                    break;
                case ChatbotEngine.Sentiment.Frustrated:
                    SentimentText.Text = "Frustrated";
                    SentimentText.Foreground = new SolidColorBrush(Colors.Red);
                    break;
                default:
                    SentimentText.Text = "Neutral";
                    SentimentText.Foreground = new SolidColorBrush(Colors.Gray);
                    break;
            }
        }

        private void UpdateMemoryStatus()
        {
            if (chatbot != null)
            {
                int memoryCount = chatbot.GetMemoryCount();

                if (memoryCount > 0)
                {
                    MemoryStatusText.Text = $"{memoryCount} item(s)";
                    MemoryStatusText.Foreground = new SolidColorBrush(Colors.LightGreen);
                }
                else
                {
                    MemoryStatusText.Text = "Active";
                    MemoryStatusText.Foreground = new SolidColorBrush(Colors.LightBlue);
                }

                string favoriteTopic = chatbot.RecallUserInfo("favorite_topic");
                if (favoriteTopic != null)
                {
                    TopicIndicator.Text = $"Interested in: {favoriteTopic}";
                }
                else
                {
                    TopicIndicator.Text = "Ready to assist";
                }
            }
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer.ScrollToBottom();
        }
    }
}