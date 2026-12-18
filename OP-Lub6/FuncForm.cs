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
        private int attleft = 5;
        private double correctans;
        private bool isGame = false;
        private double a1 = 90;
        private double a2 = 90;
        private double userAnswer;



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
            Inputs.InputInt(textBox1, attleft, 1, 10, 5);
            Inputs.InputDbl(textBox2, a1, -999, 999, 90);
            Inputs.InputDbl(textBox3, a2, -999, 999, 90);
            label5.Text = $"Осталось попыток: {attleft}";
            label7.Text = $"Вычислите значение функции при a = {a1}, b = {a2}";
            textBox4.Visible = true;
            correctans = GuessGame.func(a1, a2);
            isGame = true;
            textBox4.Clear();
            textBox4.Enabled = true;
            button2.Enabled = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (!isGame)
            {
                MessageBox.Show("Сначала нажмите «Начать игру»!", "Внимание");
                return;
            }
            Inputs.InputDbl(textBox4, userAnswer, -999, 999, 3000);
            if (Math.Abs(correctans - userAnswer) < 0.01)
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
                    MessageBox.Show($"Попытки закончились! Правильный ответ был: {correctans}", "Проигрыш");
                    EndGame();
                }
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void EndGame()
        {
            isGame = false;
            textBox4.Enabled = false;
            button2.Enabled = false;
        }
    }
}
