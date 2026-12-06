using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("input.txt");
        char[][] map = new char[input.Length][];

        for (int row = 0; row < input.Length; row++)
        {
            map[row] = input[row].ToCharArray();
        }

        int numberOfSquares = 0;

        for (int row = 0; row < map.Length; row++)
        {

            for (int column = 0; column < map[0].Length; column++)
            {
                if (map[row][column] == '#')
                {
                    // if tree search potential square
                    int innerColumn = column;

                    for (int innerRow = row; innerRow < map.Length; innerRow++)
                    {
                        // check opposite corner
                        if (map[innerRow][innerColumn] == '#')
                        {
                            // check not starting
                            if (innerRow != row && innerColumn != column)
                            {
                                // check tree square
                                if (map[row][innerColumn] == '#' && map[innerRow][column] == '#')
                                {
                                    numberOfSquares++;
                                }
                            }
                        }

                        innerColumn++;

                        if (innerColumn >= map[0].Length)
                        {
                            break;
                        }
                    }
                }
            }
        }

        Console.WriteLine("part 1: " + numberOfSquares);

        // part two

    }
}
