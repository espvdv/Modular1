using System;

namespace Task2
{
    public class MessageEventArgs : EventArgs
    {
        public string? Message { get; }

        public MessageEventArgs(string? message)
        {
            Message = message;
        }
    }
}