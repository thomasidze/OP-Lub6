using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace OP_Lub6
{
    /// <summary>
    /// Класс для работы с массивом: заполнение, вывод и сортировка (методом Шелла и вставками).
    /// </summary>
    public class ArrayWork
    {
        private double shelltime;
        public double ShellTime
        {
            get { return shelltime; }
        }
        private double inptime;
        public double InpTime
        {
            get { return inptime; }
        }

        private int max;
        public int Max
        {
            get { return max; }
        }
        private int min;
        public int Min
        {
            get { return min; }
        }
        private double avg;
        public double Avg
        {
            get { return avg; }
        }
        private int[] mass;
        public int[] Mass
        {
            get {  return mass; }
        }

        private int[] inpmass;
        public int[] InpMass
        {
            get { return inpmass; }
        }
        private int[] shellmass;
        public int[] ShellMass
        {
            get { return shellmass; }
        }


        public void Create(int len)
        {
            mass = arrinit(len);
        }

        /// <summary>
        /// Создаёт массив заданной длины и заполняет его случайными числами от -100 до 100.
        /// </summary>
        /// <param name="arrlen">Длина массива.</param>
        /// <returns>Заполненный массив.</returns>
        private int[] arrinit(int arrlen)
        {
            int[] mass = new int[arrlen];
            Random rnd = new Random();
            for (int i = 0; i < arrlen; i++)
            {
                mass[i] = rnd.Next(-1000, 1000);
            }
            return mass;
        }



        private int maxinarr(int[] mass)
        {
            int maxvalue = mass[0];
            for (int i = 0; i < mass.Length; i++)
            {
                if (mass[i] > maxvalue)
                {
                    maxvalue = mass[i];
                }
            }
            return maxvalue;
        }

        private int mininarr(int[] mass)
        {
            int minvalue = mass[0];
            for (int i = 0; i < mass.Length; i++)
            {
                if (mass[i] < minvalue)
                {
                    minvalue = mass[i];
                }
            }
            return minvalue;
        }

        private double avginarr(int[] mass)
        {
            double avg = 0;
            int sum = 0;
            for (int i = 0; i < mass.Length; i++)
            {
                sum = sum + mass[i];
            }
            avg = (double)sum / mass.Length;
            return avg;
        }

        /// <summary>
        /// Создаёт копию массива.
        /// </summary>
        /// <param name="mass">Исходный массив.</param>
        /// <returns>Копия массива.</returns>
        private int[] copyarr(int[] mass)
        {
            int[] copyarr = new int[mass.Length];
            for (int i = 0; i < mass.Length; i++)
            {
                copyarr[i] = mass[i];
            }
            return copyarr;
        }

        /// <summary>
        /// Сортирует массив методом Шелла.
        /// </summary>
        /// <param name="arr">Массив для сортировки.</param>
        private void shellsort(int[] arr)
        {
            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap = gap / 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j = j - gap)
                    {
                        arr[j] = arr[j - gap];
                    }
                    arr[j] = temp;
                }
            }
        }

        /// <summary>
        /// Сортирует массив методом вставок.
        /// </summary>
        /// <param name="arr">Массив для сортировки.</param>
        private void inpsort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        public void arr(int[] mass)
        {
            shellmass = copyarr(mass);
            inpmass = copyarr(mass);
            Stopwatch shelltimer = Stopwatch.StartNew();
            shellsort(shellmass);
            shelltimer.Stop();
            shelltime = shelltimer.Elapsed.TotalMilliseconds;
            Stopwatch inptimer = Stopwatch.StartNew();
            inpsort(inpmass);
            inptimer.Stop();
            inptime = inptimer.Elapsed.TotalMilliseconds;
            max = maxinarr(mass);
            min = mininarr(mass);
            avg = avginarr(mass);
        }

        internal static class Program
        {
            /// <summary>
            ///  The main entry point for the application.
            /// </summary>
            [STAThread]

            static void Main()
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Application.Run(new Form1());
            }
        }
    }
}
