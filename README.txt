CYBERSECURITY AWARENESS CHATBOT - PART 2

README Documentation

===============================================================================

PROJECT OVERVIEW

===============================================================================

This is a Cybersecurity Awareness Chatbot developed to educates
users about online safety practices including password safety, phishing
detection, scam prevention, privacy protection, and more.

The application features:

- Voice Greeting - Audio welcome message on startup
- Graphical User Interface - Professional WPF application
- Memory System - Remembers user name and preferences
- Sentiment Detection - Detects user emotions and responds empathetically
- Random Responses - Varied responses for engaging conversations
- Natural Conversation Flow - Handles follow-up questions

===============================================================================

TECHNOLOGY STACK

===============================================================================

C# .NET - Core programming language
WPF (Windows Presentation Foundation) - Graphical User Interface
System.Media - Audio playback for voice greeting
Generic Collections (Dictionary, List) - Response management and memory storage
Delegates and Events - Sentiment detection notification system

===============================================================================

PREREQUISITES

===============================================================================

Before running this application, ensure you have:

Visual Studio 2022 or newer - Download from visualstudio.microsoft.com
.NET Desktop Development Workload - Installed with Visual Studio
.NET Runtime 6.0 or newer - Included with Visual Studio
Windows Operating System 10 or 11 - Required for WPF and SoundPlayer

===============================================================================

PROJECT FILES STRUCTURE

===============================================================================

cybersecurity_awareness_chatbot/
|
|-- ChatbotEngine.cs          # Core chatbot logic (responses, memory, sentiment)
|-- MainWindow.xaml           # GUI layout and styling
|-- MainWindow.xaml.cs        # GUI event handlers and UI logic
|-- Program.cs                # Application entry point
|-- App.xaml                  # Application resources
|-- greeting.wav              # Voice greeting audio file
|-- chatbotlogo.jpeg          # Logo image displayed in header
|-- README.md                 # This documentation file

===============================================================================

STEP BY STEP SETUP INSTRUCTIONS

===============================================================================

STEP 1: OPEN THE PROJECT IN VISUAL STUDIO

Launch Visual Studio 2022
Click "Open a project or solution"
Navigate to the project folder
Select cybersecurity_awareness_chatbot.csproj
Click "Open"

STEP 2: VERIFY FILE PROPERTIES (CRITICAL FOR AUDIO AND LOGO)

For both greeting.wav and chatbotlogo.jpeg:

Right-click the file in Solution Explorer
Select Properties
Set Build Action to "Content"
Set Copy to Output Directory to "Copy if newer"

STEP 3: BUILD THE SOLUTION

Click Build in the top menu
Select Build Solution or press Ctrl + Shift + B
Check the Output window for any errors

STEP 4: RUN THE APPLICATION

Press F5 or click Debug then Start Debugging
The application window will open

===============================================================================

RUNNING THE APPLICATION - STEP BY STEP

===============================================================================

STEP 1: APPLICATION STARTUP

When you first run the application:

- Audio Greeting plays - A voice welcomes you if greeting.wav is found
- Logo Display appears - The cybersecurity logo shows in the header
- Status Bar shows initialization progress at the bottom

STEP 2: ENTER YOUR NAME

A dialog box will appear asking for your name:

Welcome - Enter Your Name
Please enter your name to begin:
[ Text box for your name ]
[ Start Chatting button ]

Type your name in the text box
Click "Start Chatting" or press Enter
The chatbot will remember your name throughout the conversation

STEP 3: CHAT INTERFACE OVERVIEW

After entering your name, the main chat interface appears with:

- Header area displaying the logo and title
- Sentiment indicator showing detected user emotion
- Chat area with message bubbles for conversation
- Input area with text box and buttons
- Status bar showing system status and memory usage

STEP 4: SENDING MESSAGES

Option A - Using Send Button:
Type your message in the text box
Click the "Send" button

Option B - Using Keyboard:
Type your message
Press the Enter key to send

Option C - Quick Topics:
Click the "Topics" button to see all available topics
Type a question about any listed topic

STEP 5: CLEARING CHAT HISTORY

Click the "Clear" button to remove all messages from the chat area
The chatbot will confirm that history has been cleared

STEP 6: EXITING THE APPLICATION

Type any of these commands to exit:
- exit
- quit
- bye

The chatbot will say goodbye and close automatically after 1.5 seconds

===============================================================================

EXAMPLE CONVERSATIONS

===============================================================================

EXAMPLE 1: LEARNING ABOUT PASSWORDS

User: Tell me about password safety

Bot: Use strong passwords with at least 12 characters, mixing uppercase,
     lowercase, numbers, and symbols.

User: Tell me another tip

Bot: Here's another tip about password: Never reuse passwords across
     different accounts - each account needs its own unique password.

===============================================================================

EXAMPLE 2: MEMORY DEMONSTRATION

User: My name is Thabo

Bot: Nice to meet you, Thabo. Use strong passwords with at least 12
     characters, mixing uppercase, lowercase, numbers, and symbols.

