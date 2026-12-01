namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;
using System;

/// <summary>
/// Theme: identifying cargo
/// </summary>
[TestFixture]
public class Day01
{
    private static int[] ParseData(IEnumerable<string> idsAsText) => [.. idsAsText.Select(i => int.Parse(i))];

    [Test]
    public void TestSamples()
    {
        var data = new [] {
            "57",
            "57",
            "55",
            "57",
            "76",
            "78",
            "57",
            "45",
            "43",
            "78",
            "43",
            "76",
            "43",
            "78",
            "57",
            "45",
            "57",
            "76",
            "43",
            "43",
            "76",
        };
        var ids = ParseData(data);

        Puzzle1(ids).Should().Be(186276);
        Puzzle2(ids).Should().Be(193050);
    }

    [Test]
    public void TestAocInput()
    {
        var data = FileUtils.ReadAllLines(this);
        var ids  = ParseData(data);

        Puzzle1(ids).Should().Be(236505828L);
        Puzzle2(ids).Should().Be(275757876L);
    }

    // There are sixtypes of things that the Elves need to find and load on the train before it can depart. All of the crates, tanks, boxes, and bins are
    // labeled with the ID number of the type of thing they contain; the Elves have even found a list of each container's ID number for you to reference.
    // The Elves are specifically searching for 3 item types: the contraptions, gizmos, and apparatuses. They have had no luck searching through the hundreds
    // of crates, but one of the Elves seems to recall that they used to have a lot of apparatuses and gizmos and contraptions. Maybe there's a faster way to
    // find what they're looking for than searching through all boxes: identify the three most common IDs in the list.
    //
    // Puzzle ==  What do you get if you multiply together the three IDs which appear most often?
    private static long Puzzle1(IEnumerable<int> ids)
    {
        var most3 = ids.GroupBy(i => i)
                       .Select(g => (Id:(long)g.Key, Count:g.Count()))
                       .OrderByDescending(g => g.Count)
                       .Take(3)
                       .ToArray();
        return most3[0].Id * most3[1].Id * most3[2].Id;
    }

    // You go to help the Elves looking for the remaining three types of things they need: thingamabobs, thingamajigs, and screws. One of the Elves vaguely
    // recalls her grandfather complaining about how he had to walk all the way across the shed every time he needed a thingamajig, thingamabob, or a screw,
    // since there were always so few containers of each. So this time, you'll need to identify the three least common IDs in the list.
    //
    // Puzzle == What do you get if you multiply together the three IDs which appear least often?
    private static long Puzzle2(IEnumerable<int> ids)
    {
        var bottom3 = ids.GroupBy(i => i)
                         .Select(g => (Id:(long)g.Key, Count:g.Count()))
                         .OrderBy(g => g.Count)
                         .Take(3)
                         .ToArray();
        return bottom3[0].Id * bottom3[1].Id * bottom3[2].Id;
    }
}
