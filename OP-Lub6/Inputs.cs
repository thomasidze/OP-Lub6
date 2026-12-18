using System;
using System.Collections.Generic;
using System.Text;

namespace OP_Lub6
{
    static class Inputs
    {
        static public void InputInt(TextBox from, int to, int min, int max, int standart)
        {
            if (!int.TryParse(from.Text, out to))
            {
                MessageBox.Show($"Вы ввели не число! Будет присвоено стандартное значение {standart}", "Ошибка!");
                return;
            }
            else if (to < min)
            {
                MessageBox.Show($"Число меньше {min}. Будет присвоено стандартное значение {standart}", "Ошибка!");
                return;
            }
            else if (to > max)
            {
                MessageBox.Show($"Число больше {max}. Будет присвоено стандартное значение {standart}", "Ошибка!");
                return;
            }
        }

        static public void InputDbl(TextBox from, double to, double min, double max, double standart)
        {
            if (!double.TryParse(from.Text, out to))
            {
                MessageBox.Show($"Вы ввели не число! Будет присвоено стандартное значение {standart}", "Ошибка!");
                return;
            }
            else if (to < min)
            {
                MessageBox.Show($"Число меньше {min}. Будет присвоено стандартное значение {standart}", "Ошибка!");
                return;
            }
            else if (to > max)
            {
                MessageBox.Show($"Число больше {max}. Будет присвоено стандартное значение {standart}", "Ошибка!");
                return;
            }
        }
    }
}
