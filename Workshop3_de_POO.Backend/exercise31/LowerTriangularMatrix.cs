using System;
using System.Text;

namespace Workshop3_de_POO.Backend.exercise31
{
    public class LowerTriangularMatrix
    {
        private int _n;
        private int[,] _matrix = null!;

        public int N
        {
            get { return _n; }
            set { _n = ValidateN(value); }
        }

        public LowerTriangularMatrix(int n)
        {
            N = n;
            GenerateMatrix();
        }

        private int ValidateN(int n)
        {
            if (n <= 0) throw new ArgumentException("El orden de la matriz debe ser mayor a 0.");
            return n;
        }

        private void GenerateMatrix()
        {
            _matrix = new int[N, N];
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    _matrix[i, j] = i + j;
                }
            }
        }

        public string GetFullMatrixString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    sb.Append($"{_matrix[i, j],-5}");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        public string GetLowerTriangularString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    if (j <= i)
                    {
                        sb.Append($"{_matrix[i, j],-5}");
                    }
                    else
                    {
                        sb.Append($"{"",-5}");
                    }
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}