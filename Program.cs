using System;
using System.Collections;

class Program
{
    static void Main()
    {
        BitArray lights = new BitArray(8, false);
        lights[0] = true;
        lights[1] = true;

        Console.WriteLine($"Light 1: {lights[0]}");

        lights.SetAll(false);
        Console.WriteLine($"Light 1 after reset: {lights[0]}");

        Console.ReadKey();
    }
}