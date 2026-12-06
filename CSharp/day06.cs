namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;

using matthiasffm.Common.Algorithms;

/// <summary>
/// Theme: connecting airport lights
/// </summary>
[TestFixture]
public class Day06
{
    private static (int from, int[] to)[] ParseData(string[] data)
    {
        return data.Select(d => d.Split('-'))
                   .Select(d => (int.Parse(d[0]), d[1].Split(',').Select(n => int.Parse(n)).ToArray()))
                   .ToArray();
    }

    [Test]
    public void TestSamples()
    {
        var lights = ParseData(["7-8",
                                "6-9,8",
                                "1-4,6",
                                "5-7,6,2",
                                "9-2,4",
                                "3-1",
                                "8-3"]);

        Puzzle1(lights).Should().Be(6);
        Puzzle2(lights, (1, 11, 20), (2, 10, 22), (3, 12, 20), 7).Should().Be((12, 22));
    }

    [Test]
    public void TestAocInput()
    {
        var data   = FileUtils.ReadAllLines(this);
        var lights = ParseData(data);

        Puzzle1(lights).Should().Be(538);
        Puzzle2(lights, (1, 47, 30), (2, 29, 59), (3, 56, 35), 2026).Should().Be((41,52));
    }

    // 
    //
    // Puzzle == 
    private static long Puzzle1(IEnumerable<(int from, int[] to)> lightDefs)
    {
        var lightGraph = BuildLightGraph(lightDefs);

        // remove all lights on the border (border == less than 4 neighbors in light graph) until only 1 light is left => thats the center

        var borderLights = lightGraph.Where(v => v.Value.Count < 4).Select(l => l.Key).ToArray();
        while(lightGraph.Count > 1)
        {
            foreach(var borderLight in borderLights)
            {
                lightGraph.Remove(borderLight);
            }

            borderLights = lightGraph.Where(l => l.Value.Any(ll => !lightGraph.ContainsKey(ll))).Select(l => l.Key).ToArray();
        }

        return lightGraph.First().Key;
    }

    private static (int row, int col) Puzzle2(IEnumerable<(int from, int[] to)> lightDefs,
                                              (int id, int row, int col) light1,
                                              (int id, int row, int col) light2,
                                              (int id, int row, int col) light3,
                                              int lightIdToSearch)
    {
        var lightGraph = BuildLightGraph(lightDefs);

        // compute distance from every of the 3 known input light positions to lightIdToSearch by A*

        var d1 = Search.AStar(light1.id, lightIdToSearch, id => lightGraph[id], (_, _) => 1, id => id == lightIdToSearch ? 0 : 1, int.MaxValue).Count() - 1;
        var d2 = Search.AStar(light2.id, lightIdToSearch, id => lightGraph[id], (_, _) => 1, id => id == lightIdToSearch ? 0 : 1, int.MaxValue).Count() - 1;
        var d3 = Search.AStar(light3.id, lightIdToSearch, id => lightGraph[id], (_, _) => 1, id => id == lightIdToSearch ? 0 : 1, int.MaxValue).Count() - 1;

        // find/triangulate the requested node

        var minCol = Math.Min(light1.col,  Math.Min(light2.col, light3.col));
        var maxCol = Math.Max(light1.col,  Math.Max(light2.col, light3.col));

        for(int col = minCol - d1; col < maxCol + d1; col++)
        {
            var testPt = (row:light1.row + (d1 - Math.Abs(light1.col - col)), col);
            var testDist = Manhattan(testPt.row, testPt.col, light1.row, light1.col);

            if(Manhattan(testPt.row, testPt.col, light1.row, light1.col) == d1 &&
               Manhattan(testPt.row, testPt.col, light2.row, light2.col) == d2 &&
               Manhattan(testPt.row, testPt.col, light3.row, light3.col) == d3)
            {
                return testPt;
            }
        }

        return (0, 0);
    }

    private static long Manhattan(int row1, int col1, int row2, int col2)
        => Math.Abs(row2 - row1) + Math.Abs(col2 - col1);

    private static Dictionary<int, HashSet<int>> BuildLightGraph(IEnumerable<(int from, int[] to)> lightDefs)
    {
        var lights = new Dictionary<int, HashSet<int>>();

        foreach(var (fromLight, toLights) in lightDefs)
        {
            foreach(var toLight in toLights)
            {
                if (!lights.TryGetValue(fromLight, out HashSet<int>? fromLightConnections))
                {
                    lights.Add(fromLight, [toLight]);
                }
                else
                {
                    fromLightConnections.Add(toLight);
                }

                if (!lights.TryGetValue(toLight, out HashSet<int>? toLightConnections))
                {
                    lights.Add(toLight, [fromLight]);
                }
                else
                {
                    toLightConnections.Add(fromLight);
                }
            }
        }

        return lights;
    }
}
