using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        string pattern = "roygbv";
        string input = File.ReadAllText("input.txt");

        string waypoints = pattern;

        for (int i = 0; i < input.Length; i++)
        {
            waypoints += (pattern);
        }

        int totalCount = 0;
        int y = 0; // input index

        // iterate through the waypoints
        for (int x = 0; x < waypoints.Length; x++)
        {
            if (waypoints[x] != input[y])
            {
                Console.WriteLine(waypoints[x]);
            }
            else // we reach destination 
            {
                if (x != 0) // cannot be starting point
                {
                    Console.WriteLine("match " + input[y]);
                    y += 1;
                }
            }

            if (y >= input.Length)
            {
                break;
            }

            totalCount++;
        }

        Console.WriteLine("part 1 total count: " + totalCount);

        // part 2
        // string input = "rybryb";
        totalCount = 0;
        y = 0;
        waypoints = "";

        for (int i = 0; i < input.Length; i++)
        {
            waypoints += (pattern);
        }

        string sortedInput = "";
        int sortedIndex = 0; // start with r
        List<int> ignoreList = []; // list of indexes of characters from original input already added to sortedInput

        while (sortedInput.Length < input.Length)
        {
            // iterate through the input
            for (int character = 0; character < input.Length; character++)
            {
                if (ignoreList.Contains(character) == false)
                {
                    if (input[character] == pattern[sortedIndex]) // add that character to the sorted list
                    {
                        sortedInput += input[character];
                        ignoreList.Add(character);
                    }
                }
            }

            sortedIndex -= 1; // go backwards in the pattern (r -> v -> b -> g -> y -> o)
            if (sortedIndex < 0) sortedIndex = pattern.Length - 1; // rollover
        }

        Console.WriteLine(sortedInput);


        for (int x = 0; x < waypoints.Length; x++)
        {
            if (waypoints[x] != sortedInput[y])
            {
                Console.WriteLine(waypoints[x]);
            }
            else
            {
                if (x != 0)
                {
                    Console.WriteLine("match " + sortedInput[y]);
                    y += 1;
                }
            }

            if (y >= sortedInput.Length)
            {
                break;
            }

            totalCount++;
        }

        Console.WriteLine("part 2 total count: " + totalCount);

    }
}