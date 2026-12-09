using System;
using System.Collections.Generic;
using System.Text;

namespace OP_Lub6
{
    /// <summary>
    /// Статический класс с методами для игры «Отгадай ответ» значения функции
    /// f = Sqrt((sin^2 a + cos^3 b) / (sin^3 a - cos^2 b)).
    /// </summary>
    public static class GuessGame
    {
        /// <summary>
        /// Вычисляет значение функции f = Sqrt((sin^2 a + cos^3 b) / (sin^3 a - cos^2 b)).
        /// </summary>
        /// <param name="a1">Угол a в градусах.</param>
        /// <param name="a2">Угол b в градусах.</param>
        /// <returns>Значение функции, округлённое до 2 знаков, или 0, если функцию нельзя вычислить.</returns>
        public static double func(double a1, double a2)
        {
            double rada = a1 * (Math.PI / 180);
            double radb = a2 * (Math.PI / 180);
            double sina = Math.Sin(rada);
            double cosb = Math.Cos(radb);
            double result;
            double verh = (Math.Pow(sina, 2)) + (Math.Pow(cosb, 3));
            double niz = (Math.Pow(sina, 3)) - (Math.Pow(cosb, 2));
            if (niz != 0)
            {
                if (verh / niz < 0)
                {
                    Console.WriteLine("Число под корнем не положительно."); return 0;
                }
                else
                {
                    result = Math.Sqrt(verh / niz);
                }
            }
            else
            {
                Console.WriteLine("Знаменатель равен нулю!"); return 0;
            }
            return Math.Round(result, 2);
        }
    }
}
