namespace matthiasffm.Common.Test;

using FluentAssertions;
using NUnit.Framework;

using matthiasffm.Common.Math;

[TestFixture]
public class TestMatrixExtensions
{
    [Test]
    public void TestDeterminant2x2()
    {
        // arrange

        int[,] m1 = { { 5, 8 }, { 6, 9 } };
        int[,] m2 = { { 4, 7 }, { 6, 9 } };

        // act

        var d1 = m1.Determinant();
        var d2 = m2.Determinant();

        // assert

        d1.Should().Be(-3);
        d2.Should().Be(-6);
    }

    [Test]
    public void TestDeterminant3x3()
    {
        // arrange

        int[,] m1 = { { 1, 0, 0 }, { 3, 3, 0 }, { 5, 2, -1 } };
        int[,] m2 = { { 2, 1, 3 }, { 0, 2, 4 }, { 1, 1, 2 } };
        int[,] m3 = { { 1, 4, 7 }, { 2, 5, 8 }, { 3, 6, 9 } };
        int[,] m4 = { { 2, 3, 1 }, { 0, 4, 5 }, { 1, 6, 2 } };
        int[,] m5 = { { 1, 2, 1 }, { 0, 3, 0 }, { 4, 1, 2 } };
        int[,] m6 = { { 3, 1, 2 }, { 0, 2, 5 }, { 2, 0, 4 } };

        // act

        var d1 = m1.Determinant();
        var d2 = m2.Determinant();
        var d3 = m3.Determinant();
        var d4 = m4.Determinant();
        var d5 = m5.Determinant();
        var d6 = m6.Determinant();

        // assert

        d1.Should().Be(-3);
        d2.Should().Be(-2);
        d3.Should().Be(0);
        d4.Should().Be(-33);
        d5.Should().Be(-6);
        d6.Should().Be(26);
    }

    [Test]
    public void TestAdjugate2x2()
    {
        // arrange

        int[,] m = { { 1, 2 }, { 3, 4 } };

        // act

        var a = m.Adjugate();

        // assert

        int[,] expectedA = { { 4, -2 }, { -3, 1 } };
        a.Should().BeEquivalentTo(expectedA);
    }

    [Test]
    public void TestAdjugate3x3()
    {
        // arrange

        int[,] m = { { -3, 2, -5 }, { -1, 0, -2 }, { 3, -4, 1 } };

        // act

        var a = m.Adjugate();

        // assert

        int[,] expectedA = { { -8, 18, -4 }, { -5, 12, -1 }, { 4, -6, 2 } };
        a.Should().BeEquivalentTo(expectedA);
    }

    [Test]
    public void TestInverse2x2()
    {
        // arrange

        double[,] m = { { 1, 2 }, { 3, 4 } };

        // act

        var a = m.Inverse();

        // assert

        double[,] expectedA = { { -2, 1 }, { 3.0/2, -1.0/2 } };
        a.Should().BeEquivalentTo(expectedA);
    }

    [Test]
    public void TestInverse3x3()
    {
        // arrange

        double[,] m1 = { { 1, 0, 0 }, { 3, 3, 0 }, { 5, 2, -1 } };
        double[,] m2 = { { 2, 1, 3 }, { 0, 2, 4 }, { 1, 1, 2 } };
        double[,] m3 = { { 1, 2, 3 }, { 0, 1, 4 }, { 5, 6, 0 } };

        // act

        var inv1 = m1.Inverse();
        var inv2 = m2.Inverse();
        var inv3 = m3.Inverse();

        // assert

        double[,] expectedInv1 = { { 1, 0, 0 }, { -1, 1.0/3, 0 }, { 3, 2.0/3, -1 } };
        inv1.Should().BeEquivalentTo(expectedInv1);
        double[,] expectedInv2 = { { 0, -1.0/2, 1 }, { -2, -1.0/2, 4 }, { 1, 1.0/2, -2 } };
        inv2.Should().BeEquivalentTo(expectedInv2);
        double[,] expectedInv3 = { { -24, 18, 5 }, { 20, -15, -4 }, { -5, 4, 1 } };
        inv3.Should().BeEquivalentTo(expectedInv3);
    }

    [Test]
    public void TestTranspose()
    {
        // arrange

        int[,] m1 = { { 1, 2 }, { 3, 4 } };
        int[,] m2 = { { -3, 2, -5 }, { -1, 0, -2 }, { 3, -4, 1 } };
        int[,] m3 = { { 13, 2 }, { 0, 12 }, { 3, -4 } };

        // act

        var t1 = m1.Transpose();
        var t2 = m2.Transpose();
        var t3 = m3.Transpose();

        // assert

        int[,] expectedT1 = { { 1, 3 }, { 2, 4 } };
        t1.Should().BeEquivalentTo(expectedT1);
        int[,] expectedT2 = { { -3, -1, 3 }, { 2, 0, -4 }, { -5, -2, 1 } };
        t2.Should().BeEquivalentTo(expectedT2);
        int[,] expectedT3 = { { 13, 0, 3 }, { 2, 12, -4 } };
        t3.Should().BeEquivalentTo(expectedT3);
    }


