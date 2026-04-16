namespace lab2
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
            txtInput = new TextBox();
            btnCalculateFactorial = new Button();
            lblResult = new Label();
            label1 = new Label();
            txtArrayInput = new TextBox();
            btnCalculateSum = new Button();
            label2 = new Label();
            lblSumResult = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(183, 105);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(175, 23);
            txtInput.TabIndex = 0;
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(183, 149);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(125, 23);
            btnCalculateFactorial.TabIndex = 1;
            btnCalculateFactorial.Text = "Calculate Factorial";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click_1;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(231, 207);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(50, 15);
            lblResult.TabIndex = 4;
            lblResult.Text = "Loading";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(183, 207);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 5;
            label1.Text = "Result:";
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(433, 105);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(175, 23);
            txtArrayInput.TabIndex = 2;
       
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(433, 149);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(125, 23);
            btnCalculateSum.TabIndex = 3;
            btnCalculateSum.Text = "Calculate Sum";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(433, 207);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 6;
            label2.Text = "Result:";
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(481, 207);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(50, 15);
            lblSumResult.TabIndex = 7;
            lblSumResult.Text = "Loading";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(183, 87);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 8;
            label3.Text = "Enter n:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(433, 87);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 9;
            label4.Text = "Enter n:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblSumResult);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResult);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtArrayInput);
            Controls.Add(btnCalculateFactorial);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Button btnCalculateFactorial;
        private Label lblResult;
        private Label label1;
        private TextBox txtArrayInput;
        private Button btnCalculateSum;
        private Label label2;
        private Label lblSumResult;
        private Label label3;
        private Label label4;
    }
}
