using System;

using System.Windows.Controls;

namespace CyberSecurityBot
{
    public static class UIHelper
    {
        //ASCII Logo
        public static void showLogo(TextBox chatDisplay)
        {
            chatDisplay.Text += @"
    =============================================================
                CYBERSECURITY AWARENESS CHATBOT
    =============================================================
_________ .__            __ __________        __   
\_   ___ \|  |__ _____ _/  |\______   \ _____/  |_ 
/    \  \/|  |  \\__  \\   __\    |  _//  _ \   __\
\     \___|   Y  \/ __ \|  | |    |   (  <_> )  |  
 \______  /___|  (____  /__| |______  /\____/|__|  
        \/     \/     \/            \/             
    =============================================================
";

        }
        //Welcome message
        public static void showWelcomeMessage(TextBox chatDisplay, string userName)
        {
            chatDisplay.Text += $"Chatbot: Welcome {userName} to the CyberSecurity Awareness Chatbot!\n\n";
            chatDisplay.Text += "Chatbot: Ask me anything about cybersecurity, and I'll do my best to help you! \n\n";
        }

        //Bot Message
        public static void DisplayBotMessage(TextBox chatDisplay, string message)
        {
            chatDisplay.Text += $"Chatbot: {message} \n\n";
            chatDisplay.ScrollToEnd();
        }
        //User Message
        public static void DisplayUserMessage(TextBox chatDisplay, string message)
        {
            chatDisplay.Text += $"You: {message} \n\n";
            chatDisplay.ScrollToEnd();
        }
    }
}
