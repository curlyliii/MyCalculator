namespace Muyco_Calculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            textBox1 = new TextBox();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            SuspendLayout();
             
            // button1
            
            button1.Location = new Point(3, 96);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += NumberButton_Click;
             
            // button2
             
            button2.Location = new Point(103, 96);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += NumberButton_Click;
             
            // button3
            
            button3.Location = new Point(203, 98);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += NumberButton_Click;
            
            // button4
         
            button4.Location = new Point(3, 131);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 4;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += NumberButton_Click;
             
            // button5
             
            button5.Location = new Point(103, 131);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 5;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += NumberButton_Click;
             
            // button6
             
            button6.Location = new Point(203, 131);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 6;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += NumberButton_Click;
             
            // button7
             
            button7.Location = new Point(3, 166);
            button7.Name = "button7";
            button7.Size = new Size(94, 29);
            button7.TabIndex = 7;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += NumberButton_Click;
             
            // button8
             
            button8.Location = new Point(103, 166);
            button8.Name = "button8";
            button8.Size = new Size(94, 29);
            button8.TabIndex = 8;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += NumberButton_Click;
             
            // button9
             
            button9.Location = new Point(203, 166);
            button9.Name = "button9";
            button9.Size = new Size(94, 29);
            button9.TabIndex = 9;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += NumberButton_Click;
             
            // button10
             
            button10.Location = new Point(103, 201);
            button10.Name = "button10";
            button10.Size = new Size(94, 44);
            button10.TabIndex = 10;
            button10.Text = "0";
            button10.UseVisualStyleBackColor = true;
            button10.Click += NumberButton_Click;
             
            // button11
             
            button11.Location = new Point(254, 201);
            button11.Name = "button11";
            button11.Size = new Size(43, 44);
            button11.TabIndex = 11;
            button11.Text = "=";
            button11.UseVisualStyleBackColor = true;
            button11.Click += buttonEquals_Click;
             
            // button12
             
            button12.Location = new Point(3, 201);
            button12.Name = "button12";
            button12.Size = new Size(94, 44);
            button12.TabIndex = 12;
            button12.Text = "C/AC";
            button12.UseVisualStyleBackColor = true;
            button12.Click += buttonClear_Click;
             
            // textBox1
             
            textBox1.Location = new Point(2, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(297, 27);
            textBox1.TabIndex = 13;
            textBox1.TextChanged += textBox1_TextChanged;
             
            // button13
             
            button13.Location = new Point(3, 61);
            button13.Name = "button13";
            button13.Size = new Size(48, 29);
            button13.TabIndex = 14;
            button13.Text = "+";
            button13.UseVisualStyleBackColor = true;
            button13.Click += OperationButton_Click;
             
            // button14
             
            button14.Location = new Point(57, 61);
            button14.Name = "button14";
            button14.Size = new Size(48, 29);
            button14.TabIndex = 15;
            button14.Text = "-";
            button14.UseVisualStyleBackColor = true;
            button14.Click += OperationButton_Click;
             
            // button15
             
            button15.Location = new Point(111, 61);
            button15.Name = "button15";
            button15.Size = new Size(48, 29);
            button15.TabIndex = 16;
            button15.Text = "*";
            button15.UseVisualStyleBackColor = true;
            button15.Click += OperationButton_Click;
             
            // button16
             
            button16.Location = new Point(165, 61);
            button16.Name = "button16";
            button16.Size = new Size(48, 29);
            button16.TabIndex = 17;
            button16.Text = "/";
            button16.UseVisualStyleBackColor = true;
            button16.Click += OperationButton_Click;
             
            // button17
             
            button17.Location = new Point(219, 61);
            button17.Name = "button17";
            button17.Size = new Size(80, 29);
            button17.TabIndex = 18;
            button17.Text = "Fraction";
            button17.UseVisualStyleBackColor = true;
            button17.Click += buttonFraction_Click;
             
            // button18
             
            button18.Location = new Point(207, 201);
            button18.Name = "button18";
            button18.Size = new Size(43, 44);
            button18.TabIndex = 19;
            button18.Text = ".";
            button18.UseVisualStyleBackColor = true;
            button18.Click += NumberButton_Click;
             
            // Form1
             
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(310, 250);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(textBox1);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Muyco Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private TextBox textBox1;
    }
}
