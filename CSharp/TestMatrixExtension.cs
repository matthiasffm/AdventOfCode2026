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
}
