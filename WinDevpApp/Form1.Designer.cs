namespace WinDevpApp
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
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            button3 = new Button();
            btnSmallest = new Button();
            btnDuplicate = new Button();
            btnMinMax = new Button();
            btnEnum = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 166);
            button1.Name = "button1";
            button1.RightToLeft = RightToLeft.No;
            button1.Size = new Size(290, 34);
            button1.TabIndex = 0;
            button1.Text = "To Find Duplicate in array";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(335, 166);
            button2.Name = "button2";
            button2.Size = new Size(280, 34);
            button2.TabIndex = 1;
            button2.Text = "Fin Min and Max from Array";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(160, 80);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(633, 80);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // button3
            // 
            button3.Location = new Point(646, 166);
            button3.Name = "button3";
            button3.Size = new Size(280, 34);
            button3.TabIndex = 4;
            button3.Text = "Average";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnSmallest
            // 
            btnSmallest.Location = new Point(932, 166);
            btnSmallest.Name = "btnSmallest";
            btnSmallest.Size = new Size(280, 34);
            btnSmallest.TabIndex = 5;
            btnSmallest.Text = "Smallest No";
            btnSmallest.UseVisualStyleBackColor = true;
            btnSmallest.Click += btnSmallest_Click;
            // 
            // btnDuplicate
            // 
            btnDuplicate.Location = new Point(30, 298);
            btnDuplicate.Name = "btnDuplicate";
            btnDuplicate.Size = new Size(112, 34);
            btnDuplicate.TabIndex = 6;
            btnDuplicate.Text = "Duplicate";
            btnDuplicate.UseVisualStyleBackColor = true;
            btnDuplicate.Click += btnDuplicate_Click;
            // 
            // btnMinMax
            // 
            btnMinMax.Location = new Point(169, 298);
            btnMinMax.Name = "btnMinMax";
            btnMinMax.Size = new Size(112, 34);
            btnMinMax.TabIndex = 7;
            btnMinMax.Text = "Min Max";
            btnMinMax.UseVisualStyleBackColor = true;
            btnMinMax.Click += btnMinMax_Click;
            // 
            // btnEnum
            // 
            btnEnum.Location = new Point(335, 298);
            btnEnum.Name = "btnEnum";
            btnEnum.Size = new Size(130, 34);
            btnEnum.TabIndex = 8;
            btnEnum.Text = "Enumerable";
            btnEnum.UseVisualStyleBackColor = true;
            btnEnum.Click += btnEnum_Click;
            // 
            // button4
            // 
            button4.Location = new Point(30, 417);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 9;
            button4.Text = "Test";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(234, 406);
            button5.Name = "button5";
            button5.Size = new Size(112, 34);
            button5.TabIndex = 10;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1607, 567);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(btnEnum);
            Controls.Add(btnMinMax);
            Controls.Add(btnDuplicate);
            Controls.Add(btnSmallest);
            Controls.Add(button3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Button button3;
        private Button btnSmallest;
        private Button btnDuplicate;
        private Button btnMinMax;
        private Button btnEnum;
        private Button button4;
        private Button button5;
    }
}
