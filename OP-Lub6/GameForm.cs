using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace OP_Lub6
{
    public partial class GameForm : Form
    {
        /// <summary>
        /// Обозначение пустой клетки при выводе поля.
        /// </summary>
        private const string emptysymbol = ". ";
        /// <summary>
        /// Значение пустой клетки в массиве поля.
        /// </summary>
        private const int empty = 0;
        private int[,] matrix = MagicSquare.fieldinit();
        public GameForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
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
            if (MagicSquare.ismagic(matrix))
            {
                button2.Enabled = false;
                MessageBox.Show("Магический квадрат собран. Вы победили!", "Победа");
                button1.Enabled = true;
            }
        }
    }
}
