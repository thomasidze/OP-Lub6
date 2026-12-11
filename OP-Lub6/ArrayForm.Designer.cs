namespace OP_Lub6
{
    partial class ArrayForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox2 = new TextBox();
            label2 = new Label();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            button4 = new Button();
            dataGridView2 = new DataGridView();
            dataGridView3 = new DataGridView();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            label5 = new Label();
            label8 = new Label();
            label9 = new Label();
            button9 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 27);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 0;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 1;
            label2.Text = "Введите длину:";
            label2.Click += label2_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 56);
            button2.Name = "button2";
            button2.Size = new Size(121, 48);
            button2.TabIndex = 2;
            button2.Text = "Создать массив с указанной длиной";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(12, 125);
            button3.Name = "button3";
            button3.Size = new Size(121, 55);
            button3.TabIndex = 3;
            button3.Text = "Создать массив со стандартной длиной (10)";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlDark;
            label1.Location = new Point(57, 107);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 4;
            label1.Text = "или";
            label1.Click += label1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(152, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(127, 370);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button4
            // 
            button4.Enabled = false;
            button4.Location = new Point(686, 27);
            button4.Name = "button4";
            button4.Size = new Size(123, 55);
            button4.TabIndex = 6;
            button4.Text = "Выделить цветом min (green) и max (red)";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(300, 27);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(127, 370);
            dataGridView2.TabIndex = 7;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(452, 27);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.Size = new Size(127, 370);
            dataGridView3.TabIndex = 8;
            dataGridView3.CellContentClick += dataGridView3_CellContentClick;
            // 
            // button5
            // 
            button5.Location = new Point(12, 239);
            button5.Name = "button5";
            button5.Size = new Size(92, 47);
            button5.TabIndex = 9;
            button5.Text = "Сортировка Шелла";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(12, 186);
            button6.Name = "button6";
            button6.Size = new Size(92, 47);
            button6.TabIndex = 10;
            button6.Text = "Сортировка вставками";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Enabled = false;
            button7.Location = new Point(585, 27);
            button7.Name = "button7";
            button7.Size = new Size(90, 44);
            button7.TabIndex = 11;
            button7.Text = "Найти макс. элемент";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Enabled = false;
            button8.Location = new Point(585, 78);
            button8.Name = "button8";
            button8.Size = new Size(90, 44);
            button8.TabIndex = 12;
            button8.Text = "Найти мин. элемент";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Indigo;
            label3.Location = new Point(585, 125);
            label3.Name = "label3";
            label3.Size = new Size(201, 21);
            label3.TabIndex = 13;
            label3.Text = "Максимальный элемент = ";
            label3.Visible = false;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Indigo;
            label4.Location = new Point(585, 159);
            label4.Name = "label4";
            label4.Size = new Size(196, 21);
            label4.TabIndex = 14;
            label4.Text = "Минимальный элемент = ";
            label4.Visible = false;
            label4.Click += label4_Click;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(686, 89);
            button1.Name = "button1";
            button1.Size = new Size(123, 33);
            button1.TabIndex = 15;
            button1.Text = "Ср. арифм.";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Indigo;
            label5.Location = new Point(585, 189);
            label5.Name = "label5";
            label5.Size = new Size(145, 21);
            label5.TabIndex = 16;
            label5.Text = "Среднее арифм. = ";
            label5.Visible = false;
            label5.Click += label5_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(300, 9);
            label8.Name = "label8";
            label8.Size = new Size(38, 15);
            label8.TabIndex = 19;
            label8.Text = "label8";
            label8.Visible = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(452, 9);
            label9.Name = "label9";
            label9.Size = new Size(38, 15);
            label9.TabIndex = 20;
            label9.Text = "label9";
            label9.Visible = false;
            // 
            // button9
            // 
            button9.Location = new Point(688, 355);
            button9.Name = "button9";
            button9.Size = new Size(121, 42);
            button9.TabIndex = 21;
            button9.Text = "Зафиксировать изменения из 1 столбца";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // ArrayForm
            // 
            ClientSize = new Size(821, 422);
            Controls.Add(button9);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(dataGridView3);
            Controls.Add(dataGridView2);
            Controls.Add(button4);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Name = "ArrayForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button button1;
        private TextBox textBox2;
        private Label label2;
        private Button button2;
        private Button button3;
        private DataGridView dataGridView1;
        private Button button4;
        private DataGridView dataGridView2;
        private DataGridView dataGridView3;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label label9;
        private Button button9;
    }
}