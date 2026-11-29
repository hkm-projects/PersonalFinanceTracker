namespace FinanceTrackerV2._1.UserInterface
{
    partial class HomePage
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_Goals = new Button();
            btn_Portfolios = new Button();
            SuspendLayout();
            // 
            // btn_Goals
            // 
            btn_Goals.Location = new Point(28, 37);
            btn_Goals.Name = "btn_Goals";
            btn_Goals.Size = new Size(112, 34);
            btn_Goals.TabIndex = 0;
            btn_Goals.Text = "View Goals";
            btn_Goals.UseVisualStyleBackColor = true;
            btn_Goals.Click += btn_Goals_Click;
            // 
            // btn_Portfolios
            // 
            btn_Portfolios.Location = new Point(194, 37);
            btn_Portfolios.Name = "btn_Portfolios";
            btn_Portfolios.Size = new Size(169, 34);
            btn_Portfolios.TabIndex = 1;
            btn_Portfolios.Text = "View Portfolio";
            btn_Portfolios.UseVisualStyleBackColor = true;
            btn_Portfolios.Click += btn_Portfolios_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Portfolios);
            Controls.Add(btn_Goals);
            Name = "HomePage";
            Text = "HomePage";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Goals;
        private Button btn_Portfolios;
    }
}