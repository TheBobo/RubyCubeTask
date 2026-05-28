    using System.Collections.Generic;

    namespace RubyCube2
    {
    public class Cube
    {
        private readonly List<Sticker> _stickers;

        public IReadOnlyList<Sticker> Stickers
        {
            get { return _stickers; }
        }

        private Cube()
        {
            _stickers = new List<Sticker>();
        }

        public static Cube CreateSolved()
        {
            Cube cube = new Cube();

            cube.AddFace(CubeColor.White, new Vector3Int(0, 1, 0));     // Up
            cube.AddFace(CubeColor.Yellow, new Vector3Int(0, -1, 0));   // Down
            cube.AddFace(CubeColor.Green, new Vector3Int(0, 0, 1));     // Front
            cube.AddFace(CubeColor.Blue, new Vector3Int(0, 0, -1));     // Back
            cube.AddFace(CubeColor.Red, new Vector3Int(1, 0, 0));       // Right
            cube.AddFace(CubeColor.Orange, new Vector3Int(-1, 0, 0));   // Left

            return cube;
        }

        private void AddFace(CubeColor color, Vector3Int normal)
        {
            for (int a = -1; a <= 1; a++)
            {
                for (int b = -1; b <= 1; b++)
                {
                    Vector3Int position;

                    if (normal.X != 0)
                    {
                        position = new Vector3Int(normal.X, a, b);
                    }
                    else if (normal.Y != 0)
                    {
                        position = new Vector3Int(a, normal.Y, b);
                    }
                    else
                    {
                        position = new Vector3Int(a, b, normal.Z);
                    }

                    _stickers.Add(new Sticker(color, position, normal));
                }
            }
        }

        public void ApplyMove(Move move)
        {
            switch (move)
            {
                case Move.F:
                    RotateLayer(Axis.Z, 1, -1);
                    break;

                case Move.FPrime:
                    RotateLayer(Axis.Z, 1, 1);
                    break;

                case Move.B:
                    RotateLayer(Axis.Z, -1, 1);
                    break;

                case Move.BPrime:
                    RotateLayer(Axis.Z, -1, -1);
                    break;

                case Move.R:
                    RotateLayer(Axis.X, 1, -1);
                    break;

                case Move.RPrime:
                    RotateLayer(Axis.X, 1, 1);
                    break;

                case Move.L:
                    RotateLayer(Axis.X, -1, 1);
                    break;

                case Move.LPrime:
                    RotateLayer(Axis.X, -1, -1);
                    break;

                case Move.U:
                    RotateLayer(Axis.Y, 1, -1);
                    break;

                case Move.UPrime:
                    RotateLayer(Axis.Y, 1, 1);
                    break;

                case Move.D:
                    RotateLayer(Axis.Y, -1, 1);
                    break;

                case Move.DPrime:
                    RotateLayer(Axis.Y, -1, -1);
                    break;
            }
        }

        private void RotateLayer(Axis axis, int layerValue, int direction)
        {
            foreach (Sticker sticker in _stickers)
            {
                if (IsInLayer(sticker.Position, axis, layerValue))
                {
                    sticker.Position = RotateVector(sticker.Position, axis, direction);
                    sticker.Normal = RotateVector(sticker.Normal, axis, direction);
                }
            }
        }

        private bool IsInLayer(Vector3Int position, Axis axis, int layerValue)
        {
            switch (axis)
            {
                case Axis.X:
                    return position.X == layerValue;

                case Axis.Y:
                    return position.Y == layerValue;

                case Axis.Z:
                    return position.Z == layerValue;

                default:
                    return false;
            }
        }

        private Vector3Int RotateVector(Vector3Int vector, Axis axis, int direction)
        {
            int x = vector.X;
            int y = vector.Y;
            int z = vector.Z;

            switch (axis)
            {
                case Axis.X:
                    if (direction == 1)
                        return new Vector3Int(x, -z, y);

                    return new Vector3Int(x, z, -y);

                case Axis.Y:
                    if (direction == 1)
                        return new Vector3Int(z, y, -x);

                    return new Vector3Int(-z, y, x);

                case Axis.Z:
                    if (direction == 1)
                        return new Vector3Int(-y, x, z);

                    return new Vector3Int(y, -x, z);

                default:
                    return vector;
            }
        }
    }
}