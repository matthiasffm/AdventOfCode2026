namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;

/// <summary>
/// Theme: finding squares
/// </summary>
[TestFixture]
public class Day03
{
    private static int[][] ParseData(IEnumerable<string> lines) =>
        [.. lines.Select(l => l.Select((c, idx) => (c, idx)).Where(a => a.c == '#').Select(a => a.idx).ToArray())];

    [Test]
    public void TestSamples()
    {
        Puzzle1(ParseData(["#...#", ".....", ".....", ".....", "#...#"])).Should().Be(1);
        Puzzle1(ParseData([".#..#", ".....", ".....", ".#..#", "....."])).Should().Be(1);
        Puzzle1(ParseData([".....", ".....", ".##..", ".##..", "....."])).Should().Be(1);
        Puzzle1(ParseData(["#.###", ".##.#", "##.##", ".#.#.", ".##.#"])).Should().Be(1);
        Puzzle1(ParseData(["#..#", ".##.", ".##.", "#..#"])).Should().Be(2);
        Puzzle1(ParseData(["#...#", ".....", "..#.#", ".....", "#.#.#"])).Should().Be(2);
        Puzzle1(ParseData(["#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#"])).Should().Be(2);
        Puzzle1(ParseData([".##..", ".##.#", ".....", "#.##.", "..##."])).Should().Be(2);
        Puzzle1(ParseData(["#.#.#", ".....", "#.#.#", ".....", "#.#.#"])).Should().Be(5);
        Puzzle1(ParseData(["#####", "#####", "#####", "#####", "#####"])).Should().Be(30);

        Puzzle2(ParseData(["#...#", ".....", ".....", ".....", "#...#"])).Should().Be(1);
        Puzzle2(ParseData([".#...", "....#", ".....", "#....", "...#."])).Should().Be(1);
        Puzzle2(ParseData(["..#..", ".....", "#...#", ".....", "..#.."])).Should().Be(1);
        Puzzle2(ParseData(["....#..", ".......", "#......", ".......", "......#", ".......", "..#...."])).Should().Be(1);
        Puzzle2(ParseData(["#..#..#", ".......", ".......", "#..#..#", ".......", ".......", "#..#..#"])).Should().Be(6);
        Puzzle2(ParseData(["..#....", "....#..", ".#....#", "...#...", "#....#.", "..#....", "....#.."])).Should().Be(6);
        Puzzle2(ParseData(["#.###", ".##.#", "##.##", ".#.#.", ".##.#"])).Should().Be(5);
        Puzzle2(ParseData(["#######", "#######", "#######", "#######", "#######", "#######", "#######"])).Should().Be(196);
    }

    [Test]
    public void TestAocInput()
    {
        var lines  = FileUtils.ReadAllLines(this);
        var forest = ParseData(lines);

        Puzzle1(forest, false).Should().Be(377);
        Puzzle2(forest, false).Should().Be(1773);
    }

    // The local afforestation protocols call for trees in artificial forests to be somewhat evenly spaced, causing them to sometimes appear in predictable arrangements. Even
    // if the forest has been left unattended for a while, these predictable arrangements can sometimes still be detected. The Elves hand you a map of all of the trees in the
    // area. Your job is to count the number of times that four trees occur exactly at the four corners of a grid-aligned square.
    //
    // Puzzle == Analyze your map of all the trees in the area. How many squares does the map contain?
    private static int Puzzle1(int[][] forest, bool drawPng = false)
    {
        var treePos = forest.SelectMany((l, row) => l.Select(col => (col, row))).ToHashSet();

        // test for each tree if any of the trees to its right form a square with 2 other trees in the forest
        // O(trees²) if all trees are in a line, here more like O(trees*logtrees)

        var squares = forest.Select((treesInRow, row) => (treesInRow, row))
                            .Where(r => r.treesInRow.Length > 1)
                            .SelectMany(r => TreePairs(forest[r.row]).Select(s => (colStart: s.t1, colEnd: s.t2, top: r.row, bottomRow: r.row + s.t2 - s.t1)))
                            .Where(s => treePos.Contains((s.colStart, s.bottomRow)) && treePos.Contains((s.colEnd, s.bottomRow)))
                            .ToArray();

        if(drawPng)
        {
            (byte Red, byte Green, byte Blue)[,] png = CreateMapWithTrees(forest, treePos);
            foreach(var (colStart, colEnd, row, bottomRow) in squares)
            {
                VisualizationUtils.DrawLine(png, (60, 250, 40), (colStart * 10 + 5, row * 10 + 5),       (colEnd * 10 + 5,   row * 10 + 5));
                VisualizationUtils.DrawLine(png, (60, 250, 40), (colStart * 10 + 5, bottomRow * 10 + 5), (colEnd * 10 + 5,   bottomRow * 10 + 5));
                VisualizationUtils.DrawLine(png, (60, 250, 40), (colStart * 10 + 5, row * 10 + 5),       (colStart * 10 + 5, bottomRow * 10 + 5));
                VisualizationUtils.DrawLine(png, (60, 250, 40), (colEnd * 10 + 5,   row * 10 + 5),       (colEnd * 10 + 5,   bottomRow * 10 + 5));
            }
            VisualizationUtils.WriteMulticolorMapToPngImage(png, @"day03-squares.png");
        }

        return squares.Count();
    }

