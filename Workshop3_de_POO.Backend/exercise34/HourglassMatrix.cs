using System;
using System.Text;

namespace Workshop3_de_POO.Backend.exercise34
{
    public class HourglassMatrix
    {
        private int _n;
        private int[,] _matrix = null!;

        public int N
        {
            get { return _n; }
            set { _n = ValidateN(value); }
        }

        public HourglassMatrix(int n)
        {
            N = n;
            GenerateMatrix();
        }

        // Validación estricta: N debe ser mayor a 0 y OBLIGATORIAMENTE IMPAR
        private int ValidateN(int n)
        {
            if (n <= 0) throw new ArgumentException("El orden de la matriz debe ser mayor a 0.");
            if (n % 2 == 0) throw new ArgumentException("Para el reloj de arena, el orden 'N' debe ser un número IMPAR.");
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

        public string GetHourglassString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    // Lógica matemática del reloj de arena:
                    // Triángulo superior: (i <= j) Y (i + j <= N - 1)
                    // Triángulo inferior: (i >= j) Y (i + j >= N - 1)
                    bool isUpperTriangle = (i <= j) && (i + j <= N - 1);
                    bool isLowerTriangle = (i >= j) && (i + j >= N - 1);

                    if (isUpperTriangle || isLowerTriangle)
                    {
                        sb.Append($"{_matrix[i, j],-5}");
                    }
                    else
                    {
                        sb.Append($"{"",-5}"); // Espacio en blanco
                    }
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}