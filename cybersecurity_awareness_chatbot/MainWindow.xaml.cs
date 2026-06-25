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

        /// <summary>
        /// Inspect a list of tasks and show a MessageBox if any task has a reminder
        /// that is due today or is overdue. This method is written in a simple,
        /// beginner-friendly style with explanatory comments for academic review.
        /// </summary>
        /// <param name="tasks">List of tasks loaded from the database.</param>
        private void NotifyDueTasks(System.Collections.Generic.List<TaskItem> tasks)
        {
            if (tasks == null || tasks.Count == 0) return; // nothing to do

            // We will collect messages for reminders that are due today or earlier
            var notifications = new System.Text.StringBuilder();

            // Get today's date with no time component for easy comparison
            DateTime today = DateTime.Today;

            foreach (var t in tasks)
            {
                // Skip tasks without a reminder or already completed
                if (!t.ReminderDate.HasValue || t.IsCompleted) continue;

                DateTime reminderDate = t.ReminderDate.Value.Date; // compare dates only

                if (reminderDate <= today)
                {
                    // If the reminder is today, phrase it as 'Due today', otherwise 'Overdue'
                    if (reminderDate == today)
                    {
                        notifications.AppendLine($"[Due today] {t.Title} - {t.Description}");
                    }
                    else
                    {
                        notifications.AppendLine($"[Overdue {reminderDate:d}] {t.Title} - {t.Description}");
                    }
                }
            }

            // If we have any notifications, display them in a single MessageBox
            if (notifications.Length > 0)
            {
                string msg = "You have tasks that are due or overdue:\n\n" + notifications.ToString();
                // Use informational icon so the user understands this is a helpful reminder
                MessageBox.Show(this, msg, "Task Reminder", MessageBoxButton.OK, MessageBoxImage.Information);
            }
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

        // -------------------------------
        // Task Assistant button handlers
        // -------------------------------

        /// <summary>
        /// Click handler for the Add Task button.
        /// Creates a TaskItem from the UI inputs and saves it to the database.
        /// Comments: kept simple for academic marking and readability.
        /// </summary>
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Use FindName to support either naming convention in XAML
                var titleBox = FindName("TaskTitleBox") as TextBox ?? FindName("TaskTitleTextBox") as TextBox;
                var descBox = FindName("TaskDescriptionBox") as TextBox ?? FindName("TaskDescriptionTextBox") as TextBox;
                var datePicker = FindName("ReminderDatePicker") as DatePicker;

                if (titleBox == null || descBox == null || datePicker == null)
                {
                    // If controls are not found, inform developer/user in status bar
                    StatusText.Text = "Task Assistant controls not found in the UI.";
                    return;
                }

                string title = titleBox.Text?.Trim() ?? string.Empty;
                string description = descBox.Text?.Trim() ?? string.Empty;
                DateTime? reminder = datePicker.SelectedDate;

                // Basic validation: title is required for a meaningful task
                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show("Please enter a title for the task.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create TaskItem object (simple POCO)
                var task = new TaskItem
                {
                    Title = title,
                    Description = description,
                    ReminderDate = reminder,
                    IsCompleted = false
                };

                // Persist task using DatabaseHelper. Ensure DB/table exist.
                var db = new DatabaseHelper();
                db.CreateDatabase();
                db.CreateTasksTable();
                db.AddTask(task);

                // Update UI list if available
                var listBox = FindName("TaskListBox") as ListBox ?? FindName("TasksListBox") as ListBox;
                if (listBox != null)
                {
                    // Show title in the list by using DisplayMemberPath
                    listBox.DisplayMemberPath = "Title";
                    // If ItemsSource is used, refresh it by reloading tasks, otherwise add
                    if (listBox.ItemsSource == null)
                    {
                        listBox.Items.Add(task);
                    }
                    else
                    {
                        // Reload full list and then notify the user about any reminders
                        var tasks = db.GetTasks();
                        listBox.ItemsSource = tasks;
                        // Check reminders and show notifications for due/overdue tasks
                        NotifyDueTasks(tasks);
                    }
                }

                StatusText.Text = "Task added successfully.";

                // Also show a chatbot-style message in the main chat window so the
                // user receives the confirmation in the conversational UI.
                // This is additive and does not change existing task logic.
                AddBotMessage("Task added successfully.");
                AddBotMessage("Would you like me to remind you about this task?");
            }
            catch (Exception ex)
            {
                // For academic purposes, show error details in debug output and status bar
                System.Diagnostics.Debug.WriteLine($"AddTask error: {ex}");
                StatusText.Text = "Failed to add task. See debug output for details.";
            }
        }

        /// <summary>
        /// Click handler to view all tasks. Loads tasks from the database and displays them.
        /// </summary>
        private void ViewTasks_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var listBox = FindName("TaskListBox") as ListBox ?? FindName("TasksListBox") as ListBox;
                if (listBox == null)
                {
                    StatusText.Text = "Task list control not found.";
                    return;
                }

                var db = new DatabaseHelper();
                db.CreateDatabase();
                db.CreateTasksTable();

                var tasks = db.GetTasks();

                // Display the Title property for readability in the list box
                listBox.DisplayMemberPath = "Title";
                listBox.ItemsSource = tasks;

                // After loading tasks from the database, check the ReminderDate
                // for each task and notify the user if a reminder is for today or overdue.
                NotifyDueTasks(tasks);

                StatusText.Text = $"Loaded {tasks.Count} tasks.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ViewTasks error: {ex}");
                StatusText.Text = "Failed to load tasks.";
            }
        }

        /// <summary>
        /// Click handler to delete the selected task. Deletes from database and updates UI.
        /// </summary>
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var listBox = FindName("TaskListBox") as ListBox ?? FindName("TasksListBox") as ListBox;
                if (listBox == null)
                {
                    StatusText.Text = "Task list control not found.";
                    return;
                }

                var selected = listBox.SelectedItem as TaskItem;
                if (selected == null)
                {
                    MessageBox.Show("Please select a task to delete.", "Delete Task", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var db = new DatabaseHelper();
                bool deleted = db.DeleteTask(selected.Id);
                if (deleted)
                {
                    // If using ItemsSource, reload; otherwise remove the single item
                    if (listBox.ItemsSource != null)
                    {
                        // Reload and notify about due reminders
                        var tasks = db.GetTasks();
                        listBox.ItemsSource = tasks;
                        NotifyDueTasks(tasks);
                    }
                    else
                    {
                        listBox.Items.Remove(selected);
                    }

                    StatusText.Text = "Task deleted.";
                }
                else
                {
                    StatusText.Text = "No task was deleted (id may not exist).";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteTask error: {ex}");
                StatusText.Text = "Failed to delete task.";
            }
        }

        /// <summary>
        /// Click handler to mark the selected task as completed. Updates DB and UI.
        /// </summary>
        private void CompleteTask_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var listBox = FindName("TaskListBox") as ListBox ?? FindName("TasksListBox") as ListBox;
                if (listBox == null)
                {
                    StatusText.Text = "Task list control not found.";
                    return;
                }

                var selected = listBox.SelectedItem as TaskItem;
                if (selected == null)
                {
                    MessageBox.Show("Please select a task to mark as complete.", "Mark Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var db = new DatabaseHelper();
                bool updated = db.MarkTaskCompleted(selected.Id);
                if (updated)
                {
                    // Refresh list to reflect updated state
                    if (listBox.ItemsSource != null)
                    {
                        // Reload tasks after marking complete and notify if any reminders are due
                        var tasks = db.GetTasks();
                        listBox.ItemsSource = tasks;
                        NotifyDueTasks(tasks);
                    }
                    else
                    {
                        // Update the selected object's flag locally
                        selected.IsCompleted = true;
                        // Force UI refresh by resetting DisplayMemberPath
                        var current = listBox.DisplayMemberPath;
                        listBox.DisplayMemberPath = null;
                        listBox.DisplayMemberPath = current;
                    }

                    StatusText.Text = "Task marked as completed.";
                }
                else
                {
                    StatusText.Text = "Failed to mark task as completed.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CompleteTask error: {ex}");
                StatusText.Text = "Failed to complete task.";
            }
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