using System.Collections.Generic;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 게임의 벽처럼 블록마다 밝기가 조금씩 다른 결. 한 번 만들어 모든 판이 함께 쓴다.
    public static class WallGrain
    {
        // X와 Y는 왼쪽 위에서 잰 자리
        public readonly struct Block
        {
            public readonly Rect Area;
            public readonly Color Color; // 알파는 섞는 정도

            public Block(Rect area, Color color)
            {
                Area = area;
                Color = color;
            }

            // 판 위에 옅게 덮을 색. 섞은 색을 진하게 덮으면 판이 흐려질 때 블록만 남는다.
            public Color GetOverlay(Color plate, float strength)
            {
                Color under = plate.linear;
                Color mixed = Color.Lerp(plate, Color, Color.a * strength).linear;
                float alpha = mixed.g < under.g ? 1f - mixed.g / under.g : BrightAlpha;
                Color overlay = (under + (mixed - under) / alpha).gamma;
                overlay.a = plate.a * alpha;
                return overlay;
            }
        }

        public const float Length = Width * Size; // 결이 되풀이되는 너비
        private const float BrightAlpha = 0.1f; // 밝은 블록을 덮는 진하기
        private const int Width = 80;
        private const int Height = 45;
        private const float Size = 24f;
        private static readonly Color Bone = new Color32(236, 230, 218, 255);

        private static List<Block> _blocks;
        private static int _seed;

        public static List<Block> Blocks => _blocks ??= Build();

        private static List<Block> Build()
        {
            var blocks = new List<Block>();
            var used = new bool[Width, Height];
            _seed = 5;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (used[x, y]) continue;
                    int width = Next() < 0.42f ? 2 : 1;
                    int height = Mathf.Min(1 + Mathf.FloorToInt(Next() * 2.6f), Height - y);
                    if (width == 2 && (x + 1 >= Width || used[x + 1, y])) width = 1;
                    for (int i = 0; i < width; i++)
                        for (int j = 0; j < height; j++) used[x + i, y + j] = true;

                    var area = new Rect(x * Size, y * Size, width * Size, height * Size);
                    float value = Next();
                    if (value < 0.3f) blocks.Add(new Block(area, new Color(0f, 0f, 0f, 0.12f + value * 0.3f)));
                    else if (value > 0.62f) blocks.Add(new Block(area, WithAlpha(Bone, (value - 0.62f) * 0.085f + 0.006f)));
                }
            }
            return blocks;
        }

        // 켤 때마다 결이 달라지지 않게 정해진 순서로 뽑는다.
        private static float Next()
        {
            unchecked
            {
                uint n = (uint)(_seed += 97);
                n = (n ^ (n >> 15)) * (n | 1);
                n ^= n + (n ^ (n >> 7)) * (n | 61);
                return (n ^ (n >> 14)) / 4294967296f;
            }
        }

        private static Color WithAlpha(Color color, float alpha) => new(color.r, color.g, color.b, alpha);
    }
}
