namespace Practicework3_1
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
            rbLight = new RadioButton();
            rbDark = new RadioButton();
            txtQuantity = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // rbLight
            // 
            rbLight.AutoSize = true;
            rbLight.Location = new Point(6, 64);
            rbLight.Name = "rbLight";
            rbLight.Size = new Size(60, 19);
            rbLight.TabIndex = 0;
            rbLight.TabStop = true;
            rbLight.Text = "Світле";
            rbLight.UseVisualStyleBackColor = true;
            // 
            // rbDark
            // 
            rbDark.AutoSize = true;
            rbDark.Location = new Point(6, 100);
            rbDark.Name = "rbDark";
            rbDark.Size = new Size(60, 19);
            rbDark.TabIndex = 1;
            rbDark.TabStop = true;
            rbDark.Text = "Темне";
            rbDark.UseVisualStyleBackColor = true;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(6, 22);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(100, 23);
            txtQuantity.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(6, 138);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Розрахувати";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(134, 104);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(28, 15);
            lblResult.TabIndex = 4;
            lblResult.Text = "0,00";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtQuantity);
            groupBox1.Controls.Add(btnCalculate);
            groupBox1.Controls.Add(lblResult);
            groupBox1.Controls.Add(rbLight);
            groupBox1.Controls.Add(rbDark);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(491, 279);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "розрахунок вартості замовлення пива";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton rbLight;
        private RadioButton rbDark;
        private TextBox txtQuantity;
        private Button btnCalculate;
        private Label lblResult;
        private GroupBox groupBox1;
    }
}
