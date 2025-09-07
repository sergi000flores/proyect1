namespace proyect1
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
            txtCal1 = new TextBox();
            txtCal2 = new TextBox();
            txtCal3 = new TextBox();
            label1 = new Label();
            btnaverage = new Button();
            SuspendLayout();
            // 
            // txtCal1
            // 
            txtCal1.Location = new Point(24, 37);
            txtCal1.Name = "txtCal1";
            txtCal1.Size = new Size(100, 23);
            txtCal1.TabIndex = 0;
            // 
            // txtCal2
            // 
            txtCal2.Location = new Point(192, 37);
            txtCal2.Name = "txtCal2";
            txtCal2.Size = new Size(100, 23);
            txtCal2.TabIndex = 1;
            // 
            // txtCal3
            // 
            txtCal3.Location = new Point(381, 37);
            txtCal3.Name = "txtCal3";
            txtCal3.Size = new Size(100, 23);
            txtCal3.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(512, 45);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 3;
            label1.Click += label1_Click;
            // 
            // btnaverage
            // 
            btnaverage.Location = new Point(381, 92);
            btnaverage.Name = "btnaverage";
            btnaverage.Size = new Size(103, 50);
            btnaverage.TabIndex = 4;
            btnaverage.Text = "calculate average";
            btnaverage.UseVisualStyleBackColor = true;
            btnaverage.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnaverage);
            Controls.Add(label1);
            Controls.Add(txtCal3);
            Controls.Add(txtCal2);
            Controls.Add(txtCal1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCal1;
        private TextBox txtCal2;
        private TextBox txtCal3;
        private Label label1;
        private Button btnaverage;
    }
}
