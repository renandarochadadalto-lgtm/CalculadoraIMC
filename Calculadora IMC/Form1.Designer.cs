namespace Calculadora_IMC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            lblSituacao = new Label();
            label8 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            txtIMC = new TextBox();
            txtAltura = new TextBox();
            txtPeso = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            btnIMC = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button1 = new Button();
            button3 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblSituacao);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtIMC);
            panel1.Controls.Add(txtAltura);
            panel1.Controls.Add(txtPeso);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(335, 194);
            panel1.TabIndex = 0;
            // 
            // lblSituacao
            // 
            lblSituacao.AutoSize = true;
            lblSituacao.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSituacao.ForeColor = Color.DimGray;
            lblSituacao.Location = new Point(127, 166);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.Size = new Size(20, 18);
            lblSituacao.TabIndex = 13;
            lblSituacao.Text = "..";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(8, 162);
            label8.Name = "label8";
            label8.Size = new Size(104, 23);
            label8.TabIndex = 12;
            label8.Text = "Situação";
            label8.Click += label8_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(45, 89);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 35);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.balance;
            pictureBox1.Location = new Point(45, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 33);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(227, 100);
            label7.Name = "label7";
            label7.Size = new Size(24, 18);
            label7.TabIndex = 9;
            label7.Text = "m";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(227, 61);
            label6.Name = "label6";
            label6.Size = new Size(30, 18);
            label6.TabIndex = 8;
            label6.Text = "Kg";
            // 
            // txtIMC
            // 
            txtIMC.Location = new Point(153, 132);
            txtIMC.Name = "txtIMC";
            txtIMC.Size = new Size(68, 23);
            txtIMC.TabIndex = 7;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(153, 95);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(68, 23);
            txtAltura.TabIndex = 6;
            txtAltura.TextChanged += textBox2_TextChanged;
            txtAltura.Enter += txtAltura_Enter;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(153, 56);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(68, 23);
            txtPeso.TabIndex = 5;
            txtPeso.Enter += txtPeso_Enter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(86, 132);
            label5.Name = "label5";
            label5.Size = new Size(43, 18);
            label5.TabIndex = 4;
            label5.Text = "IMC";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(86, 95);
            label4.Name = "label4";
            label4.Size = new Size(61, 18);
            label4.TabIndex = 3;
            label4.Text = "Altura";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(86, 61);
            label3.Name = "label3";
            label3.Size = new Size(50, 18);
            label3.TabIndex = 2;
            label3.Text = "Peso";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(72, 31);
            label2.Name = "label2";
            label2.Size = new Size(194, 16);
            label2.TabIndex = 1;
            label2.Text = "Informe seu Peso e Altura";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(72, 6);
            label1.Name = "label1";
            label1.Size = new Size(185, 25);
            label1.TabIndex = 0;
            label1.Text = "Cálculo de IMC";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(btnIMC);
            panel2.Controls.Add(button10);
            panel2.Controls.Add(button11);
            panel2.Controls.Add(button12);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(button9);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Location = new Point(4, 203);
            panel2.Name = "panel2";
            panel2.Size = new Size(335, 306);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btnIMC
            // 
            btnIMC.BackColor = Color.Gold;
            btnIMC.FlatStyle = FlatStyle.Flat;
            btnIMC.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIMC.Location = new Point(17, 235);
            btnIMC.Name = "btnIMC";
            btnIMC.Size = new Size(299, 55);
            btnIMC.TabIndex = 13;
            btnIMC.Text = "Calcular Índice de Massa Corporal";
            btnIMC.UseVisualStyleBackColor = false;
            btnIMC.Click += button13_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.Gold;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button10.Location = new Point(17, 173);
            button10.Name = "button10";
            button10.Size = new Size(95, 46);
            button10.TabIndex = 12;
            button10.Text = ",";
            button10.UseVisualStyleBackColor = false;
            button10.Click += AddComma;
            // 
            // button11
            // 
            button11.BackColor = Color.Gold;
            button11.FlatStyle = FlatStyle.Flat;
            button11.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button11.Location = new Point(221, 173);
            button11.Name = "button11";
            button11.Size = new Size(95, 46);
            button11.TabIndex = 11;
            button11.Text = "Del";
            button11.UseVisualStyleBackColor = false;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.Gold;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button12.Location = new Point(120, 173);
            button12.Name = "button12";
            button12.Size = new Size(95, 46);
            button12.TabIndex = 10;
            button12.Text = "0";
            button12.UseVisualStyleBackColor = false;
            button12.Click += AddNumber;
            // 
            // button7
            // 
            button7.BackColor = Color.Gold;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(17, 121);
            button7.Name = "button7";
            button7.Size = new Size(95, 46);
            button7.TabIndex = 9;
            button7.Text = "1";
            button7.UseVisualStyleBackColor = false;
            button7.Click += AddNumber;
            // 
            // button8
            // 
            button8.BackColor = Color.Gold;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button8.Location = new Point(221, 121);
            button8.Name = "button8";
            button8.Size = new Size(95, 46);
            button8.TabIndex = 8;
            button8.Text = "3";
            button8.UseVisualStyleBackColor = false;
            button8.Click += AddNumber;
            // 
            // button9
            // 
            button9.BackColor = Color.Gold;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button9.Location = new Point(120, 121);
            button9.Name = "button9";
            button9.Size = new Size(95, 46);
            button9.TabIndex = 7;
            button9.Text = "2";
            button9.UseVisualStyleBackColor = false;
            button9.Click += AddNumber;
            // 
            // button4
            // 
            button4.BackColor = Color.Gold;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(17, 69);
            button4.Name = "button4";
            button4.Size = new Size(95, 46);
            button4.TabIndex = 6;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = false;
            button4.Click += AddNumber;
            // 
            // button5
            // 
            button5.BackColor = Color.Gold;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(221, 69);
            button5.Name = "button5";
            button5.Size = new Size(95, 46);
            button5.TabIndex = 5;
            button5.Text = "6";
            button5.UseVisualStyleBackColor = false;
            button5.Click += AddNumber;
            // 
            // button6
            // 
            button6.BackColor = Color.Gold;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.Location = new Point(120, 69);
            button6.Name = "button6";
            button6.Size = new Size(95, 46);
            button6.TabIndex = 4;
            button6.Text = "5";
            button6.UseVisualStyleBackColor = false;
            button6.Click += AddNumber;
            // 
            // button1
            // 
            button1.BackColor = Color.Gold;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(17, 17);
            button1.Name = "button1";
            button1.Size = new Size(95, 46);
            button1.TabIndex = 3;
            button1.Text = "7";
            button1.UseVisualStyleBackColor = false;
            button1.Click += AddNumber;
            // 
            // button3
            // 
            button3.BackColor = Color.Gold;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(221, 17);
            button3.Name = "button3";
            button3.Size = new Size(95, 46);
            button3.TabIndex = 2;
            button3.Text = "9";
            button3.UseVisualStyleBackColor = false;
            button3.Click += AddNumber;
            // 
            // button2
            // 
            button2.BackColor = Color.Gold;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(120, 17);
            button2.Name = "button2";
            button2.Size = new Size(95, 46);
            button2.TabIndex = 1;
            button2.Text = "8";
            button2.UseVisualStyleBackColor = false;
            button2.Click += AddNumber;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gold;
            ClientSize = new Size(344, 521);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label3;
        private TextBox txtIMC;
        private TextBox txtAltura;
        private TextBox txtPeso;
        private Label label5;
        private Label label7;
        private Label label6;
        private Label label8;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button btnIMC;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button1;
        private Button button3;
        private Button button2;
        private Label lblSituacao;
    }
}
