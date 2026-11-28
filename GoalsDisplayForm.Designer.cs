namespace FinanceTrackerV2._1
{
    partial class GoalsDisplayForm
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
            btn_AddGoal = new Button();
            btn_ShowGoals = new Button();
            dgv_Data = new DataGridView();
            btn_EditGoal = new Button();
            btn_deletegoal = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_Data).BeginInit();
            SuspendLayout();
            // 
            // btn_AddGoal
            // 
            btn_AddGoal.Location = new Point(12, 45);
            btn_AddGoal.Name = "btn_AddGoal";
            btn_AddGoal.Size = new Size(121, 34);
            btn_AddGoal.TabIndex = 0;
            btn_AddGoal.Text = "Add Goal";
            btn_AddGoal.UseVisualStyleBackColor = true;
            btn_AddGoal.Click += btn_AddGoal_Click;
            // 
            // btn_ShowGoals
            // 
            btn_ShowGoals.Location = new Point(139, 45);
            btn_ShowGoals.Name = "btn_ShowGoals";
            btn_ShowGoals.Size = new Size(121, 34);
            btn_ShowGoals.TabIndex = 1;
            btn_ShowGoals.Text = "Show Goals";
            btn_ShowGoals.UseVisualStyleBackColor = true;
            btn_ShowGoals.Click += btn_ShowGoals_Click;
            // 
            // dgv_Data
            // 
            dgv_Data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Data.Location = new Point(12, 99);
            dgv_Data.Name = "dgv_Data";
            dgv_Data.RowHeadersWidth = 62;
            dgv_Data.Size = new Size(776, 383);
            dgv_Data.TabIndex = 2;
            // 
            // btn_EditGoal
            // 
            btn_EditGoal.Location = new Point(266, 45);
            btn_EditGoal.Name = "btn_EditGoal";
            btn_EditGoal.Size = new Size(112, 34);
            btn_EditGoal.TabIndex = 3;
            btn_EditGoal.Text = "Edit Goal";
            btn_EditGoal.UseVisualStyleBackColor = true;
            btn_EditGoal.Click += btn_EditGoal_Click;
            // 
            // btn_deletegoal
            // 
            btn_deletegoal.Location = new Point(384, 45);
            btn_deletegoal.Name = "btn_deletegoal";
            btn_deletegoal.Size = new Size(112, 34);
            btn_deletegoal.TabIndex = 4;
            btn_deletegoal.Text = "Delete";
            btn_deletegoal.UseVisualStyleBackColor = true;
            btn_deletegoal.Click += this.btn_deletegoal_Click;
            // 
            // GoalsDisplayForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 494);
            Controls.Add(btn_deletegoal);
            Controls.Add(btn_EditGoal);
            Controls.Add(dgv_Data);
            Controls.Add(btn_ShowGoals);
            Controls.Add(btn_AddGoal);
            Name = "GoalsDisplayForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgv_Data).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_AddGoal;
        private Button btn_ShowGoals;
        private DataGridView dgv_Data;
        private Button btn_EditGoal;
        private Button btn_deletegoal;
    }
}
