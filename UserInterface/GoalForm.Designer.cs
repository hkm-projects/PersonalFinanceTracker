namespace FinanceTrackerV2._1
{
    partial class GoalForm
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
            label1 = new Label();
            txt_GoalName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txt_GoalAmount = new TextBox();
            txt_description = new TextBox();
            btn_Submit = new Button();
            btn_Cancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 40);
            label1.Name = "label1";
            label1.Size = new Size(100, 25);
            label1.TabIndex = 0;
            label1.Text = "Goal Name";
            
            // 
            // txt_GoalName
            // 
            txt_GoalName.Location = new Point(148, 40);
            txt_GoalName.Name = "txt_GoalName";
            txt_GoalName.Size = new Size(218, 31);
            txt_GoalName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 95);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 2;
            label2.Text = "Goal Amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 143);
            label3.Name = "label3";
            label3.Size = new Size(102, 25);
            label3.TabIndex = 3;
            label3.Text = "Description";
            // 
            // txt_GoalAmount
            // 
            txt_GoalAmount.Location = new Point(148, 92);
            txt_GoalAmount.Name = "txt_GoalAmount";
            txt_GoalAmount.Size = new Size(218, 31);
            txt_GoalAmount.TabIndex = 5;
            // 
            // txt_description
            // 
            txt_description.Location = new Point(148, 143);
            txt_description.Multiline = true;
            txt_description.Name = "txt_description";
            txt_description.Size = new Size(218, 150);
            txt_description.TabIndex = 4;
            // 
            // btn_Submit
            // 
            btn_Submit.Location = new Point(290, 404);
            btn_Submit.Name = "btn_Submit";
            btn_Submit.Size = new Size(112, 34);
            btn_Submit.TabIndex = 6;
            btn_Submit.Text = "Submit";
            btn_Submit.UseVisualStyleBackColor = true;
            btn_Submit.Click += btn_Submit_Click;
            // 
            // btn_Cancel
            // 
            btn_Cancel.BackColor = Color.Red;
            btn_Cancel.ForeColor = SystemColors.Control;
            btn_Cancel.Location = new Point(148, 404);
            btn_Cancel.Name = "btn_Cancel";
            btn_Cancel.Size = new Size(112, 34);
            btn_Cancel.TabIndex = 7;
            btn_Cancel.Text = "Cancel";
            btn_Cancel.UseVisualStyleBackColor = false;
            btn_Cancel.Click += btn_Cancel_Click;
            // 
            // GoalForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 450);
            Controls.Add(btn_Cancel);
            Controls.Add(btn_Submit);
            Controls.Add(txt_GoalAmount);
            Controls.Add(txt_description);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txt_GoalName);
            Controls.Add(label1);
            Name = "GoalForm";
            Text = "GoalForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_GoalName;
        private Label label2;
        private Label label3;
        private TextBox txt_GoalAmount;
        private TextBox txt_description;
        private Button btn_Submit;
        private Button btn_Cancel;
    }
}