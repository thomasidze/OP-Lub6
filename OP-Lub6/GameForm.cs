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
        public GameForm()
        {
            InitializeComponent();
        }
        MagicSquare test = new MagicSquare();
        private void Show(int[,] matrix, DataGridView field)
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.AllowUserToAddRows = false;
            for (int j = 0; j < 3; j++)
            {
                field.Columns.Add($"col{j}", $"Столбец {j + 1}");
            }
            field.Rows.Add(matrix.GetLength(0));
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    field.Rows[i].Cells[j].Value = matrix[i, j];
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            test.Field = test.fieldinit(test.Size);
            button4.Visible = true;
            button1.Enabled = false;
            button2.Enabled = true;
            dataGridView1.Visible = true;
            Show(test.Field, dataGridView1);
            label1.Visible = true;
            button2.Visible = true;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Validate();
            dataGridView1.EndEdit();
            ushort a = 0;
            int[,] test1 = MagicSquare.clearmatrix();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    object cellValue = dataGridView1.Rows[i].Cells[j].Value;
                    string teststring = cellValue?.ToString();
                    if (Inputs.InputInt(teststring, out test1[i, j], 1, 9))
                    {
                        a++;
                    }
                    else
                    {
                        MessageBox.Show(Inputs.Message + $". Строка: {i+1}. Столбец: {j+1}", "Ошибка!");
                        return;
                    }
                }
            }
            if (a == 9)
            {
                test.Field = test1;
                if (test.test())
                {
                    button2.Enabled = false;
                    button1.Enabled = true;
                    button4.Visible = false;
                    MessageBox.Show(test.Message, "Победа!");
                }
                else
                {
                    MessageBox.Show(test.Message, "Ошибка");
                    return;
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }



        private void button4_Click(object sender, EventArgs e)
        {
            test.ClearField();
            Show(test.Field, dataGridView1);
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
