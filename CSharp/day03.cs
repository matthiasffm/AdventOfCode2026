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
        // O(trees²) if all trees are in a line, here more like O(trees*logtrees)

        return forest.Select((treesInRow, row) => (treesInRow, row))
                     .Where(r => r.treesInRow.Length > 1)
                     .SelectMany(r => TreePairs(forest[r.row]).Select(s => (colStart:s.t1, colEnd:s.t2, bottomRow: r.row + s.t2 - s.t1)))
                     .Count(s => treePos.Contains((s.colStart, s.bottomRow)) && treePos.Contains((s.colEnd, s.bottomRow)));
    }

    // One of the Elves points out that the local afforestation protocols don't actually require that the trees be planted in a grid-aligned way. The resulting squares might
    // be rotated! 
    //
    // Puzzle == Analyze your map again. Allowing for rotated squares, how many squares does the map contain?
    private static int Puzzle2(int[][] forest)
    {
        var treePos = forest.SelectMany((l, row) => l.Select(col => (col, row))).ToHashSet();

        // pair all trees with all trees to the right and below and find out if their segment spans a square
        // is O(tree²) now

        var treesOrdered = treePos.OrderBy(t => t.row).ThenBy(t => t.col).ToArray();

        return TreePairs(treesOrdered).Select(tpair => (tpair.t1, tpair.t2, dx:tpair.t2.col - tpair.t1.col, dy:tpair.t2.row - tpair.t1.row))
                                      .Where(tpair => tpair.dx > 0 && tpair.dy >= 0)
                                      .Count(tpair => treePos.Contains((tpair.t1.col + tpair.dx - tpair.dy, tpair.t1.row + tpair.dy + tpair.dx)) &&
                                                      treePos.Contains((tpair.t1.col - tpair.dy,            tpair.t1.row + tpair.dx)));
    }

    // all pairs in a list of trees so that a pair contains all (t1, t2) where t1 is a tree and t2 a tree to the right to t1 in the list
    private static IEnumerable<(T t1, T t2)> TreePairs<T>(IEnumerable<T> trees)
        => trees.SkipLast(1).SelectMany((left, idx) => trees.Skip(idx + 1).Select(right => (left, right)));
}
