namespace AdventOfCode2026;

using System.Diagnostics;
using FluentAssertions;
using NUnit.Framework;

/// <summary>
/// Theme: seeding passwords
/// </summary>
[TestFixture]
public class Day08
{
    private static (string seed, int start, int length) ParseData(string[] input)
    {
        return (input[0][(input[0].IndexOf(':') + 2)..],
                int.Parse(input[1][(input[1].IndexOf(':') + 2)..]),
                int.Parse(input[2][(input[2].IndexOf(':') + 2)..]));
    }

    [Test]
    public void TestSamples()
    {
        var input = new [] {
            "Seed: abcde",
            "Password start: 60",
            "Password length: 8",
        };
        var (seed, start, length) = ParseData(input);

        Puzzle1(seed, start, length).Should().Be("dceacbed");
        Puzzle2(seed, start, length).Should().Be("edebcaac");
    }

    [Test]
    public void TestAocInput()
    {
        var input = FileUtils.ReadAllLines(this);
        var (seed, start, length) = ParseData(input);

        Puzzle1(seed, start, length).Should().Be("hfdwnrcnqcdwnqhf");
        Puzzle2(seed, start, length).Should().Be("rchfddcqnrchfnwd");
    }

    // To access the facility, you need to know a special password which the Elves generate anticryptographically from a seed and some parameters (your puzzle input). The seed is a small string of letters
    // that act as the starting point for the string extension algorithm. The algorithm lets you generate a much longer string of letters from the seed. The parameters tell you which letters in the much
    // longer string are the actual password. The algorithm extends the seed into a much longer string over a series of steps. Each step takes the string from the previous step as input and produces a new,
    // longer string. (On step 1, there is no previous step, and so its input is the seed.) On each step N (starting with N=1), find the N letters that start from the Nth letter in the string, and copy
    // those letters in the reverse order to the end of the string. So, step 1 would use just the first letter of the string, step 2 would use the 2 letters starting with the 2nd letter in the string, step
    // 3 would use the 3 letters starting with the 3rd letter in the string, and so on.
    //
    // Puzzle == Using the seed, password start, and password length given to you by the Elves, what is the password?
    private static string Puzzle1(string seed, int start, int length)
    {
        // just do this the naive way with string concatenation exactly like the problem explanation says

        var password = seed.ToCharArray();
        var n = 1;
        
        do
        {
            password = [.. password, .. password.Skip(n - 1).Take(n).Reverse()];
            n++;
        }
        while(password!.Length < start + length);

        password = password.Skip(start - 1).Take(length).ToArray();

        return new string(password);
    }

    // The pass facility warden says the password word does not pass. The Elves look worried for a moment, but then realize they forgot to tell you about a recent change to the security protocol:
    // You need to add 100000000000000 to the "Password start" value.
    // 
    // Puzzle == Add 100000000000000 to your password start. What is the new password?
    private static string Puzzle2(string seed, long passwordStart, int length)
        => new([.. Enumerable.Range(0, length).Select(i => FindSourceCharacter(seed, 100000000000000L + passwordStart + i - 1))]);

    // work backwards for a single character from a given position to the position in the previous iteration step until
    // the seed is reached and the source character is known
    private static char FindSourceCharacter(string seed, long position)
    {
        do
        {
            var iteration        = CalcIteration(position - seed.Length + 1);
            var startOfIteration = (iteration - 1) * iteration / 2 + seed.Length;
            var offsetInverted   = startOfIteration + iteration - position - 1;

            position = iteration + offsetInverted - 1;
        }
        while(position >= seed.Length);

        return seed[(int)position];
    }

    // every iteration step the step length grows by 1 and so the length l of the whole string for step n is l = n * (n + 1) / 2
    // so n² + n = 2l => n² + n - 2l = 0 => solve for l
    private static long CalcIteration(long n) => (long)((Math.Sqrt(8d * n + 1d) - 1d) / 2d + 0.9999999d);
}
