namespace CreateCalc
{
    partial class Application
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
            resultBox = new TextBox();
            numBtn7 = new Button();
            numBtn9 = new Button();
            numBtn8 = new Button();
            addBtn = new Button();
            subBtn = new Button();
            numBtn5 = new Button();
            numBtn6 = new Button();
            numBtn4 = new Button();
            mulBtn = new Button();
            numBtn2 = new Button();
            numBtn3 = new Button();
            numBtn1 = new Button();
            divBtn = new Button();
            rightParaBtn = new Button();
            numBtn0 = new Button();
            leftParaBtn = new Button();
            evalBtn = new Button();
            decBtn = new Button();
            clearEntryBtn = new Button();
            SuspendLayout();
            // 
            // resultBox
            // 
            resultBox.Enabled = false;
            resultBox.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resultBox.Location = new Point(23, 12);
            resultBox.Name = "resultBox";
            resultBox.Size = new Size(338, 45);
            resultBox.TabIndex = 0;
            // 
            // numBtn7
            // 
            numBtn7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn7.Location = new Point(23, 70);
            numBtn7.Name = "numBtn7";
            numBtn7.Size = new Size(80, 80);
            numBtn7.TabIndex = 1;
            numBtn7.Text = "7";
            numBtn7.UseVisualStyleBackColor = true;
            numBtn7.Click += AppendToCalculationString;
            // 
            // numBtn9
            // 
            numBtn9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn9.Location = new Point(195, 70);
            numBtn9.Name = "numBtn9";
            numBtn9.Size = new Size(80, 80);
            numBtn9.TabIndex = 2;
            numBtn9.Text = "9";
            numBtn9.UseVisualStyleBackColor = true;
            numBtn9.Click += AppendToCalculationString;
            // 
            // numBtn8
            // 
            numBtn8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn8.Location = new Point(109, 70);
            numBtn8.Name = "numBtn8";
            numBtn8.Size = new Size(80, 80);
            numBtn8.TabIndex = 3;
            numBtn8.Text = "8";
            numBtn8.UseVisualStyleBackColor = true;
            numBtn8.Click += AppendToCalculationString;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addBtn.Location = new Point(281, 70);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(80, 80);
            addBtn.TabIndex = 4;
            addBtn.Text = "+";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += AppendToCalculationString;
            // 
            // subBtn
            // 
            subBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            subBtn.Location = new Point(281, 156);
            subBtn.Name = "subBtn";
            subBtn.Size = new Size(80, 80);
            subBtn.TabIndex = 8;
            subBtn.Text = "-";
            subBtn.UseVisualStyleBackColor = true;
            subBtn.Click += AppendToCalculationString;
            // 
            // numBtn5
            // 
            numBtn5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn5.Location = new Point(109, 156);
            numBtn5.Name = "numBtn5";
            numBtn5.Size = new Size(80, 80);
            numBtn5.TabIndex = 7;
            numBtn5.Text = "5";
            numBtn5.UseVisualStyleBackColor = true;
            numBtn5.Click += AppendToCalculationString;
            // 
            // numBtn6
            // 
            numBtn6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn6.Location = new Point(195, 156);
            numBtn6.Name = "numBtn6";
            numBtn6.Size = new Size(80, 80);
            numBtn6.TabIndex = 6;
            numBtn6.Text = "6";
            numBtn6.UseVisualStyleBackColor = true;
            numBtn6.Click += AppendToCalculationString;
            // 
            // numBtn4
            // 
            numBtn4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn4.Location = new Point(23, 156);
            numBtn4.Name = "numBtn4";
            numBtn4.Size = new Size(80, 80);
            numBtn4.TabIndex = 5;
            numBtn4.Text = "4";
            numBtn4.UseVisualStyleBackColor = true;
            numBtn4.Click += AppendToCalculationString;
            // 
            // mulBtn
            // 
            mulBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mulBtn.Location = new Point(281, 242);
            mulBtn.Name = "mulBtn";
            mulBtn.Size = new Size(80, 80);
            mulBtn.TabIndex = 12;
            mulBtn.Text = "*";
            mulBtn.UseVisualStyleBackColor = true;
            mulBtn.Click += AppendToCalculationString;
            // 
            // numBtn2
            // 
            numBtn2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn2.Location = new Point(109, 242);
            numBtn2.Name = "numBtn2";
            numBtn2.Size = new Size(80, 80);
            numBtn2.TabIndex = 11;
            numBtn2.Text = "2";
            numBtn2.UseVisualStyleBackColor = true;
            numBtn2.Click += AppendToCalculationString;
            // 
            // numBtn3
            // 
            numBtn3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn3.Location = new Point(195, 242);
            numBtn3.Name = "numBtn3";
            numBtn3.Size = new Size(80, 80);
            numBtn3.TabIndex = 10;
            numBtn3.Text = "3";
            numBtn3.UseVisualStyleBackColor = true;
            numBtn3.Click += AppendToCalculationString;
            // 
            // numBtn1
            // 
            numBtn1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn1.Location = new Point(23, 242);
            numBtn1.Name = "numBtn1";
            numBtn1.Size = new Size(80, 80);
            numBtn1.TabIndex = 9;
            numBtn1.Text = "1";
            numBtn1.UseVisualStyleBackColor = true;
            numBtn1.Click += AppendToCalculationString;
            // 
            // divBtn
            // 
            divBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            divBtn.Location = new Point(281, 328);
            divBtn.Name = "divBtn";
            divBtn.Size = new Size(80, 80);
            divBtn.TabIndex = 16;
            divBtn.Text = "/";
            divBtn.UseVisualStyleBackColor = true;
            divBtn.Click += AppendToCalculationString;
            // 
            // rightParaBtn
            // 
            rightParaBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rightParaBtn.Location = new Point(109, 328);
            rightParaBtn.Name = "rightParaBtn";
            rightParaBtn.Size = new Size(80, 80);
            rightParaBtn.TabIndex = 15;
            rightParaBtn.Text = ")";
            rightParaBtn.UseVisualStyleBackColor = true;
            rightParaBtn.Click += AppendToCalculationString;
            // 
            // numBtn0
            // 
            numBtn0.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numBtn0.Location = new Point(195, 328);
            numBtn0.Name = "numBtn0";
            numBtn0.Size = new Size(80, 80);
            numBtn0.TabIndex = 14;
            numBtn0.Text = "0";
            numBtn0.UseVisualStyleBackColor = true;
            numBtn0.Click += AppendToCalculationString;
            // 
            // leftParaBtn
            // 
            leftParaBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            leftParaBtn.Location = new Point(23, 328);
            leftParaBtn.Name = "leftParaBtn";
            leftParaBtn.Size = new Size(80, 80);
            leftParaBtn.TabIndex = 13;
            leftParaBtn.Text = "(";
            leftParaBtn.UseVisualStyleBackColor = true;
            leftParaBtn.Click += AppendToCalculationString;
            // 
            // evalBtn
            // 
            evalBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            evalBtn.Location = new Point(195, 414);
            evalBtn.Name = "evalBtn";
            evalBtn.Size = new Size(166, 80);
            evalBtn.TabIndex = 20;
            evalBtn.Text = "=";
            evalBtn.UseVisualStyleBackColor = true;
            evalBtn.Click += EvaluateCalculation;
            // 
            // decBtn
            // 
            decBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            decBtn.Location = new Point(109, 414);
            decBtn.Name = "decBtn";
            decBtn.Size = new Size(80, 80);
            decBtn.TabIndex = 19;
            decBtn.Text = ".";
            decBtn.UseVisualStyleBackColor = true;
            decBtn.Click += AppendToCalculationString;
            // 
            // clearEntryBtn
            // 
            clearEntryBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clearEntryBtn.Location = new Point(23, 414);
            clearEntryBtn.Name = "clearEntryBtn";
            clearEntryBtn.Size = new Size(80, 80);
            clearEntryBtn.TabIndex = 17;
            clearEntryBtn.Text = "CE";
            clearEntryBtn.UseVisualStyleBackColor = true;
            clearEntryBtn.Click += ClearEntry;
            // 
            // Application
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 509);
            Controls.Add(evalBtn);
            Controls.Add(decBtn);
            Controls.Add(clearEntryBtn);
            Controls.Add(divBtn);
            Controls.Add(rightParaBtn);
            Controls.Add(numBtn0);
            Controls.Add(leftParaBtn);
            Controls.Add(mulBtn);
            Controls.Add(numBtn2);
            Controls.Add(numBtn3);
            Controls.Add(numBtn1);
            Controls.Add(subBtn);
            Controls.Add(numBtn5);
            Controls.Add(numBtn6);
            Controls.Add(numBtn4);
            Controls.Add(addBtn);
            Controls.Add(numBtn8);
            Controls.Add(numBtn9);
            Controls.Add(numBtn7);
            Controls.Add(resultBox);
            Cursor = Cursors.Hand;
            Name = "Application";
            Text = "Calculator";
            Click += AppendToCalculationString;
            ResumeLayout(false);
            PerformLayout();
        }

        private void NewMethod()
        {
            resultBox.TextChanged += resultBox_TextChanged;
        }

        #endregion

        private TextBox textBox1;
        private TextBox resultBox;
        private Button numBtn7;
        private Button numBtn9;
        private Button numBtn8;
        private Button addBtn;
        private Button subBtn;
        private Button numBtn5;
        private Button numBtn6;
        private Button numBtn4;
        private Button mulBtn;
        private Button numBtn2;
        private Button numBtn3;
        private Button numBtn1;
        private Button divBtn;
        private Button rightParaBtn;
        private Button numBtn0;
        private Button leftParaBtn;
        private Button evalBtn;
        private Button decBtn;
        private Button clearEntryBtn;
    }
}
