
using RubyCube2;

namespace RubyCube2Tests
{
    public static class CubeTestHelper
    {
        public static string GetState(Cube cube)
        {
            return string.Join("|",
                cube.Stickers
                    .OrderBy(s => s.Position.X)
                    .ThenBy(s => s.Position.Y)
                    .ThenBy(s => s.Position.Z)
                    .ThenBy(s => s.Normal.X)
                    .ThenBy(s => s.Normal.Y)
                    .ThenBy(s => s.Normal.Z)
                    .Select(s =>
                        $"{s.Color}:{s.Position.X},{s.Position.Y},{s.Position.Z}:{s.Normal.X},{s.Normal.Y},{s.Normal.Z}")
            );
        }

        public static void ApplyMoves(Cube cube, params Move[] moves)
        {
            foreach (Move move in moves)
            {
                cube.ApplyMove(move);
            }
        }
    }
}
