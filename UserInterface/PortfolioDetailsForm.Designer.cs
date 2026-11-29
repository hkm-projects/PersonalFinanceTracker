namespace FinanceTrackerV2._1.UserInterface
{
    partial class PortfolioDetailsForm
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
            btn_back = new Button();
            btn_AddAccount = new Button();
            btn_ShowAccounts = new Button();
            btn_EditAccounts = new Button();
            btn_DeleteAccount = new Button();
            dgv_Accounts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv_Accounts).BeginInit();
            SuspendLayout();
            // 
            // btn_back
            // 
            btn_back.Location = new Point(28, 395);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(112, 34);
            btn_back.TabIndex = 0;
            btn_back.Text = "Go Back";
            btn_back.UseVisualStyleBackColor = true;
            btn_back.Click += btn_back_Click;
            // 
            // btn_AddAccount
            // 
            btn_AddAccount.Location = new Point(28, 22);
            btn_AddAccount.Name = "btn_AddAccount";
            btn_AddAccount.Size = new Size(112, 34);
            btn_AddAccount.TabIndex = 1;
            btn_AddAccount.Text = "Add";
            btn_AddAccount.UseVisualStyleBackColor = true;
            btn_AddAccount.Click += btn_AddAccount_Click;
            // 
            // btn_ShowAccounts
            // 
            btn_ShowAccounts.Location = new Point(146, 22);
            btn_ShowAccounts.Name = "btn_ShowAccounts";
            btn_ShowAccounts.Size = new Size(143, 34);
            btn_ShowAccounts.TabIndex = 2;
            btn_ShowAccounts.Text = "Show Accounts";
            btn_ShowAccounts.UseVisualStyleBackColor = true;
            btn_ShowAccounts.Click += btn_ShowAccounts_Click;
            // 
            // btn_EditAccounts
            // 
            btn_EditAccounts.Location = new Point(295, 22);
            btn_EditAccounts.Name = "btn_EditAccounts";
            btn_EditAccounts.Size = new Size(112, 34);
            btn_EditAccounts.TabIndex = 3;
            btn_EditAccounts.Text = "Edit";
            btn_EditAccounts.UseVisualStyleBackColor = true;
            btn_EditAccounts.Click += btn_EditAccounts_Click;
            // 
            // btn_DeleteAccount
            // 
            btn_DeleteAccount.Location = new Point(413, 22);
            btn_DeleteAccount.Name = "btn_DeleteAccount";
            btn_DeleteAccount.Size = new Size(112, 34);
            btn_DeleteAccount.TabIndex = 4;
            btn_DeleteAccount.Text = "Delete";
            btn_DeleteAccount.UseVisualStyleBackColor = true;
            btn_DeleteAccount.Click += btn_DeleteAccount_Click;
            // 
            // dgv_Accounts
            // 
            dgv_Accounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Accounts.Location = new Point(28, 85);
            dgv_Accounts.Name = "dgv_Accounts";
            dgv_Accounts.RowHeadersWidth = 62;
            dgv_Accounts.Size = new Size(717, 304);
            dgv_Accounts.TabIndex = 5;
            dgv_Accounts.CellContentClick += dgv_Accounts_CellContentClick;
            // 
            // PortfolioDetailsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgv_Accounts);
            Controls.Add(btn_DeleteAccount);
            Controls.Add(btn_EditAccounts);
            Controls.Add(btn_ShowAccounts);
            Controls.Add(btn_AddAccount);
            Controls.Add(btn_back);
            Name = "PortfolioDetailsForm";
            Text = "PortfolioDetailsForm";
            ((System.ComponentModel.ISupportInitialize)dgv_Accounts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_back;
        private Button btn_AddAccount;
        private Button btn_ShowAccounts;
        private Button btn_EditAccounts;
        private Button btn_DeleteAccount;
        private DataGridView dgv_Accounts;
    }
}