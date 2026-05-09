using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger();

            logger.Subscribe(publisher);

            for (int i = 0; i < 4; i++)
            {
                Console.Write("Enter message: ");
                string? input = Console.ReadLine();

                publisher.Send(input);
            }

            Console.WriteLine("Done!");
        }
    }
}