    [Test]
    public void TestGaussianEliminationIsImmutable()
    {
        // arrange

        double[,] m = { {  2,  1, -1,   8 },
                        { -3, -1,  2, -11 },
                        { -2,  1,  2,  -3 } };

        // act

        var gauss = m.GaussianElimination();

        // assert

        double[,] original = { {  2,  1, -1,   8 },
                               { -3, -1,  2, -11 },
                               { -2,  1,  2,  -3 }};
        m.Should().BeEquivalentTo(original);
        gauss.Should().NotBeEquivalentTo(original, opt => opt.Using<double>(ctx => ctx.Subject.Should().BeApproximately(ctx.Expectation, 0.000000001d)).WhenTypeIs<double>());
    }

    [Test]
    public void TestGaussianElimination3x3()
    {
        // arrange

        double[,] m = { {  2,  1, -1,   8 },
                        { -3, -1,  2, -11 },
                        { -2,  1,  2,  -3 } };

        // act

        var gauss    = m.GaussianElimination();
        var solution = m.Solve();

        // assert

        double[,] expectedRes = { { -3d,  -1d,   2d,  -11d },
                                  { 0d, 5d/3, 2d/3, 13d/3 },
                                  { 0d,   0d, 1d/5, -1d/5 } };
        gauss.Should().BeEquivalentTo(expectedRes, opt => opt.Using<double>(ctx => ctx.Subject.Should().BeApproximately(ctx.Expectation, 0.000000001d)).WhenTypeIs<double>());

        double[] expectedSolution = [2, 3, -1];
        solution.Should().BeEquivalentTo(expectedSolution, opt => opt.Using<double>(ctx => ctx.Subject.Should().BeApproximately(ctx.Expectation, 0.000000001d)).WhenTypeIs<double>());
    }

    [Test]
    public void TestGaussianElimination6x6()
    {
        // arrange

        double[,] m = { {     1,     0,   0,     0,     0, 0, 10623 },
                        {     0,     1,  -1,     0,     0, 0,   -91 },
                        {     0,     0,   0,     1,     0, 0, 10379 },
                        {     0, -1d/2,   0,     0, -1d/2, 1,     0 },
                        {     0,     0,   0,     0,     1, 0,  9960 },
                        { -1d/2,     0,   1, -1d/2,     0, 0,     0 } };

        // act

        var gaus     = m.GaussianElimination();
        var solution = m.Solve();

        // assert

        double[,] expectedRes = { { 1, 0,  0,     0, 0, 0, 10623  },
                                  { 0, 1, -1,     0, 0, 0, -91    },
                                  { 0, 0,  1, -0.5d, 0, 0, 5311.5 },
                                  { 0, 0,  0,     1, 0, 0, 10379  },
                                  { 0, 0,  0,     0, 1, 0, 9960   },
                                  { 0, 0,  0,     0, 0, 1, 10185  } };
        gaus.Should().BeEquivalentTo(expectedRes, opt => opt.Using<double>(ctx => ctx.Subject.Should().BeApproximately(ctx.Expectation, 0.000000001d)).WhenTypeIs<double>());
       
        double[] expectedSolution = [10623, 10410, 10501, 10379, 9960, 10185];
        solution.Should().BeEquivalentTo(expectedSolution, opt => opt.Using<double>(ctx => ctx.Subject.Should().BeApproximately(ctx.Expectation, 0.000000001d)).WhenTypeIs<double>());
    }

    [Test]
    public void TestGaussianEliminationNoSolution()
    {
        // arrange

        double[,] m = { { 1,  3,  1,  9 },
                        { 1,  1, -1,  1 },
                        { 3, 11,  5, 35 } };

        // act

        var gauss = m.GaussianElimination();

        // assert

        double[,] expectedResult = { { 3d,   11d,    5d,    35d },
                                     { 0d, -8d/3, -8d/3, -32d/3 },
                                     { 0d,    0d,    0d,     0d } };
        gauss.Should().BeEquivalentTo(expectedResult, opt => opt.Using<double>(ctx => ctx.Subject.Should().BeApproximately(ctx.Expectation, 0.000000001d)).WhenTypeIs<double>());
        // no solution for equations in m => last row in gauss elim matrix is zeroed out
        gauss[2, 2].Should().Be(0d);
        gauss[2, 3].Should().Be(0d);
    }
}
