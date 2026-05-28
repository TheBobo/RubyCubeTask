using System;

namespace RubyCube2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cube cube = Cube.CreateSolved();

            Console.WriteLine("INITIAL CUBE:");
            CubePrinter.Print(cube);

            cube.ApplyMove(Move.F);
            cube.ApplyMove(Move.RPrime);
            cube.ApplyMove(Move.U);
            cube.ApplyMove(Move.BPrime);
            cube.ApplyMove(Move.L);
            cube.ApplyMove(Move.DPrime);



            Console.WriteLine();
            Console.WriteLine("AFTER MOVES: F R' U B' L D'");
            CubePrinter.Print(cube);

            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}