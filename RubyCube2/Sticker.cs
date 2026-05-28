namespace RubyCube2
    {
        public class Sticker
        {
            public CubeColor Color { get; private set; }
            public Vector3Int Position { get; set; }
            public Vector3Int Normal { get; set; }

            public Sticker(CubeColor color, Vector3Int position, Vector3Int normal)
            {
                Color = color;
                Position = position;
                Normal = normal;
            }
        }
    }