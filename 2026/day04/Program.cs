using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        char[] colours = ['r', 'o', 'y', 'g', 'b', 'v'];

        string[] input = File.ReadAllLines("input.txt");

        int totalInstructions = 0;

        foreach (string inputLine in input)
        {
            List<char> instruction = new List<char> { 'r' }; // default
            bool match = false;

            while (!match)
            {
                match = FillOutTheChars(instruction, colours, 0, inputLine);

                if (!match)
                {
                    instruction.Insert(0, 'r');
                }
            }
            totalInstructions += instruction.Count;

        }

        Console.WriteLine("total instructions: " + totalInstructions);
    }

    static bool FillOutTheChars(List<char> instruction, char[] colours, int i, string inputLine)
    {
        if (i >= instruction.Count)
        {
            string testLine = "";

            // fill out the testLine with the instruction
            while (testLine.Length < inputLine.Length)
            {
                testLine += new string(instruction.ToArray());

                if (testLine.Length > inputLine.Length) // trim
                {
                    testLine = testLine.Substring(0, inputLine.Length);
                }
            }

            // check char by char
            for (int x = 0; x < inputLine.Length; x++)
            {
                if (inputLine[x] == '?')
                {
                    continue;
                }

                if (inputLine[x] != testLine[x])
                {
                    return false;
                }
            }

            return true;
        }

        foreach (char colour in colours)
        {
            instruction[i] = colour;
            if (FillOutTheChars(instruction, colours, i + 1, inputLine)) return true;
        }

        return false;
    }
}