User: Hello

Bot: Hello again, Thabo. Ready to learn about cybersecurity.

User: Do you remember my name

Bot: Of course I remember you, Thabo. You told me your name earlier.
     How can I help you with cybersecurity today.

===============================================================================

EXAMPLE 3: SENTIMENT DETECTION

User: I am worried about online scams

Bot: It is completely understandable to feel worried. Never share personal
     information with unsolicited callers or emails, even if they seem
     legitimate. Remember, being aware is the first step to staying safe.

User: This is frustrating, it is so hard to stay safe

Bot: I understand cybersecurity can be frustrating. Let me simplify it for
     you. Use a VPN on public networks to encrypt your traffic. Take it
     one step at a time.

===============================================================================

EXAMPLE 4: ASKING FOR HELP

User: What can you do

Bot: You can ask me about passwords, scams, privacy, phishing, two-factor
     authentication, malware, updates, and WiFi security.

User: Help

Bot: Try asking: Tell me about password safety or What are phishing tips
     or How can I protect my privacy.

===============================================================================

AVAILABLE CYBERSECURITY TOPICS

===============================================================================

PASSWORD - Password safety, strong passwords, password managers
PHISHING - Detecting phishing emails, suspicious links
SCAM - Online scams, investment fraud, impersonation
PRIVACY - Social media privacy, data protection, VPNs
TWO-FACTOR AUTHENTICATION - Authenticator apps, security codes
MALWARE - Viruses, antivirus software, safe downloading
UPDATE - Software updates, security patches
WIFI - Public WiFi safety, home network security
SAFE BROWSING - HTTPS, secure websites, browsing habits

===============================================================================

CODE EXPLANATION

===============================================================================

CHATBOTENGINE.CS

This is the core logic engine of the chatbot.

Key Methods:

DetectSentiment() - Analyzes user input for emotional tone including
worried, curious, frustrated, and positive.

GetSentimentResponse() - Adjusts responses based on detected sentiment,
adding empathetic prefixes for worried or frustrated users.

RememberUserInfo() - Stores user data in a memory Dictionary with a
specific key name.

RecallUserInfo() - Retrieves stored user information by key name.

GetResponse() - Main method that generates chatbot responses by checking
for keywords, sentiment, memory, and conversation flow.

GetRandomResponse() - Randomly selects from multiple response options
stored in Lists for each keyword.

WantsMoreInfo() - Detects if user wants follow-up information by checking
for words like "more", "another", or "tell me more".

The class also contains a delegate declaration:

public delegate void SentimentDetectedHandler(string sentiment, 
    string responseContext);

This delegate creates an event that fires whenever sentiment is detected,
allowing the UI to respond to emotional changes in real time.

===============================================================================

MAINWINDOW.XAML

This file defines the user interface layout using XAML markup language.

UI Elements:

LogoImage - Displays the cybersecurity logo image at the top of the window.

SentimentText - Shows detected user sentiment with color coding. Green for
positive, orange for worried, blue for curious, red for frustrated, gray
for neutral.

ChatStackPanel - Container that holds all chat message bubbles. Messages
stack vertically as they are added.

ChatScrollViewer - Wraps the ChatStackPanel to enable scrolling when
messages exceed the visible area.

InputTextBox - Text field where the user types their messages.

SendButton - Button that triggers message processing when clicked.

ClearButton - Button that clears all messages from the chat history.

TopicsButton - Button that displays a list of available cybersecurity
topics the user can ask about.

StatusBar - Displays application state, user name, and memory status at
the bottom of the window.

The XAML also defines two message styles:

UserMessageStyle - Creates blue rounded bubbles for user messages aligned
to the right with a drop shadow effect.

BotMessageStyle - Creates gray rounded bubbles for bot messages aligned
to the left with a drop shadow effect.

===============================================================================

MAINWINDOW.XAML.CS

This file handles user interaction and user interface events.

Key Methods:

MainWindow_Loaded() - Runs when the window first opens. It initializes
the chatbot, plays the voice greeting, loads the logo, asks for the user's
name, shows the welcome message, and enables the input controls.

FindFile() - Searches multiple locations for the audio and image files.
This method checks the executable directory, project root, current working
directory, and assembly location to find files regardless of where the
application runs from.

PlayVoiceGreeting() - Locates the greeting.wav file and plays it using
SoundPlayer. If the file is not found, it continues without audio and
shows a status message.

LoadLogoImage() - Locates and loads the chatbotlogo.jpeg file into the
Image control. If the file is not found, it hides the logo area and
continues without it.

AskUserName() - Displays a dialog box to collect the user's name. It
validates that the name is not empty and stores it in the chatbot's memory.

ProcessUserInput() - Handles the user's message when sent. It validates
input, checks for exit commands, calls the chatbot engine to get a response,
updates the sentiment display, and shows the response with typing animation.

TypeBotResponse() - Creates a typing animation effect by displaying the
bot's response one character at a time with a short delay between each
character.

UpdateSentimentDisplay() - Changes the sentiment text and color based on
the detected emotion from the chatbot engine.

