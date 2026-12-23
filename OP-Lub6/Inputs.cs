using System;
using System.Collections.Generic;
using System.Text;

namespace OP_Lub6
{
    static class Inputs
    {

        private static string msg = "";
        public static string Message { get { return msg;} }
        static public bool InputInt(string from, out int to, int min, int max)
        {
            if (!int.TryParse(from, out to))
            {
                msg = "Вы ввели не число!";
                return false;
            }
            else if (to < min)
            {
                msg = $"Число меньше {min}";
                return false;
            }
            else if (to > max)
            {
                msg = $"Число больше {max}";
                return false;
            }
            return true;
        }

        static public bool InputDbl(string from, out double to, double min, double max)
        {
            if (!double.TryParse(from, out to))
            {
                msg = "Вы ввели не число!";
                return false;
            }
            else if (to < min)
            {
                msg = $"Число меньше {min}";
                return false;
            }
            else if (to > max)
            {
                msg = $"Число больше {max}";
                return false;
            }
            return true;
        }
    }
}
