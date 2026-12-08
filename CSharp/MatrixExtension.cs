namespace matthiasffm.Common.Math;

using System.Numerics;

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

        public T[,] Inverse()
        {
            var determinant = mtx.Determinant();
            if(determinant == T.Zero)
            {
                throw new DivideByZeroException("Determinant is zero");
            }

            return mtx.Adjugate() / determinant;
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
