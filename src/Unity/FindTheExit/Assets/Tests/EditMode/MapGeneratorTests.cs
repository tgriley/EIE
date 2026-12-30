using FindTheExit.Core.World;
using NUnit.Framework;

namespace FindTheExit.Tests
{
    public class MapGeneratorTests
    {
        // Fingerprints taken from the MonoGame version, so a seed keeps giving
        // the same map in both.
        [TestCase(0, 1, 275537419u)]
        [TestCase(0, 12345, 2310601675u)]
        [TestCase(1, 99, 795931759u)]
        [TestCase(3, 2024, 686979218u)]
        [TestCase(5, 7, 2234104813u)]
        [TestCase(8, 31337, 3674663063u)]
        [TestCase(12, 424242, 1884423189u)]
        [TestCase(20, 5, 3368785485u)]
        public void SeedGivesSameMapAsOriginalGame(int stage, int seed, uint expected)
        {
            Assert.AreEqual(expected, Fingerprint(MapGenerator.Generate(stage, seed)));
        }

        private static uint Fingerprint(Map map)
        {
            var hash = 2166136261u;
            Add(map.Width);
            Add(map.Height);
            for (var y = 0; y < map.Height; y++)
            for (var x = 0; x < map.Width; x++)
                Add(map.GetTile(x, y));
            Add((int)map.StartX);
            Add((int)map.StartY);
            Add(map.TextureVariant);
            Add(map.PickupSpawn.x);
            Add(map.PickupSpawn.y);
            foreach (var (x, y, type) in map.EnemySpawns)
            {
                Add(x);
                Add(y);
                Add(type);
            }
            return hash;

            void Add(int value) => hash = unchecked((hash ^ (uint)value) * 16777619u);
        }
    }
}
