namespace AdventOfCode2026;

using FluentAssertions;
using NUnit.Framework;
using System.Numerics;

using matthiasffm.Common.Collections;
using matthiasffm.Common.Math;

/// <summary>
/// Theme: find location of emergency backup shovel
/// </summary>
[TestFixture]
public class Day07
{
    private static IEnumerable<ILocationInstruction> ParseData(string[] lines)
        => lines.Select(line => line.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Select<string[], ILocationInstruction>(split => split[2] switch
                {
                    "at"      => new AbsoluteLocation(split[0], int.Parse(split[3]), int.Parse(split[4])),
                    "between" => new HalfwayLocation(split[0], split[3], split[5]),
                    _         => new RelativeLocation(split[0], int.Parse(split[2]), int.Parse(split[3]), split[5]),
                })
                .ToArray();

    [Test]
    public void TestSamples()
    {
        var instructions = ParseData(["A is at 10606,13707",
                                      "B is +17,-161 from A",
                                      "C is -91,+60 from D",
                                      "E is at 10379,13888",
                                      "G is +0,-0 from H",
                                      "SHOVEL is between F and C",
                                      "F is at 9960,13817",
                                      "D is between E and B"]);

        Puzzle1(instructions).Should().Be((10185, 13797));
        Puzzle2(instructions, "SHOVEL").Should().Be((10185, 13797));
    }

    [Test]
    public void TestAocInput()
    {
        var lines        = FileUtils.ReadAllLines(this);
        var instructions = ParseData(lines);

        Puzzle1(instructions).Should().Be((14615, 12431));
        Puzzle2(instructions, "SHOVEL").Should().Be((14615, 12431));
        Puzzle2(instructions, "X").Should().Be((13231, 15187));
    }

    // The Elves bring the train to a stop at the base of a large volcano. An entire barrel of quantum uncertainty has been buried here under the ash and volcanic rock for security reasons. For
    // additional security reasons the Elves didn't bring the shovel. You need to find the emergency backup shovel by following the very convenient emergency backup shovel location instructions
    // that one of the Elves keeps taped to the inside of his hat at all times. The location instructions describe a set of 2D locations, each named by a unique sequence of capital letters. The
    // locations are described in the following ways:
    // - ABCD is at 123,456 means that location ABCD is at coordinates 123,456.
    // - XYZ is -2,+8 from ABCD means that location XYZ's coordinates can be found by starting at location ABCD and then going -2,+8 from there.
    // - MNK is between ABCD and XYZ means that location MNK is exactly halfway between locations ABCD and XYZ.
    //
    // Puzzle == As he hands you the document from the inside of his hat, the Elf warns you to be careful; there are a lot of extra unrelated instructions in there for non-shovel things. What are
    //           the coordinates of the SHOVEL?
    private static (int x, int y) Puzzle1(IEnumerable<ILocationInstruction> locationInstructions)
    {
        var queue = new Queue<ILocationInstruction>(locationInstructions);
        var facts = new Dictionary<string, (int x, int y)>();

        int unsuccessfulDequeues = 0;

        // just try to directly solve equations until no variable and equation is left to solve or SHOVEL can be solved directly

        do
        {
            var current = queue.Dequeue();
            if(current.CanSolve(facts))
            {
                var (location, x, y) = current.Solve(facts);
                facts.Add(location, (x, y));

                if(location == "SHOVEL")
                {
                    return facts["SHOVEL"];
                }

                unsuccessfulDequeues = 0;
            }
            else
            {
                queue.Enqueue(current);

                unsuccessfulDequeues++;
            }
        }
        while(queue.Count > unsuccessfulDequeues);

        return (0, 0);
    }

    // The Elves excitedly locate the shovel under a pile of excellent metamorphic rocks! Unfortunately, there's another problem. As an even further layer of security, the Elves also don't actually
    // know where the barrel of quantum uncertainty was buried. Fortunately, the Elf who gave you the instructions remembers one important detail: they buried it under a giant X.
    //
    // Puzzle == Check your location instructions again. What are the coordinates of the X?
    private static (int x, int y) Puzzle2(IEnumerable<ILocationInstruction> locationInstructions, string solveFor)
    {
        // only consider vars and equations related to solveFor => that reduces the size of the matrix significantly by around 30 percent
        // reversing the order means the equation with X is not the first row in the matrix => this is better for solving for X

        var instrForSolving = FindAllInstructionsRelatedTo(locationInstructions, solveFor);
        instrForSolving.Reverse();

        // build matrix from equations like this for A = [67,12], C = B + [8, 7], A halfway between B and C:
        //  A  B  C  D  resX resY
        //  1  0  0  0   67   12 
        //  0  1 -1  0   -8   -7
        // -1  2 -1  0    0    0
        // factors in A B C D dont change between equations, only rows resX and resY do

        var varsIds = instrForSolving.SelectMany(i => i.Vars)
                                     .ToHashSet()
                                     .Select((v, i) => (var:v, idx:i))
                                     .ToDictionary(v => v.var, v => v.idx);

        var equationsMtx = new double[instrForSolving.Count, varsIds.Count + 2];

        int row = 0;
        foreach(var instr in instrForSolving)
        {
            foreach(var varOfInstr in instr.Vars)
            {
                equationsMtx[row, varsIds[varOfInstr]] = instr.GetMatrixValue(varOfInstr);
            }
            var (x, y) = instr.GetResultValue();
            equationsMtx[row, varsIds.Count]     = x;
            equationsMtx[row, varsIds.Count + 1] = y;

            row++;
        }

        // now solve for var X by using Gaussian Elimination

        var echelonMtx         = equationsMtx.GaussianElimination();
        var (resultX, resultY) = SolveFor(echelonMtx, varsIds[solveFor]);

        return ((int)resultX, (int)resultY);
    }

    // try if there is a direct solution for varId in the echolon matrix
    // direct solution == only a value for varId is left in a row
    private static (T, T) SolveFor<T>(T[,] echelonMtx, int varId) where T: INumber<T>
    {
        var rows = echelonMtx.GetLength(0);
        var cols = echelonMtx.GetLength(1);

        for(int row = 0; row < rows; row++)
        {
            if(echelonMtx[row, varId] != T.Zero)
            {
                if(Enumerable.Range(0, cols - 2).Count(col => echelonMtx[row, col] != T.Zero) == 1)
                {
                    return (echelonMtx[row, cols - 2] / echelonMtx[row, varId],
                            echelonMtx[row, cols - 1] / echelonMtx[row, varId]);
                }
            }
        }

        throw new ArgumentException("Matrix is not solvable for the specified variable", nameof(varId));
    }

    // find transitive hull of instructions related to the solveFor variable/location
    private static List<ILocationInstruction> FindAllInstructionsRelatedTo(IEnumerable<ILocationInstruction> locationInstructions, string solveFor)
    {
        var allInstructions         = new Queue<ILocationInstruction>(locationInstructions);
        var instructionsForSolveFor = new List<ILocationInstruction>();
        var varsForSolveFor         = new HashSet<string> { solveFor };

        int nmbrUnsuccessfulDequeues = 0;

        do
        {
            var nextInstr = allInstructions.Dequeue();

            if(nextInstr.Vars.Any(nextInstrVar => varsForSolveFor.Contains(nextInstrVar)))
            {
                instructionsForSolveFor.Add(nextInstr);
                varsForSolveFor.AddRange(nextInstr.Vars);
                nmbrUnsuccessfulDequeues = 0;
            }
            else
            {
                allInstructions.Enqueue(nextInstr);
                nmbrUnsuccessfulDequeues++;
            }
        }
        while(nmbrUnsuccessfulDequeues <= allInstructions.Count);

        return instructionsForSolveFor;
    }

    #region instruction classes

    private interface ILocationInstruction
    {
        IEnumerable<string> Vars { get; }
        int GetMatrixValue(string var);
        (int x, int y) GetResultValue();
        bool CanSolve(IDictionary<string, (int x, int y)> knownLocations);
        (string location, int x, int y) Solve(IDictionary<string, (int x, int y)> knownLocations);
    }

    public class AbsoluteLocation(string location, int x, int y) : ILocationInstruction
    {
        private readonly string _location = location;
        private readonly int _x = x;
        private readonly int _y = y;
        public double X => _x;
        public double Y => _y;
        public IEnumerable<string> Vars => [ _location ];
        public int GetMatrixValue(string var) => 1;
        public (int x, int y) GetResultValue() => (_x, _y);
        public bool CanSolve(IDictionary<string, (int x, int y)> knownLocations) => true;
        public (string location, int x, int y) Solve(IDictionary<string, (int x, int y)> knownLocations) => (_location, _x, _y);
    }

    public class RelativeLocation(string location, int dx, int dy, string from) : ILocationInstruction
    {
        private readonly string _location = location;
        private readonly int _dx = dx;
        private readonly int _dy = dy;
        private readonly string _from = from;

        public IEnumerable<string> Vars => [ _from, _location ];
        public int GetMatrixValue(string var) => var == _from ? 1 : -1;
        public (int x, int y) GetResultValue() => (-_dx, -_dy);
        public bool CanSolve(IDictionary<string, (int x, int y)> knownLocations)
            => knownLocations.ContainsKey(_from) || knownLocations.ContainsKey(_location);
        public (string location, int x, int y) Solve(IDictionary<string, (int x, int y)> knownLocations)
            => knownLocations.TryGetValue(_from, out (int x, int y) from)
                ? (_location, from.x + _dx, from.y + _dy)
                : (_from, knownLocations[_location].x - _dx, knownLocations[_location].y - _dy);
    }

    public class HalfwayLocation(string location, string from, string to) : ILocationInstruction
    {
        private readonly string _location = location;
        private readonly string _from = from;
        private readonly string _to = to;

        public IEnumerable<string> Vars => [ _from, _location, _to ];
        public int GetMatrixValue(string var) => var == _from ? -1 : (var == _location ? 2 : -1);
        public (int x, int y) GetResultValue() => (0, 0);
        public bool CanSolve(IDictionary<string, (int x, int y)> locs)
            => locs.ContainsKey(_from) && locs.ContainsKey(_to) ||
               locs.ContainsKey(_from) && locs.ContainsKey(_location) ||
               locs.ContainsKey(_location) && locs.ContainsKey(_to);
        public (string location, int x, int y) Solve(IDictionary<string, (int x, int y)> locs)
            => (locs.ContainsKey(_from), locs.ContainsKey(_location), locs.ContainsKey(_to)) switch
            {
                (true, false, true) => (_location, (locs[_from].x + locs[_to].x) / 2,     (locs[_from].y + locs[_to].y) / 2),
                (true, true, false) => (_to,       2 * locs[_location].x - locs[_from].x, 2 * locs[_location].y - locs[_from].y),
                (false, true, true) => (_from,     2 * locs[_location].x - locs[_to].x,   2 * locs[_location].y - locs[_to].y),
                _                   => throw new InvalidOperationException(),
            };
    }

    #endregion
}
