using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OP_Lub6
{
    public partial class GameForm : Form
    {
        /// <summary>
        /// Обозначение пустой клетки при выводе поля.
        /// </summary>
        private const string emptysymbol = ". ";
        /// <summary>
        /// Колличество попыток
        /// </summary>
        private ushort attemps;
        /// <summary>
        /// Значение пустой клетки в массиве поля.
        /// </summary>
        private const int empty = 0;
        /// <summary>
        /// Сделанные попытки
        /// </summary>
        private ushort makedatt = 0;
        private int[,] matrix = MagicSquare.fieldinit();
        public GameForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label4.Text = $"Осталось попыток: {attemps - makedatt}";
            label4.Visible = true;
            button4.Visible = true;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = 0;
                }

            }
            button1.Enabled = false;
            button2.Enabled = true;
            dataGridView1.Visible = true;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.AllowUserToAddRows = false;


            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                dataGridView1.Columns.Add($"col{j}", $"Столбец {j + 1}");
            }
            dataGridView1.Rows.Add(matrix.GetLength(0));
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = matrix[i, j];
                }

            }
            label1.Visible = true;
            button2.Visible = true;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (makedatt < attemps)
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        var cellValue = dataGridView1.Rows[i].Cells[j].Value;
                        if (cellValue != null && int.TryParse(cellValue.ToString(), out int number))
                        {
                            matrix[i, j] = number;
                        }
                        else
                        {
                            matrix[i, j] = 0;
                        }
                    }
                }
                if (MagicSquare.AllUnique(matrix))
                {


                    if (MagicSquare.ismagic(matrix))
                    {
                        button2.Enabled = false;
                        MessageBox.Show("Магический квадрат собран. Вы победили!", "Победа");
                        button1.Enabled = true;
                        makedatt = 0;
                        button4.Visible = false;
                    }
                    else
                    {
                        makedatt++;
                        MessageBox.Show($"Неверно. У вас осталось {attemps - makedatt} попыток", "Ошибка");
                    }
                }
                else
                {
                    makedatt++;
                    MessageBox.Show($"Числа повторяются. У вас осталось {attemps - makedatt} попыток", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Колличество попыток закончилось", "Ошибка");
                button2.Enabled = false;
                button1.Enabled = true;
                button4.Visible = false;
                makedatt = 0;
            }
            label4.Text = $"Осталось попыток: {attemps - makedatt}";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!ushort.TryParse(textBox1.Text, out attemps) || attemps <= 0)
            {
                MessageBox.Show("Ошибка ввода значения!", "Ошибка!");
                return;
            }
            else
            {
                button1.Enabled = true;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = 0;
                }

            }
        }
    }
}