    // One of the Elves points out that the local afforestation protocols don't actually require that the trees be planted in a grid-aligned way. The resulting squares might
    // be rotated! 
    //
    // Puzzle == Analyze your map again. Allowing for rotated squares, how many squares does the map contain?
    private static int Puzzle2(int[][] forest, bool drawPng = false)
    {
        var treePos = forest.SelectMany((l, row) => l.Select(col => (col, row))).ToHashSet();

        // pair all trees with all trees to the right and below and find out if their segment spans a square
        // is O(tree²) now

        var treesOrdered = treePos.OrderBy(t => t.row).ThenBy(t => t.col).ToArray();

        var rotatedSquares = TreePairs(treesOrdered).Select(tpair => (tpair.t1.col, tpair.t1.row, dx:tpair.t2.col - tpair.t1.col, dy:tpair.t2.row - tpair.t1.row))
                                                    .Where(t => t.dx > 0 && t.dy >= 0)
                                                    .Where(t => treePos.Contains((t.col + t.dx - t.dy, t.row + t.dy + t.dx)) &&
                                                                treePos.Contains((t.col - t.dy,        t.row + t.dx)))
                                                    .ToArray();

        if(drawPng)
        {
            (byte Red, byte Green, byte Blue)[,] png = CreateMapWithTrees(forest, treePos);
            foreach(var (col, row, dx, dy) in rotatedSquares)
            {
                VisualizationUtils.DrawLine(png, (40, 250, 60), (col * 10 + 5,             row * 10 + 5),              ((col + dx) * 10 + 5,      (row + dy) * 10 + 5));
                VisualizationUtils.DrawLine(png, (40, 250, 60), ((col + dx) * 10 + 5,      (row + dy) * 10 + 5),       ((col + dx - dy) * 10 + 5, (row + dy + dx) * 10 + 5));
                VisualizationUtils.DrawLine(png, (40, 250, 60), ((col + dx - dy) * 10 + 5, (row + dy + dx) * 10 + 5),  ((col - dy) * 10 + 5,      (row + dx) * 10 + 5));
                VisualizationUtils.DrawLine(png, (40, 250, 60), ((col - dy) * 10 + 5,      (row +dx) * 10 + 5),        (col * 10 + 5,             row * 10 + 5));
            }
            VisualizationUtils.WriteMulticolorMapToPngImage(png, @"day03-rotated-squares.png");
        }

        return rotatedSquares.Count();
    }

    // all pairs in a list of trees so that a pair contains all (t1, t2) where t1 is a tree and t2 a tree to the right to t1 in the list
    private static IEnumerable<(T t1, T t2)> TreePairs<T>(IEnumerable<T> trees)
        => trees.SkipLast(1).SelectMany((left, idx) => trees.Skip(idx + 1).Select(right => (left, right)));

    // plot all trees as * to a map 10 times the size of the input array for visualization
    private static (byte Red, byte Green, byte Blue)[,] CreateMapWithTrees(int[][] forest, HashSet<(int col, int row)> treePos)
    {
        var png = new (byte Red, byte Green, byte Blue)[forest.Length * 10, forest.Length * 10];
        foreach(var (col, row) in treePos)
        {
            png[col * 10 + 5, row * 10 + 5] = (255, 255, 255);

            png[col * 10 + 4, row * 10 + 5] = (255, 255, 255);
            png[col * 10 + 3, row * 10 + 5] = (255, 255, 255);
            png[col * 10 + 2, row * 10 + 5] = (255, 255, 255);

            png[col * 10 + 6, row * 10 + 5] = (255, 255, 255);
            png[col * 10 + 7, row * 10 + 5] = (255, 255, 255);
            png[col * 10 + 8, row * 10 + 5] = (255, 255, 255);

            png[col * 10 + 5, row * 10 + 4] = (255, 255, 255);
            png[col * 10 + 5, row * 10 + 3] = (255, 255, 255);
            png[col * 10 + 5, row * 10 + 2] = (255, 255, 255);

            png[col * 10 + 5, row * 10 + 6] = (255, 255, 255);
            png[col * 10 + 5, row * 10 + 7] = (255, 255, 255);
            png[col * 10 + 5, row * 10 + 8] = (255, 255, 255);

            png[col * 10 + 6, row * 10 + 6] = (255, 255, 255);
            png[col * 10 + 7, row * 10 + 7] = (255, 255, 255);
            png[col * 10 + 4, row * 10 + 6] = (255, 255, 255);
            png[col * 10 + 3, row * 10 + 7] = (255, 255, 255);
            png[col * 10 + 6, row * 10 + 4] = (255, 255, 255);
            png[col * 10 + 7, row * 10 + 3] = (255, 255, 255);
            png[col * 10 + 4, row * 10 + 4] = (255, 255, 255);
            png[col * 10 + 3, row * 10 + 3] = (255, 255, 255);
        }

        return png;
    }
}
