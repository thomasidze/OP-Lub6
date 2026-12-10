using System;
using System.Collections.Generic;
using System.Text;

namespace OP_Lub6
{
    /// <summary>
    /// Класс с реализацией игры «Магический квадрат»: нужно расставить числа от 1 до 9 так,
    /// чтобы сумма в каждой строке, столбце и диагонали была 15.
    /// </summary>
    static public class MagicSquare
    {
        /// <summary>
        /// Размер игрового поля.
        /// </summary>
        private const int size = 3;

        /// <summary>
        /// Создаёт пустое игровое поле.
        /// </summary>
        /// <returns>Игровое поле.</returns>
        static public int[,] fieldinit()
        {
            int[,] field = new int[size, size];
            return field;
        }
        static public bool AllUnique(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int total = rows * cols;

            for (int i = 0; i < total; i++)
            {
                int val1 = matrix[i / cols, i % cols];
                for (int j = i + 1; j < total; j++)
                {
                    int val2 = matrix[j / cols, j % cols];
                    if (val1 == val2) return false;
                }
            }
            return true;
        }


        /// <summary>
        /// Проверяет, является ли поле магическим квадратом.
        /// </summary>
        /// <param name="f">Игровое поле.</param>
        /// <returns><c>true</c>, если суммы всех строк, столбцов и диагоналей равны 15; иначе <c>false</c>.</returns>
        static public bool ismagic(int[,] f)
        {
                int n = f.GetLength(0);
                int target = 15;
                int diag1 = 0;
                int diag2 = 0;
                for (int i = 0; i < n; i++)
                {
                    int str = 0;
                    int stb = 0;
                    for (int j = 0; j < n; j++)
                    {
                        str += f[i, j];
                        stb += f[j, i];
                    }
                    if (str != target || stb != target)
                    {
                        return false;
                    }
                    diag1 += f[i, i];
                    diag2 += f[i, n - 1 - i];
                }
                if (diag1 != target || diag2 != target)
                {
                    return false;
                }
                return true;
            
        }
    }
}
