namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;

using matthiasffm.Common.Collections;

/// <summary>
/// Theme: pushing microwave buttons
/// </summary>
[TestFixture]
public class Day05
{
    [Test]
    public void TestSamples()
    {
        Puzzle1("[9] [*9] [/2] [1->9] [oct] [bksp]").Should().Be(4268);
        Puzzle2("[9] [*9] [/2] [1->9] [oct] [bksp]").Should().Be(35332647);
    }

    [Test]
    public void TestAocInput()
    {
        var buttons = FileUtils.ReadAllText(this);

        Puzzle1(buttons).Should().Be(21505L);
        Puzzle2(buttons).Should().Be(39105514L);
    }

    // In one room, a group of Elves is struggling to figure out how to input the appropriate cook time for their lunch into their fancy microwaves. These
    // microwaves have a screen which can display digits, and they have buttons that let you input the cook time. However, one important difference is that
    // fancy microwaves have unusual buttons. The screen initially displays the value 0. The available buttons might be any of the following, where A and B
    // are placeholders for numbers:
    // [A]:    When pressed, appends A to the displayed value. So if the screen currently shows 0, pushing [3] once would change the value to 3, and pushing
    //         it a second time would change the value to 33.
    // [*A]:   When pressed, multiplies the displayed value by A. If the screen currently shows 123, pushing [*11] would change the value to 1353.
    // [/A]:   When pressed, divides the displayed value by A, rounded down. If the screen currently shows 118, pushing [/7] would change the value to 16.
    // [A->B]: When pressed, replaces all instances of A in the displayed value with B. If the screen currently shows 101, pushing [1->8] would change
    //         the value to 808.
    // [oct]:  When pressed, replaces the displayed value with the digits of its octal representation. If the screen currently shows 123, pushing [oct] would
    //         change the value to 173; pushing [oct] a second time would change the value to 255.
    // [bksp]: When pressed, removes the rightmost digit of the displayed value. If the screen currently shows 26, pushing [bksp] would change the value to 2;
    //         pushing [bksp] a second time would change the value to 0, and pushing [bksp] again would leave the value as 0.
    // Rather than call you every time they want to cook something in the microwave, the Elves would like to know every number that they can reach with at most
    // three button presses (starting from the screen displaying 0).
    //
    // Puzzle == Considering just the buttons on the Elves' fancy microwave, what is the sum of every number reachable in at most three button presses?
    private static long Puzzle1(string buttons)
    {
        var btns = buttons.Split("] [")
                          .Select(b => CreateButton(b.Trim(']').Trim('[')))
                          .ToArray();

        var results = new HashSet<long>
        {
            0L
        };

        for(int i = 0; i < btns.Length; i++)
        {
            var result1Button = btns[i].Press(0L);
            results.Add(result1Button);

            for(int j = 0; j < btns.Length; j++)
            {
                var result2Buttons = btns[j].Press(btns[i].Press(0L));
                results.Add(result2Buttons);

                for(int k = 0; k < btns.Length; k++)
                {
                    var result3Buttons = btns[k].Press(btns[j].Press(btns[i].Press(0L)));
                    results.Add(result3Buttons);
                }
            }
        }

        return results.Sum();
    }

    // Sometimes, when their code is compiling, the Elves have time for more than three button presses. They'd like to know every number they can make using
    // the buttons on the fancy microwave. Of course, even fancy microwaves have limits, regardless of what the fancy salespeople want you to believe. In this
    // case, the fancy microwave's screen can only display at most four digits. As a safety feature, if a button would cause the value displayed by the screen
    // to exceed four digits, that button instead does nothing.
    //
    // Puzzle == What is the sum of every number reachable in any number of button presses?
    private static long Puzzle2(string buttons)
    {
        var btns = buttons.Split("] [")
                          .Select(b => CreateButton(b.Trim(']').Trim('[')))
                          .ToArray();

        var results = new HashSet<long>
        {
            0L
        };
        var nextResults = new HashSet<long>();

        do
        {
            results.AddRange(nextResults);
            nextResults.Clear();

            foreach(var previousResult in results)
            {
                for(int i = 0; i < btns.Length; i++)
                {
                    var nextResult = btns[i].Press(previousResult);
                    if(nextResult < 10000 && !results.Contains(nextResult))
                    {
                        nextResults.Add(nextResult);
                    }
                }
            }
        }
        while(nextResults.Count > 0);

        return results.Sum();
    }

    private static IButton CreateButton(string btn)
    {
        if(btn[0] == '*')
        {
            return new MultiplyButton(btn[1..]);
        }
        else if(btn[0] == '/')
        {
            return new DivideButton(btn[1..]);
        }
        else if(btn.Contains("->"))
        {
            return new ReplaceButton(btn.Split("->"));
        }
        else if(btn == "oct")
        {
            return new OctalButton();
        }
        else if(btn == "bksp")
        {
            return new BackspaceButton();
        }
        else
        {
            return new DisplayedValueButton(btn);
        }
    }

    private interface IButton
    {
        public long Press(long input);
    }

    private class MultiplyButton(string multiplyValue) : IButton
    {
        private readonly long _factor = long.Parse(multiplyValue);

        public long Press(long input) { return input * _factor; }
    }

    private class DivideButton(string divideValue) : IButton
    {
        private readonly long _divsor = long.Parse(divideValue);

        public long Press(long input) { return input / _divsor; }
    }

    private class ReplaceButton(string[] replaceValues) : IButton
    {
        private readonly char _replace     = replaceValues[0][0];
        private readonly char _replaceWith = replaceValues[1][0];

        public long Press(long input) { return long.Parse(input.ToString().Replace(_replace, _replaceWith)); }
    }

    private class OctalButton() : IButton
    {
        public long Press(long input)
        {
            long octalValue = 0;
            long octalMult  = 1;

            while(input > 0)
            {
                octalValue += (input % 8) * octalMult;
                input /= 8;
                octalMult *= 10;
            }

            return octalValue;
        }
    }

    private class BackspaceButton() : IButton
    {
        public long Press(long input) { return input / 10; }
    }

    private class DisplayedValueButton(string displayedValue) : IButton
    {
        private readonly long _value = long.Parse(displayedValue);

        public long Press(long input) { return input * 10 + _value; }
    }
}
