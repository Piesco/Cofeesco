namespace Madd.Views.Panels
{
    partial class DashboardPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            counterMember = new Panel();
            label2 = new Label();
            label1 = new Label();
            counterStock = new Panel();
            label3 = new Label();
            label6 = new Label();
            cunterTrx = new Panel();
            label9 = new Label();
            label4 = new Label();
            counterRecipe = new Panel();
            label5 = new Label();
            label8 = new Label();
            counterMember.SuspendLayout();
            counterStock.SuspendLayout();
            cunterTrx.SuspendLayout();
            counterRecipe.SuspendLayout();
            SuspendLayout();
            // 
            // counterMember
            // 
            counterMember.BackColor = Color.DarkOrange;
            counterMember.Controls.Add(label2);
            counterMember.Controls.Add(label1);
            counterMember.Location = new Point(14, 16);
            counterMember.Margin = new Padding(3, 4, 3, 4);
            counterMember.Name = "counterMember";
            counterMember.Size = new Size(229, 133);
            counterMember.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold);
            label2.ForeColor = Color.Wheat;
            label2.Location = new Point(175, 71);
            label2.Name = "label2";
            label2.Size = new Size(54, 62);
            label2.TabIndex = 1;
            label2.Text = "0";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Wheat;
            label1.Location = new Point(25, 9);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 0;
            label1.Text = "Jumlah Member";
            // 
            // counterStock
            // 
            counterStock.BackColor = Color.Chocolate;
            counterStock.Controls.Add(label3);
            counterStock.Controls.Add(label6);
            counterStock.Location = new Point(14, 173);
            counterStock.Margin = new Padding(3, 4, 3, 4);
            counterStock.Name = "counterStock";
            counterStock.Size = new Size(229, 133);
            counterStock.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold);
            label3.ForeColor = Color.Wheat;
            label3.Location = new Point(175, 71);
            label3.Name = "label3";
            label3.Size = new Size(54, 62);
            label3.TabIndex = 2;
            label3.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.Wheat;
            label6.Location = new Point(25, 13);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 4;
            label6.Text = "Total Stock";
            label6.Click += label6_Click;
            // 
            // cunterTrx
            // 
            cunterTrx.BackColor = Color.SandyBrown;
            cunterTrx.Controls.Add(label9);
            cunterTrx.Controls.Add(label4);
            cunterTrx.Location = new Point(262, 16);
            cunterTrx.Margin = new Padding(3, 4, 3, 4);
            cunterTrx.Name = "cunterTrx";
            cunterTrx.Size = new Size(229, 133);
            cunterTrx.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold);
            label9.ForeColor = Color.Wheat;
            label9.Location = new Point(175, 71);
            label9.Name = "label9";
            label9.Size = new Size(54, 62);
            label9.TabIndex = 2;
            label9.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.Wheat;
            label4.Location = new Point(21, 9);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 2;
            label4.Text = "Jumlah Transaksi";
            label4.Click += label4_Click;
            // 
            // counterRecipe
            // 
            counterRecipe.BackColor = Color.SaddleBrown;
            counterRecipe.Controls.Add(label5);
            counterRecipe.Controls.Add(label8);
            counterRecipe.Location = new Point(262, 173);
            counterRecipe.Margin = new Padding(3, 4, 3, 4);
            counterRecipe.Name = "counterRecipe";
            counterRecipe.Size = new Size(229, 133);
            counterRecipe.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold);
            label5.ForeColor = Color.Wheat;
            label5.Location = new Point(175, 71);
            label5.Name = "label5";
            label5.Size = new Size(54, 62);
            label5.TabIndex = 5;
            label5.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.ForeColor = Color.Wheat;
            label8.Location = new Point(21, 13);
            label8.Name = "label8";
            label8.Size = new Size(94, 20);
            label8.TabIndex = 6;
            label8.Text = "Total Recipe";
            // 
            // DashboardPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(counterRecipe);
            Controls.Add(cunterTrx);
            Controls.Add(counterStock);
            Controls.Add(counterMember);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashboardPanel";
            Size = new Size(711, 451);
            counterMember.ResumeLayout(false);
            counterMember.PerformLayout();
            counterStock.ResumeLayout(false);
            counterStock.PerformLayout();
            cunterTrx.ResumeLayout(false);
            cunterTrx.PerformLayout();
            counterRecipe.ResumeLayout(false);
            counterRecipe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel counterMember;
        private Panel counterStock;
        private Panel cunterTrx;
        private Panel counterRecipe;
        private Label label2;
        private Label label1;
        private Label label6;
        private Label label4;
        private Label label8;
        private Label label9;
        private Label label3;
        private Label label5;
    }
}
