using System;
using System.IO;

namespace Task2
{
    class FileLogger
    {
        private string fileName = "logPD25.txt";

        public void Subscribe(MessagePublisher publisher)
        {
            publisher.OnMessageSent += WriteToFile;
        }

        private void WriteToFile(string message)
        {
            if (message == null) return;

            string time = DateTime.Now.ToString("HH:mm");
            string line = "[" + time + "] " + message;

            File.AppendAllText(fileName, line + Environment.NewLine);
        }
    }
}