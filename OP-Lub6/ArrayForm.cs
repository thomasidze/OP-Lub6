using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OP_Lub6
{
    public partial class ArrayForm : Form
    {
        private int ArrayLen;

        public ArrayForm()
        {
            InitializeComponent();
        }

        ArrayWork test = new ArrayWork();

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            test.Create(10);
            test.arr(test.Mass);
            button2.Enabled = false;
            button3.Enabled = false;
            FillGrid(dataGridView1, "Исходный массив", test.Mass);
            button4.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Inputs.InputInt(textBox2.Text, out ArrayLen, 1, 999)){
                test.Create(ArrayLen);
                test.arr(test.Mass);
                button2.Enabled = false;
                button3.Enabled = false;
                FillGrid(dataGridView1, "Исходный массив", test.Mass);
                button4.Enabled = true;
                button7.Enabled = true;
                button8.Enabled = true;
                button1.Enabled = true;
            }
            else
            {
                MessageBox.Show(Inputs.Message, "Ошибка");
                return;
            }

        }
        private void FillGrid(DataGridView grid, string header, int[] array)
        {
            grid.SuspendLayout();
            grid.Rows.Clear();
            if (grid.Columns.Count == 0)
            {
                grid.Columns.Add("ColValue", header);
            }
            foreach (int i in array)
            {
                grid.Rows.Add((object)i);
            }
            grid.ResumeLayout();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (test.ShellMass != null)
            {
                FillGrid(dataGridView3, "Сортировка Шелла", test.ShellMass);
                label9.Text = $"Время: {test.ShellTime} мс.";
                label9.Visible = true;

            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (test.InpMass != null)
            {
                FillGrid(dataGridView2, "Сортировка вставками", test.InpMass);
                label8.Text = $"Время: {test.InpTime} мс.";
                label8.Visible = true;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (test.Mass != null)
            {
                label3.Text = $"Максимальный элемент = {test.Max}";
                label3.Visible = true;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (test.Mass != null)
            {
                label4.Text = $"Минимальный элемент = {test.Min}";
                label4.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (test.Mass != null)
            {
                label5.Text = $"Среднее арифм. = {test.Avg}";
                label5.Visible = true;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                {
                    if (row.Cells[0].Value is int value)
                    {
                        if (value == test.Max)
                        {
                            row.Cells[0].Style.BackColor = Color.Red;
                        }
                        else if (value == test.Min)
                        {
                            row.Cells[0].Style.BackColor = Color.Green;
                        }
                    }

                }
                dataGridView1.ClearSelection();
            }
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                {
                    if (row.Cells[0].Value is int value)
                    {
                        if (value == test.Max)
                        {
                            row.Cells[0].Style.BackColor = Color.Red;
                        }
                        else if (value == test.Min)
                        {
                            row.Cells[0].Style.BackColor = Color.Green;
                        }
                    }

                }
                dataGridView2.ClearSelection();
            }
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                {
                    if (row.Cells[0].Value is int value)
                    {
                        if (value == test.Max)
                        {
                            row.Cells[0].Style.BackColor = Color.Red;
                        }
                        else if (value == test.Min)
                        {
                            row.Cells[0].Style.BackColor = Color.Green;
                        }
                    }

                }
                dataGridView3.ClearSelection();
            }
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
