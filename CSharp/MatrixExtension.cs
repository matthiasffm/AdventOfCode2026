namespace matthiasffm.Common.Math;

using System.Numerics;
using Microsoft.VisualBasic;

public static class MatrixExtension
{
    extension<T>(T[,] mtx) where T : INumber<T>
    {
        public static T[,] operator *(T[,] m1, T[,] m2)
        {
            var result = new T[m2.GetLength(0), m1.GetLength(1)];

            for(int i = 0; i < m1.GetLength(1); i++)
            {
                for(int j = 0; j < m2.GetLength(0); j++)
                {
                    var sum = T.Zero;
                    for(int k = 0; k < m1.GetLength(0); k++)
                    {
                        sum += m1[k, i] * m2[j, k];
                    }
                    result[j, i] = sum;
                }
            }

            return result;
        }

        public static T[,] operator *(T[,] left, T factor)
        {
            var result = new T[left.GetLength(0), left.GetLength(1)];

            for(int i = 0; i < left.GetLength(0); i++)
            {
                for(int j = 0; j < left.GetLength(1); j++)
                {
                    result[i, j] = left[i, j] * factor;
                }
            }

            return result;
        }

        public static T[,] operator /(T[,] left, T factor)
        {
            var result = new T[left.GetLength(0), left.GetLength(1)];

            for(int i = 0; i < left.GetLength(0); i++)
            {
                for(int j = 0; j < left.GetLength(1); j++)
                {
                    result[i, j] = left[i, j] / factor;
                }
            }

            return result;
        }

        public T[,] Transpose()
        {
            var result = new T[mtx.GetLength(1), mtx.GetLength(0)];

            for(int i = 0; i < mtx.GetLength(0); i++)
            {
                for(int j = 0; j < mtx.GetLength(1); j++)
                {
                    result[j, i] = mtx[i, j];
                }
            }

            return result;
        }

        public T Determinant()
        {
            int n = mtx.GetLength(0);

            if(n == 1)
            {
                return mtx[0, 0];
            }

            if(n == 2)
            {
                return (mtx[0, 0] * mtx[1, 1]) - (mtx[0, 1] * mtx[1, 0]);
            }

            T determinant = T.Zero;
            T sign = T.One;

            for(int col = 0; col < n; col++)
            {
                determinant += sign * mtx[0, col] * mtx.SubMatrix(0, col).Determinant();
                sign *= -T.One;
            }

            return determinant;
        }

        public T[,] Adjugate()
        {
            int n = mtx.GetLength(0);
            var result = new T[n, n];

            if(n == 1)
            {
                result[0, 0] = T.One;
            }
            else if(n == 2)
            {
                result[0, 0] =  mtx[1, 1];
                result[1, 0] = -mtx[1, 0];
                result[0, 1] = -mtx[0, 1];
                result[1, 1] =  mtx[0, 0];
            }
            else
            {
                T sign = T.One;
                for(int row = 0; row < n; row++)
                {
                    for(int col = 0; col < n; col++)
                    {
                        // row, col = normal matrix
                        // col, row = transposed matrix and the result needs to be transposed
                        result[col, row] = sign * mtx.SubMatrix(row, col).Determinant();
                        sign *= -T.One;

                    }
                }
            }

            return result;
        }

        public T[,] Inverse()
        {
            var determinant = mtx.Determinant();
            if(determinant == T.Zero)
            {
                throw new DivideByZeroException("Determinant is zero");
            }

            return mtx.Adjugate() / determinant;
        }

        public T[,] GaussianElimination()
        {
            var rows = mtx.GetLength(0);
            var cols = mtx.GetLength(1);

            // ArgumentOutOfRangeException.ThrowIfNotEqual(rows + 1, cols);

            var echelonMtx = (T[,])mtx.Clone();

            var pivotRow = 0;
            var pivotCol = 0;

            while(pivotRow < rows - 1 && pivotCol < cols - 1)
            {
                // find pivot row with best (== max) value for pivoting
                var rowWithMax = Enumerable.Range(pivotRow, rows - pivotRow).MaxBy(row => Abs(echelonMtx[row, pivotCol]));

                if(echelonMtx[rowWithMax, pivotCol] == T.Zero)
                {
                    pivotCol++;
                }
                else
                {
                    echelonMtx.SwapRows(pivotRow, rowWithMax);

                    // adjust all rows below pivot row to make pivot col zero

                    for(int rowBelowPivot = pivotRow + 1; rowBelowPivot < rows; rowBelowPivot++)
                    {
                        var factor = echelonMtx[rowBelowPivot, pivotCol] / echelonMtx[pivotRow, pivotCol];

                        echelonMtx[rowBelowPivot, pivotCol] = T.Zero;
                        for(int j = pivotCol + 1; j < cols; j++)
                        {
                            echelonMtx[rowBelowPivot, j] = echelonMtx[rowBelowPivot, j] - echelonMtx[pivotRow, j] * factor;
                        }
                    }

                    pivotRow++;
                    pivotCol++;
                }
            }

            return echelonMtx;
        }

        public T[] Solve()
        {
            var gaussianMtx = mtx.GaussianElimination();
            var rows        = gaussianMtx.GetLength(0);
            var cols        = gaussianMtx.GetLength(1);

            ArgumentOutOfRangeException.ThrowIfNotEqual(rows + 1, cols);

            var result = new T[rows];

            for(int row = rows - 1; row >= 0; row--)
            {
                var col = row;
                if(gaussianMtx[row, col] == T.Zero)
                {
                    throw new ArgumentException("Gaussian Elimination matrix at [{row}, {col}] is zero. This means variable nr {col} is redundant");
                }

                var sum = Enumerable.Range(row + 1, rows - row - 1).Aggregate(T.Zero, (sum, c) => sum + gaussianMtx[row, c] * result[c]);
                result[row] = (gaussianMtx[row, cols - 1] - sum) / gaussianMtx[row, col];
            }

            return result;
        }

        private static T Abs(T x) => x > T.Zero ? x : -x;

        private void SwapRows(int row1, int row2)
        {
            if(row1 == row2)
            {
                return;
            }

            for(int col = 0; col < mtx.GetLength(1); col++)
            {
                (mtx[row2, col], mtx[row1, col]) = (mtx[row1, col], mtx[row2, col]);
            }
        }

        private T[,] SubMatrix(int excludeRow, int excludeCol)
        {
            int n = mtx.GetLength(0);
            var result = new T[n - 1, n - 1];

            int rowResult = 0;
            for(int row = 0; row < n; row++)
            {
                if(row != excludeRow)
                {
                    int colResult = 0;
                    
                    for(int col = 0; col < n; col++)
                    {
                        if(col != excludeCol)
                        {
                            result[rowResult, colResult] = mtx[row, col];
                            colResult++;
                        }
                    }
                    rowResult++;
                }
            }

            return result;
        }
    }
}
