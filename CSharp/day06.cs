namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;

using matthiasffm.Common.Math;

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

    // Because no planes are flying, the airfield staff are taking this opportunity to install a completely new airfield lighting system. The lighting system is a
    // large, square grid of lights; each light is connected to the orthogonally (not diagonally) adjacent lights by wires. There's just one problem: the lighting
    // system is currently all tangled up, and the Elves are having trouble untangling it. Fortunately, it comes with an instruction manual which describes which
    // lights are connected to which other lights. Each line of text contains the ID of a light, a dash, and then a comma-separated list of other light IDs that
    // the first light is connected to. To begin the untangling, the Elves would like to know the ID of the light which is exactly in the middle of the grid.
    //
    // Puzzle == Analyze the wire connections described in the instruction manual. What is the ID of the light which is exactly in the middle of the grid?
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

            borderLights = [.. lightGraph.Where(l => l.Value.Any(ll => !lightGraph.ContainsKey(ll))).Select(l => l.Key)];
        }

        return lightGraph.First().Key;
    }

    // Based on your analysis, the Elves start to untangle the giant grid of lights and wires. Directly connected lights are all the same distance apart, and
    // the wires neatly form squares with lights at the corners. However, they quickly realize a new problem: they don't know the correct orientation for the
    // grid! Fortunately, the lighting system also comes with a method that can be used to set up the grid in exactly the correct orientation by putting the
    // lights with IDs 1, 2, and 3 at specific coordinates. After flipping and rotating the grid appropriately to line up those lights at the necessary
    // positions, the lighting system is correctly oriented.
    //
    // Puzzle == Once the lighting system is correctly positioned, what are the coordinates of the light with ID 2026?
    private static (int row, int col) Puzzle2(IEnumerable<(int from, int[] to)> lightDefs,
                                              (int id, int row, int col) light1,
                                              (int id, int row, int col) light2,
                                              (int id, int row, int col) light3,
                                              int lightIdToSearch)
    {
        var lightGraph = BuildLightGraph(lightDefs);
        var grid       = BuildGrid(lightGraph);

        var myLight1 = FindNode(grid, light1.id);
        var myLight2 = FindNode(grid, light2.id);
        var myLight3 = FindNode(grid, light3.id);

        // to transform from my coordinates to grid coordinates one has to compute T * X = Y with T being the transformation matrix
        // with that T = YX^(-1)
        // to combine all possible 2D transformations (flip, rotation, translation) in a single transformation a 3x3 matrix is needed
        // so inputs have to expand simply by adding a third 1.0 component

        double[,] mtxX = { { myLight1.row, myLight1.col, 1 },
                           { myLight2.row, myLight2.col, 1 },
                           { myLight3.row, myLight3.col, 1 } };
        double[,] mtxY = { { light1.row, light1.col, 1 },
                           { light2.row, light2.col, 1 },
                           { light3.row, light3.col, 1 } };

        var mtxT = mtxY * mtxX.Inverse();

        // with T reproject the light position of lightIdToSearch and make a 2D coord out of it

        var lightPosToSearch = FindNode(grid, lightIdToSearch);
        var reprojectedSearchPos = mtxT * (new[,] { { lightPosToSearch.row, lightPosToSearch.col, 1.0 } });

        return ((int)reprojectedSearchPos[0, 0] / (int)reprojectedSearchPos[0, 2],
                (int)reprojectedSearchPos[0, 1] / (int)reprojectedSearchPos[0, 2]);
    }

    // map all lights to grid locations starting at (assigned) the top left edge 
    private static int[,] BuildGrid(Dictionary<int, HashSet<int>> lightGraph)
    {
        var gridSize = (long)Math.Sqrt(lightGraph.Count);
        var gridPos  = new int[gridSize, gridSize];

        // pick top left edge and build the 2 adjacent borders

        gridPos[0, 0] = lightGraph.First(l => l.Value.Count == 2).Key;
        var nextRight = lightGraph[gridPos[0, 0]].ElementAt(0);
        var nextDown = lightGraph[gridPos[0, 0]].ElementAt(1);
        for(int i = 1; i < gridSize - 1; i++)
        {
            gridPos[0, i] = nextRight;
            nextRight = lightGraph[nextRight].Single(l => l != gridPos[0, i - 1] && lightGraph[l].Count != 4);
            gridPos[i, 0] = nextDown;
            nextDown = lightGraph[nextDown].Single(l => l != gridPos[i - 1, 0] && lightGraph[l].Count != 4);
        }
        gridPos[0, gridSize - 1] = nextRight;
        gridPos[gridSize - 1, 0] = nextDown;

        // fill grid

        for(int row = 1; row < gridSize - 1; row++)
        {
            nextRight = lightGraph[gridPos[row, 0]].Single(l => lightGraph[l].Count == 4);
            for(int col = 1; col < gridSize - 1; col++)
            {
                gridPos[row, col] = nextRight;
                nextRight = lightGraph[nextRight].Single(l => l != gridPos[row - 1, col] && lightGraph[gridPos[row - 1, col + 1]].Contains(l));
            }
            gridPos[row, gridSize - 1] = nextRight;
        }

        // last line

        for(int col = 1; col < gridSize; col++)
        {
            gridPos[gridSize - 1, col] = lightGraph[gridPos[gridSize - 1, col - 1]].Single(l => lightGraph[gridPos[gridSize - 1, col - 1]].Contains(l) &&
                                                                                                lightGraph[gridPos[gridSize - 2, col]].Contains(l) &&
                                                                                                l != gridPos[gridSize - 2, col - 1]);
        }

        return gridPos;
    }

    // build graph as a dictionary from the input id lists
    // as a result every node in the dictionary lists every direct neighbor
    private static Dictionary<int, HashSet<int>> BuildLightGraph(IEnumerable<(int from, int[] to)> lightDefs)
    {
        var lights = new Dictionary<int, HashSet<int>>();

        foreach(var (fromLight, toLights) in lightDefs)
        {
            foreach(var toLight in toLights)
            {
                if(!lights.TryGetValue(fromLight, out HashSet<int>? fromLightConnections))
                {
                    lights.Add(fromLight, [toLight]);
                }
                else
                {
                    fromLightConnections.Add(toLight);
                }

                if(!lights.TryGetValue(toLight, out HashSet<int>? toLightConnections))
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

    // search a node in the grid by its id
    private static (int row, int col) FindNode(int[,] grid, int id)
    {
        var gridLength = (int)Math.Sqrt(grid.Length);

        for(int row = 0; row < gridLength; row++)
        {
            for(int col = 0; col < gridLength; col++)
            {
                if(grid[row, col] == id)
                {
                    return (row, col);
                }
            }
        }

        return (-1, -1);
    }
}
