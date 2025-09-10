using System.Windows.Forms;
using System.Xml.Linq;

namespace CalculatorVillarazo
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
            label1 = new Label();
            textBox2 = new TextBox();
            button3 = new Button();
            textBox3 = new TextBox();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 27);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.Black;
            textBox2.Location = new Point(12, 63);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(326, 61);
            textBox2.TabIndex = 3;
            textBox2.TextAlign = HorizontalAlignment.Right;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaptionText;
            button3.BackgroundImageLayout = ImageLayout.None;
            button3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ActiveBorder;
            button3.Location = new Point(12, 130);
            button3.Name = "button3";
            button3.Size = new Size(160, 66);
            button3.TabIndex = 6;
            button3.Text = "C";
            button3.UseVisualStyleBackColor = false;
            button3.Click += Clear_Click;
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ButtonFace;
            textBox3.Enabled = false;
            textBox3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(12, 12);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(326, 51);
            textBox3.TabIndex = 18;
            textBox3.TextAlign = HorizontalAlignment.Right;
            // 
            // button4
            // 
            button4.BackColor = Color.DodgerBlue;
            button4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            button4.ForeColor = SystemColors.ButtonFace;
            button4.Location = new Point(261, 130);
            button4.Name = "button4";
            button4.Size = new Size(77, 66);
            button4.TabIndex = 21;
            button4.Text = "÷";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.DodgerBlue;
            button5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            button5.ForeColor = SystemColors.ButtonFace;
            button5.Location = new Point(261, 202);
            button5.Name = "button5";
            button5.Size = new Size(77, 66);
            button5.TabIndex = 25;
            button5.Text = "x";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(64, 64, 64);
            button6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = SystemColors.ControlLightLight;
            button6.Location = new Point(178, 202);
            button6.Name = "button6";
            button6.Size = new Size(77, 66);
            button6.TabIndex = 24;
            button6.Text = "9";
            button6.UseVisualStyleBackColor = false;
            button6.Click += Number9_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(64, 64, 64);
            button7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.ForeColor = SystemColors.ControlLightLight;
            button7.Location = new Point(95, 202);
            button7.Name = "button7";
            button7.Size = new Size(77, 66);
            button7.TabIndex = 23;
            button7.Text = "8";
            button7.UseVisualStyleBackColor = false;
            button7.Click += Number8_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(64, 64, 64);
            button8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button8.ForeColor = SystemColors.ControlLightLight;
            button8.Location = new Point(12, 202);
            button8.Name = "button8";
            button8.Size = new Size(77, 66);
            button8.TabIndex = 22;
            button8.Text = "7";
            button8.UseVisualStyleBackColor = false;
            button8.Click += Number7_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.DodgerBlue;
            button9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            button9.ForeColor = SystemColors.ButtonFace;
            button9.Location = new Point(261, 274);
            button9.Name = "button9";
            button9.Size = new Size(77, 66);
            button9.TabIndex = 29;
            button9.Text = "-";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(64, 64, 64);
            button10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button10.ForeColor = SystemColors.ControlLightLight;
            button10.Location = new Point(178, 274);
            button10.Name = "button10";
            button10.Size = new Size(77, 66);
            button10.TabIndex = 28;
            button10.Text = "6";
            button10.UseVisualStyleBackColor = false;
            button10.Click += Number6_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.FromArgb(64, 64, 64);
            button11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button11.ForeColor = SystemColors.ControlLightLight;
            button11.Location = new Point(95, 274);
            button11.Name = "button11";
            button11.Size = new Size(77, 66);
            button11.TabIndex = 27;
            button11.Text = "5";
            button11.UseVisualStyleBackColor = false;
            button11.Click += Number5_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.FromArgb(64, 64, 64);
            button12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button12.ForeColor = SystemColors.ControlLightLight;
            button12.Location = new Point(12, 274);
            button12.Name = "button12";
            button12.Size = new Size(77, 66);
            button12.TabIndex = 26;
            button12.Text = "4";
            button12.UseVisualStyleBackColor = false;
            button12.Click += Number4_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.DodgerBlue;
            button13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            button13.ForeColor = SystemColors.ButtonFace;
            button13.Location = new Point(261, 346);
            button13.Name = "button13";
            button13.Size = new Size(77, 66);
            button13.TabIndex = 33;
            button13.Text = "+";
            button13.UseVisualStyleBackColor = false;
            button13.Click += button13_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.FromArgb(64, 64, 64);
            button14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button14.ForeColor = SystemColors.ControlLightLight;
            button14.Location = new Point(178, 346);
            button14.Name = "button14";
            button14.Size = new Size(77, 66);
            button14.TabIndex = 32;
            button14.Text = "3";
            button14.UseVisualStyleBackColor = false;
            button14.Click += Number3_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.FromArgb(64, 64, 64);
            button15.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button15.ForeColor = SystemColors.ControlLightLight;
            button15.Location = new Point(95, 346);
            button15.Name = "button15";
            button15.Size = new Size(77, 66);
            button15.TabIndex = 31;
            button15.Text = "2";
            button15.UseVisualStyleBackColor = false;
            button15.Click += Number2_Click;
            // 
            // button16
            // 
            button16.BackColor = Color.FromArgb(64, 64, 64);
            button16.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button16.ForeColor = SystemColors.ControlLightLight;
            button16.Location = new Point(12, 346);
            button16.Name = "button16";
            button16.Size = new Size(77, 66);
            button16.TabIndex = 30;
            button16.Text = "1";
            button16.UseVisualStyleBackColor = false;
            button16.Click += Number1_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.DodgerBlue;
            button17.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            button17.ForeColor = SystemColors.ButtonFace;
            button17.Location = new Point(178, 418);
            button17.Name = "button17";
            button17.Size = new Size(160, 66);
            button17.TabIndex = 37;
            button17.Text = "=";
            button17.UseVisualStyleBackColor = false;
            button17.Click += Equals_Click;
            // 
            // button18
            // 
            button18.BackColor = SystemColors.ActiveCaptionText;
            button18.BackgroundImageLayout = ImageLayout.None;
            button18.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button18.ForeColor = SystemColors.ActiveBorder;
            button18.Location = new Point(178, 130);
            button18.Name = "button18";
            button18.Size = new Size(77, 66);
            button18.TabIndex = 36;
            button18.Text = "⌫";
            button18.UseVisualStyleBackColor = false;
            button18.Click += Backspace_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.FromArgb(64, 64, 64);
            button19.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button19.ForeColor = SystemColors.ControlLightLight;
            button19.Location = new Point(95, 418);
            button19.Name = "button19";
            button19.Size = new Size(77, 66);
            button19.TabIndex = 35;
            button19.Text = "0";
            button19.UseVisualStyleBackColor = false;
            button19.Click += Number0_Click;
            // 
            // button20
            // 
            button20.BackColor = Color.FromArgb(64, 64, 64);
            button20.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button20.ForeColor = SystemColors.ControlLightLight;
            button20.Location = new Point(12, 418);
            button20.Name = "button20";
            button20.Size = new Size(77, 66);
            button20.TabIndex = 34;
            button20.Text = ".";
            button20.UseVisualStyleBackColor = false;
            button20.Click += Dot_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(350, 503);
            Controls.Add(button17);
            Controls.Add(button18);
            Controls.Add(button19);
            Controls.Add(button20);
            Controls.Add(button13);
            Controls.Add(button14);
            Controls.Add(button15);
            Controls.Add(button16);
            Controls.Add(button9);
            Controls.Add(button10);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button4);
            Controls.Add(textBox3);
            Controls.Add(button3);
            Controls.Add(textBox2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox textBox2;
        private Button button3;
        private TextBox textBox3;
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
        private Button button19;
        private Button button20;
    }
}
