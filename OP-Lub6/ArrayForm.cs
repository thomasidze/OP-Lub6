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
        private int ArrayLen = 10;
        private int MaxValue;
        private int MinValue;
        private bool shellbutton = false;

        private double AverageValue;
        private int[] mass;
        private int[] mass2;
        private int[] mass3;
        private double shelltimer;
        private double inptimer;



        public ArrayForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button3.Enabled = false;
            mass = ArrayWork.array(ArrayLen);
            FillGrid(dataGridView1, "Исходный массив", mass);
            button4.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Inputs.InputInt(textBox2, ArrayLen, 1, 999,10);
            button2.Enabled = false;
            button3.Enabled = false;
            mass = ArrayWork.array(ArrayLen);
            Random rnd = new Random();
            FillGrid(dataGridView1, "Исходный массив", mass);
            button4.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button1.Enabled = true;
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
            mass3 = ArrayWork.copyarr(mass);
            Stopwatch btimer = Stopwatch.StartNew();
            ArrayWork.shellsort(mass3);
            btimer.Stop();
            shelltimer = btimer.Elapsed.TotalMilliseconds;
            if (mass3 != null)
            {
                FillGrid(dataGridView3, "Сортировка Шелла", mass3);
                label9.Text = $"Время: {shelltimer} мс.";
                label9.Visible = true;

            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            mass2 = ArrayWork.copyarr(mass);
            Stopwatch atimer = Stopwatch.StartNew();
            ArrayWork.inpsort(mass2);
            atimer.Stop();
            inptimer = atimer.Elapsed.TotalMilliseconds;
            if (mass2 != null)
            {
                FillGrid(dataGridView2, "Сортировка вставками", mass2);
                label8.Text = $"Время: {inptimer} мс.";
                label8.Visible = true;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (mass != null)
            {
                MaxValue = ArrayWork.maxinarr(mass);
                label3.Text = $"Максимальный элемент = {MaxValue}";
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
            if (mass != null)
            {
                MinValue = ArrayWork.mininarr(mass);
                label4.Text = $"Минимальный элемент = {MinValue}";
                label4.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (mass != null)
            {
                AverageValue = ArrayWork.avginarr(mass);
                label5.Text = $"Среднее арифм. = {AverageValue}";
                label5.Visible = true;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            MinValue = ArrayWork.mininarr(mass);
            MaxValue = ArrayWork.maxinarr(mass);
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                {
                    if (row.Cells[0].Value is int value)
                    {
                        if (value == MaxValue)
                        {
                            row.Cells[0].Style.BackColor = Color.Red;
                        }
                        else if (value == MinValue)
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
                        if (value == MaxValue)
                        {
                            row.Cells[0].Style.BackColor = Color.Red;
                        }
                        else if (value == MinValue)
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
                        if (value == MaxValue)
                        {
                            row.Cells[0].Style.BackColor = Color.Red;
                        }
                        else if (value == MinValue)
                        {
                            row.Cells[0].Style.BackColor = Color.Green;
                        }
                    }

                }
                dataGridView3.ClearSelection();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < mass.Length; i++)
            {
                var cellValue = dataGridView1.Rows[i].Cells[0].Value;
                int.TryParse(cellValue?.ToString(), out mass[i]);
            }
            FillGrid(dataGridView1, "Исходный массив", mass);
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
