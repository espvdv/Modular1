using System;
using System.IO;

namespace Task1
{
    delegate string TextOperation(string text);

    internal class Program
    {
        static void Main(string[] args)
        {
            const string INPUT_FILE = "textPD25.txt";
            const string OUTPUT_FILE = "resultPD25.txt";

            if (!File.Exists(INPUT_FILE))
            {
                File.WriteAllText(INPUT_FILE,
                    "First Modular\n" +
                    "CSharp delegates\n" +
                    "Completed task");
            }

            File.WriteAllText(OUTPUT_FILE, "");

            ProcessFile(INPUT_FILE, OUTPUT_FILE, ConvertToUpper);
            ProcessFile(INPUT_FILE, OUTPUT_FILE, GetCharCount);
            ProcessFile(INPUT_FILE, OUTPUT_FILE, GetWordCount);

            Console.WriteLine("Готово!");
        }

        static void ProcessFile(string inputFile, string outputFile, TextOperation action)
        {
            string[] lines = File.ReadAllLines(inputFile);

            using (StreamWriter sw = new StreamWriter(outputFile, true))
            {
                foreach (string line in lines)
                {
                    string result = action(line);
                    sw.WriteLine(result);
                }

                sw.WriteLine("------------------");
            }
        }

        static string ConvertToUpper(string text)
        {
            return text.ToUpper();
        }

        static string GetCharCount(string text)
        {
            return "Кількість символів: " + text.Length;
        }

        static string GetWordCount(string text)
        {
            string[] words = text.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            return "Кількість слів: " + words.Length;
        }
    }
}