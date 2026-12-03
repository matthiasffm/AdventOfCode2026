namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;

using matthiasffm.Common.Collections;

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

        Puzzle1(forest).Should().Be(377);
        Puzzle2(forest).Should().Be(1773);
    }

    // The local afforestation protocols call for trees in artificial forests to be somewhat evenly spaced, causing them to sometimes appear in predictable arrangements. Even
    // if the forest has been left unattended for a while, these predictable arrangements can sometimes still be detected. The Elves hand you a map of all of the trees in the
    // area. Your job is to count the number of times that four trees occur exactly at the four corners of a grid-aligned square.
    //
    // Puzzle == Analyze your map of all the trees in the area. How many squares does the map contain?
    private static int Puzzle1(int[][] forest)
    {
        var treePos = forest.SelectMany((l, row) => l.Select(col => (col, row))).ToHashSet();

        // test for each tree if any of the trees to its right form a square with 2 other trees in the forest
        // O(trees²) if all trees are in a line, here more like O(trees*log_trees)

        return forest.Select((treesInRow, row) => (treesInRow, row))
                     .Where(r => r.treesInRow.Length > 1)
                     .SelectMany(r => RowSegments(forest[r.row]).Select(s => (s.start, s.end, bottomRow: r.row + s.start - s.end)))
                     .Count(s => treePos.Contains((s.start, s.bottomRow)) && treePos.Contains((s.end, s.bottomRow)));
    }

    // all pairs in a row of a tree t and a tree to the right of t
    private static IEnumerable<(int start, int end)> RowSegments(IEnumerable<int> row)
        => row.SkipLast(1).SelectMany((left, idx) => row.Skip(idx + 1).Select(right => (left, right)));

    // One of the Elves points out that the local afforestation protocols don't actually require that the trees be planted in a grid-aligned way. The resulting squares might
    // be rotated! 
    //
    // Puzzle == Analyze your map again. Allowing for rotated squares, how many squares does the map contain?
    private static int Puzzle2(int[][] forest)
    {
        var treePos = forest.SelectMany((l, row) => l.Select(col => (col, row))).ToHashSet();

        // find all col/row offsets in the forest which are square and test every tree if its forms a square with any of that offset
        // O(trees³) in a worst case

        var segmentOffsets = treePos.Variations(treePos)
                                    .Select(s => (cols:s.Item2.col - s.Item1.col, rows:s.Item2.row - s.Item1.row))
                                    .GroupBy(s => s)
                                    .Where(g => g.Count() > 1)
                                    .Select(g => g.Key)
                                    .ToHashSet();

        var squareOffsets = segmentOffsets.Where(s => s.cols > 0 && s.rows >= 0 && segmentOffsets.Contains((-s.rows, s.cols)))
                                          .ToHashSet();

        return treePos.Sum(t => squareOffsets.Count(offset => treePos.Contains((t.col + offset.cols,               t.row + offset.rows)) &&
                                                              treePos.Contains((t.col + offset.cols - offset.rows, t.row + offset.rows + offset.cols)) &&
                                                              treePos.Contains((t.col - offset.rows,               t.row + offset.cols))));
    }
}
