using System;

namespace RubyCube2
{
    public static class CubePrinter
    {
        public static void Print(Cube cube)
        {
            char[,] up = GetFace(cube, new Vector3Int(0, 1, 0));
            char[,] left = GetFace(cube, new Vector3Int(-1, 0, 0));
            char[,] front = GetFace(cube, new Vector3Int(0, 0, 1));
            char[,] right = GetFace(cube, new Vector3Int(1, 0, 0));
            char[,] back = GetFace(cube, new Vector3Int(0, 0, -1));
            char[,] down = GetFace(cube, new Vector3Int(0, -1, 0));

            PrintSingleFaceCentered(up);

            for (int row = 0; row < 3; row++)
            {
                PrintFaceRow(left, row);
                Console.Write("  ");
                PrintFaceRow(front, row);
                Console.Write("  ");
                PrintFaceRow(right, row);
                Console.Write("  ");
                PrintFaceRow(back, row);
                Console.WriteLine();
            }

            Console.WriteLine();

            PrintSingleFaceCentered(down);
        }

        private static void PrintSingleFaceCentered(char[,] face)
        {
            for (int row = 0; row < 3; row++)
            {
                Console.Write("        ");
                PrintFaceRow(face, row);
                Console.WriteLine();
            }

            Console.WriteLine();
        }

        private static void PrintFaceRow(char[,] face, int row)
        {
            for (int col = 0; col < 3; col++)
            {
                Console.Write(face[row, col]);
                Console.Write(' ');
            }
        }

        private static char[,] GetFace(Cube cube, Vector3Int normal)
        {
            char[,] result = new char[3, 3];

            foreach (Sticker sticker in cube.Stickers)
            {
                if (!sticker.Normal.Equals(normal))
                {
                    continue;
                }

                int row;
                int col;

                GetFaceCoordinates(normal, sticker.Position, out row, out col);

                result[row, col] = ToChar(sticker.Color);
            }

            return result;
        }

        private static void GetFaceCoordinates(
            Vector3Int normal,
            Vector3Int position,
            out int row,
            out int col)
        {
            if (normal.Z == 1) // Front
            {
                row = 1 - position.Y;
                col = position.X + 1;
                return;
            }

            if (normal.Z == -1) // Back
            {
                row = 1 - position.Y;
                col = 1 - position.X;
                return;
            }

            if (normal.X == 1) // Right
            {
                row = 1 - position.Y;
                col = 1 - position.Z;
                return;
            }

            if (normal.X == -1) // Left
            {
                row = 1 - position.Y;
                col = position.Z + 1;
                return;
            }

            if (normal.Y == 1) // Up
            {
                row = position.Z + 1;
                col = position.X + 1;
                return;
            }

            // Down
            row = 1 - position.Z;
            col = position.X + 1;
        }

        private static char ToChar(CubeColor color)
        {
            switch (color)
            {
                case CubeColor.White:
                    return 'W';

                case CubeColor.Yellow:
                    return 'Y';

                case CubeColor.Green:
                    return 'G';

                case CubeColor.Blue:
                    return 'B';

                case CubeColor.Red:
                    return 'R';

                case CubeColor.Orange:
                    return 'O';

                default:
                    return '?';
            }
        }
    }
}