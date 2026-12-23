using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace OP_Lub6
{
    /// <summary>
    /// Статический класс с методами для игры «Отгадай ответ» значения функции
    /// f = Sqrt((sin^2 a + cos^3 b) / (sin^3 a - cos^2 b)).
    /// </summary>
    public class GuessGame
    {
        private double alpha;
        public double Alpha
        {
            get { return alpha; }
            set {  alpha = value; }
        }
        private double beta;
        public double Beta
        {
            get { return  beta; }
            set { beta = value; }
        }

        private double result;
        public double Result
        {
            get { return result; }
        }
        private string msg;
        public string Message
        {
            get { return  msg; }
        }

        public bool func()
        {
            double rada = alpha * (Math.PI / 180);
            double radb = beta * (Math.PI / 180);
            double sina = Math.Sin(rada);
            double cosb = Math.Cos(radb);
            double verh = (Math.Pow(sina, 2)) + (Math.Pow(cosb, 3));
            double niz = (Math.Pow(sina, 3)) - (Math.Pow(cosb, 2));
            if (niz != 0)
            {
                if (verh / niz < 0)
                {
                    msg = "Число под корнем не положительно.";
                    return false;
                }
                else
                {
                    result = Math.Sqrt(verh / niz);
                    return true;
                }
            }
            else
            {
                msg = "Знаменатель равен нулю!";
                return false;
            }
        }
    }
}