UpdateMemoryStatus() - Refreshes the status bar to show how many items are
currently stored in the chatbot's memory.

ScrollToBottom() - Automatically scrolls the chat view to show the most
recent message.

===============================================================================

TROUBLESHOOTING

===============================================================================

ISSUE 1: AUDIO NOT PLAYING

Symptoms: No voice greeting when application starts

Solutions:

Verify greeting.wav is in the project folder in Solution Explorer.

Right-click greeting.wav in Solution Explorer and select Properties.
Set Build Action to "Content".
Set Copy to Output Directory to "Copy if newer".

Rebuild the solution by clicking Build then Rebuild Solution.

Ensure the file is a valid PCM WAV format and not an MP3 file renamed
with a .wav extension.

===============================================================================

ISSUE 2: LOGO NOT DISPLAYING

Symptoms: Blank space where logo should appear

Solutions:

Verify chatbotlogo.jpeg is in the project folder in Solution Explorer.

Right-click chatbotlogo.jpeg in Solution Explorer and select Properties.
Set Build Action to "Content".
Set Copy to Output Directory to "Copy if newer".

Try opening the file with an image viewer to confirm it is not corrupted.

Rebuild the solution.

===============================================================================

ISSUE 3: APPLICATION WON'T BUILD

Symptoms: Build errors in Visual Studio

Solutions:

Ensure the .NET Desktop Development workload is installed in Visual Studio.

Check that all required NuGet packages are restored by right-clicking the
solution and selecting "Restore NuGet Packages".

Clean the solution by clicking Build then Clean Solution.

Rebuild the solution by clicking Build then Rebuild Solution.

===============================================================================

ISSUE 4: BOT NOT RESPONDING

Symptoms: No response after typing a message

Solutions:

Ensure you entered your name in the startup dialog box.

Check that the Send button is enabled and not grayed out.

Try clicking the Topics button first to see if the bot responds.

Restart the application.

===============================================================================

ISSUE 5: BOT DOES NOT REMEMBER NAME

Symptoms: Bot asks for name repeatedly or cannot recall name

Solutions:

Type your name exactly as: "my name is YourName"

After storing your name, ask "do you remember my name" to test recall.

Ensure the name recall fix is present in ChatbotEngine.cs. Look for the
section marked "NAME RECALL - FIX ADDED HERE" which contains the code
for handling "remember my name" questions.

===============================================================================

DIAGNOSTIC TOOLS

===============================================================================

The application includes built-in diagnostic tools to help identify issues.

When the application starts, it runs a diagnostic routine that prints to
the Visual Studio Output window. To view this output:

In Visual Studio, click Debug then Windows then Output.

Look for lines starting with "=== DIAGNOSTICS ===".

The diagnostic output shows:

- The executable path where the application is running
- All files found in the executable directory
- The project root path
- Files found in the project root
- Whether greeting.wav and chatbotlogo.jpeg were found

This information helps determine if files are in the correct location.

===============================================================================

SUPPORT

===============================================================================

If you encounter any issues not covered in this documentation:

Check the Output window in Visual Studio by clicking Debug then Windows
then Output.

Look for diagnostic messages starting with "=== DIAGNOSTICS ===".

Verify file paths printed in the Output window against where your files
are actually located.

Ensure all file properties are correctly set as described in the setup
instructions.

===============================================================================

REQUIREMENTS COMPLETED

===============================================================================

PART 1 REQUIREMENTS:

Voice Greeting - Implemented with SoundPlayer and greeting.wav
Image Display - Implemented with chatbotlogo.jpeg in header
Text Greeting with Name - Asks for name and personalizes responses
Response System - Handles cybersecurity questions with appropriate answers
Input Validation - Checks for empty input and provides friendly prompts
Console UI with Colors - Translated to WPF with colored message bubbles
Typing Effect - TypeBotResponse creates simulated typing animation
Code Structure - Separate ChatbotEngine class and MainWindow class

===============================================================================

PART 2 REQUIREMENTS:

GUI Design - Complete WPF application with professional styling
Keyword Recognition - Recognizes 8 cybersecurity keywords
Random Responses - Multiple responses with random selection
Conversation Flow - Handles "more" and "another" for follow-up questions
Memory and Recall - Stores and recalls user name and favorite topics
Sentiment Detection - Detects worried, curious, frustrated, and positive
Error Handling - Graceful handling when files are missing
Generic Collections - Uses Dictionary and List for response storage
Delegates - SentimentDetectedHandler delegate with event subscription

===============================================================================

VERSION HISTORY

===============================================================================

Version 1.0 - Part 1
Console application with voice greeting, ASCII art image, basic responses,
input validation, colored text, and typing effect.

Version 2.0 - Part 2
Windows Presentation Foundation graphical user interface, sentiment
detection, memory and recall system, random responses from lists,
conversation flow with follow-up handling, delegate implementation for
sentiment events, and robust file searching for audio and images.

===============================================================================

END OF README DOCUMENTATION
===============================================================================