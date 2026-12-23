using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace OP_Lub6
{
    /// <summary>
    /// Класс с реализацией игры «Магический квадрат»: нужно расставить числа от 1 до 9 так,
    /// чтобы сумма в каждой строке, столбце и диагонали была 15.
    /// </summary>
    public class MagicSquare
    {
        /// <summary>
        /// Размер игрового поля.
        /// </summary>
        private const int size = 3;
        public int Size
        {
            get { return size; }
        }
        private int[,] _field;
        private string msg;
        public string Message
        {
            get { return msg; }
        }
        public int[,] Field
        {
            get { return _field; }
            set { _field = (int[,])value.Clone(); }
        }
        private const string emptysymbol = ". ";
        private const int empty = 0;
        public static int[,] clearmatrix()
        {
            int[,] test = new int[size, size];
            return test;
        }
        
        public MagicSquare()
        {
            _field = new int[size, size];
        }

        /// <summary>
        /// Создаёт пустое игровое поле.
        /// </summary>
        /// <returns>Игровое поле.</returns>
        public int[,] fieldinit(int size)
        {
            int[,] matrix = new int[size, size];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = 0;
                }
            }
            return matrix;
        }

        public void ClearField()
        {
            for (int i = 0; i < _field.GetLength(0); i++)
            {
                for (int j = 0; j < _field.GetLength(1); j++)
                {
                    _field[i, j] = 0;
                }
            }
        }

        public bool test()
        {
            if (AllUnique(_field))
            {
                if (ismagic(_field))
                {
                    msg = "Магический квадрат собран. Вы победили!";
                    return true;

                }
                else
                {
                    msg = "Неверно";
                    return false;
                }
            }
            else
            {
                msg = "Числа повторяются.";
                return false;
            }
        }
        private bool AllUnique(int[,] matrix)
        {
            bool[] used = new bool[10];

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    int num = matrix[i, j];
                    if (used[num])
                        return false;

                    used[num] = true;
                }
            }
            return true;
        }


        /// <summary>
        /// Проверяет, является ли поле магическим квадратом.
        /// </summary>
        /// <param name="f">Игровое поле.</param>
        /// <returns><c>true</c>, если суммы всех строк, столбцов и диагоналей равны 15; иначе <c>false</c>.</returns>
        private bool ismagic(int[,] f)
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
