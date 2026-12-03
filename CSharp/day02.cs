namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;

/// <summary>
/// Theme: traveling robots
/// </summary>
[TestFixture]
public class Day02
{
    private static IEnumerable<int> ParseData(IEnumerable<string> idsAsText) => idsAsText.Select(id => int.Parse(id));

    [Test]
    public void TestSamples()
    {
        Puzzle1("obbvb").Should().Be(16);
        Puzzle1("roygbv").Should().Be(11);
        Puzzle1("vbgyor").Should().Be(30);
        Puzzle1("vvvvvv").Should().Be(35);

        Puzzle2("rybryb").Should().Be(32);
        Puzzle2("vrvbvg").Should().Be(33);
        Puzzle2("groovyyoyo").Should().Be(55);
        Puzzle2("roygbvroygbvroygbv").Should().Be(103);
    }

    [Test]
    public void TestAocInput()
    {
        var pgm = FileUtils.ReadAllText(this);

        Puzzle1(pgm).Should().Be(3268);
        Puzzle2(pgm).Should().Be(5575);
    }

    // You learn that the robot's job is to follow a long series of colorful waypoints, automatically watering, fertilizing, and weeding as it travels. The Elves are trying to figure out how far the
    // robot's current program will take it. The waypoints appear in a repeating pattern of six colors: red (r), orange (o), yellow (y), green (g), blue (b), and violet (v). The robot starts at a red
    // waypoint.
    // The robot has a program which tells it which color of waypoint to go to next. The robot always goes to the very next waypoint of the indicated color. So, if the robot were at a red waypoint, an
    // instruction of o would cause it to travel a distance of 1 (to the waypoint directly in front of it), while an instruction of r would cause it to travel a distance of 6 before it found the next
    // red waypoint.
    //
    // Puzzle == Starting at a red waypoint, what distance would the program cause the robot to travel?
    private static int Puzzle1(string pgm) =>
        pgm.Aggregate(0, (pos, stmt) => pos +  Distance(stmt, pos));

    /// <summary>
    /// calculates the distance from pos to the next occurrence of c.
    /// </summary>
    private static int Distance(char c, int pos)
    {
        // waypoints are "roygbv" in a repeating pattern so distance is mod 6

        var d = c switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            _   => 5,
        };

        return (pos % 6 < d) ? d - (pos % 6) : 6 + d - (pos % 6);
    }

    // Unfortunately, you've confirmed the Elves' suspicions: this program simply won't take the robot far enough. The Elves would just give the robot a longer program, but some of the keys on their keyboard
    // are broken, so they can't type the letters they need. The only thing they can do is rearrange the colors in the existing program. However, they do know a trick for making the robot travel long distances.
    // Whenever the robot is about to move, it should always get the instruction that would cause it to move the furthest. So, if the robot is at an orange waypoint, it would be best if the robot's next
    // instruction were o (for distance 6); if there aren't any o instructions left, the next-best instruction would be r (for distance 5), and so on.
    // So, your job is to rearrange the colors in the robot's program so that each color causes the robot to move as far as possible.
    //
    // Puzzle == Use the Elves' trick to rearrange the instructions in the program. Starting at a red waypoint, what distance would the rearranged program cause the robot to travel?
    private static int Puzzle2(string pgm)
    {
        // rearranging the pgm is O(nlogn) because of the sort by character
        // this is not necessary, just count the occurences of the letters in O(n) and multiply by 6

        var chars = new Dictionary<char, int>
        {
            ['r'] = 0,
            ['v'] = 0,
            ['b'] = 0,
            ['g'] = 0,
            ['y'] = 0,
            ['o'] = 0,
        };
        foreach(var letter in pgm)
        {
            chars[letter]++;
        }

        return chars['r'] * 6 +
               chars['v'] * 6 + (chars['v'] > 0 || chars['b'] > 0 || chars['g'] > 0 || chars['y'] > 0 || chars['o'] > 0 ? -1 : 0) + 
               chars['b'] * 6 + (chars['b'] > 0 || chars['g'] > 0 || chars['y'] > 0 || chars['o'] > 0 ? -1 : 0) + 
               chars['g'] * 6 + (chars['g'] > 0 || chars['y'] > 0 || chars['o'] > 0 ? -1 : 0) + 
               chars['y'] * 6 + (chars['y'] > 0 || chars['o'] > 0 ? -1 : 0) + 
               chars['o'] * 6 + (chars['o'] > 0 ? -1 : 0);
    }
}
