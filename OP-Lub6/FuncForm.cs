using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OP_Lub6
{

    public partial class FuncForm : Form
    {
        private int attleft;
        private double a1, a2;
        private bool isGame = false;
        private double userAnswer;

        GuessGame game = new GuessGame();

        public FuncForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            game.Alpha = a1;
            game.Beta = a2;
            if (game.func())
            {
                label5.Text = $"Осталось попыток: {attleft}";
                label7.Text = $"Вычислите значение функции при a = {game.Alpha}, b = {game.Beta}";
                textBox4.Visible = true;
                isGame = true;
                textBox4.Clear();
                textBox4.Enabled = true;
                button2.Enabled = true;
            }
            else
            {
                MessageBox.Show(game.Message, "Ошибка");
                return;
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Inputs.InputDbl(textBox4.Text, out userAnswer, -1000, 1000))
            {
                if (!isGame)
                {
                    MessageBox.Show("Сначала нажмите «Начать игру»!", "Внимание");
                    return;
                }
                else
                {
                    if (Math.Abs(game.Result - userAnswer) < 0.01)
                    {
                        MessageBox.Show("Поздравляем! Вы угадали правильный ответ!", "Победа");
                        EndGame();
                    }
                    else
                    {
                        attleft--;
                        label5.Text = $"Осталось попыток: {attleft}";
                        if (attleft > 0)
                        {
                            MessageBox.Show("Неверно! Попробуйте ещё раз.", "Ошибка");
                        }
                        else
                        {
                            MessageBox.Show($"Попытки закончились! Правильный ответ был: {game.Result}", "Проигрыш");
                            EndGame();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show(Inputs.Message, "Ошибка!");
                return;
            }

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void EndGame()
        {
            isGame = false;
            textBox4.Enabled = false;
            textBox4.Visible = false;
            button2.Enabled = false;
            label7.Visible = false;
            label5.Visible = false;
            button1.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (Inputs.InputInt(textBox1.Text, out attleft, 1, 10))
            {
                button3.Enabled = true;
                button5.Enabled = false;
            }
            else
            {
                MessageBox.Show(Inputs.Message, "Ошибка!");
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Inputs.InputDbl(textBox2.Text, out a1, -1000, 1000))
            {
                button4.Enabled = true;
                button3.Enabled = false;
            }
            else
            {
                MessageBox.Show(Inputs.Message, "Ошибка!");
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Inputs.InputDbl(textBox3.Text, out a2, -1000, 1000))
            {
                button1.Enabled = true;
                button4.Enabled = false;
            }
            else
            {
                MessageBox.Show(Inputs.Message, "Ошибка!");
                return;
            }
        }

        private void FuncForm_Load(object sender, EventArgs e)
        {

        }
    }
}