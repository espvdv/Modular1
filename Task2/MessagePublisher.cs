using System;

namespace Task2
{
    public delegate void MessageHandler(string message);

    class MessagePublisher
    {
        public event MessageHandler OnMessageSent;

        public void Send(string message)
        {
            if (OnMessageSent != null)
            {
                OnMessageSent(message);
            }
        }
    }
}