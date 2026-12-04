using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    private static void Main(string[] args)
    {
        int[] inputArray = ReadInput("input.txt");
        Dictionary<int, int> counts = CountInput(inputArray);

        int[] topThreeKeys = GetTopThree(counts);
        int[] bottomThreeKeys = GetBottomThree(counts);

        int topThreeKeyProduct = GetProductOfKeys(topThreeKeys);
        int bottomThreeKeyProduct = GetProductOfKeys(bottomThreeKeys);

        Console.WriteLine($"Top Three: {topThreeKeyProduct}");
        Console.WriteLine($"Bottom Three: {bottomThreeKeyProduct}");

    }


    private static int[] ReadInput(String input)
    {
        string[] stringInput = System.IO.File.ReadAllLines(input);

        return Array.ConvertAll(stringInput, int.Parse);
    }

    private static Dictionary<int, int> CountInput(int[] inputArray)
    {
        Dictionary<int, int> counts = new Dictionary<int, int>();

        foreach (int number in inputArray)
        {
            if (counts.ContainsKey(number))
            {
                counts[number]++;
            }
            else
            {
                counts.Add(number, 1);
            }
        }

        return counts;
    }

    private static int[] GetTopThree(Dictionary<int, int> counts)
    {
        return counts.OrderByDescending(pair => pair.Value).Take(3).Select(pair => pair.Key).ToArray();
    }

    private static int[] GetBottomThree(Dictionary<int, int> counts)
    {
        return counts.OrderBy(pair => pair.Value).Take(3).Select(pair => pair.Key).ToArray();
    }

    private static int GetProductOfKeys(int[] keys)
    {
        int product = 1;

        foreach (int key in keys)
        {
            product *= key;
        }

        return product;
    }
}