namespace Student_Challenge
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
            textNumber = new TextBox();
            label1 = new Label();
            label2 = new Label();
            buttonCompute = new Button();
            label3 = new Label();
            labelResult = new Label();
            SuspendLayout();
            // 
            // textNumber
            // 
            textNumber.Location = new Point(137, 106);
            textNumber.Name = "textNumber";
            textNumber.Size = new Size(100, 23);
            textNumber.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(131, 66);
            label1.Name = "label1";
            label1.Size = new Size(127, 15);
            label1.TabIndex = 1;
            label1.Text = "Fibonacci Calcualation";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 109);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 2;
            label2.Text = "Enter a number: ";
            // 
            // buttonCompute
            // 
            buttonCompute.Location = new Point(170, 147);
            buttonCompute.Name = "buttonCompute";
            buttonCompute.Size = new Size(100, 23);
            buttonCompute.TabIndex = 3;
            buttonCompute.Text = "Calculate";
            buttonCompute.UseVisualStyleBackColor = true;
            buttonCompute.Click += buttonCompute_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(252, 109);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 4;
            label3.Text = "= Result :";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(314, 109);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(50, 15);
            labelResult.TabIndex = 5;
            labelResult.Text = "Loading";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 279);
            Controls.Add(labelResult);
            Controls.Add(label3);
            Controls.Add(buttonCompute);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textNumber;
        private Label label1;
        private Label label2;
        private Button buttonCompute;
        private Label label3;
        private Label labelResult;
    }
}
