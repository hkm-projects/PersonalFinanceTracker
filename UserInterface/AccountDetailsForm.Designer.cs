namespace FinanceTrackerV2._1.UserInterface
{
    partial class AccountDetailsForm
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
            label2 = new Label();
            label3 = new Label();
            combo_AccountType = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            txt_AccName = new TextBox();
            txt_BankBalance = new TextBox();
            txt_BankInterest = new TextBox();
            txt_credlimit = new TextBox();
            btn_cancel = new Button();
            btn_submit = new Button();
            dgv_transactions = new DataGridView();
            btn_AddTransaction = new Button();
            btn_ShowTransactions = new Button();
            btn_EditTransaction = new Button();
            btn_DeleteTransaction = new Button();
            label6 = new Label();
            label7 = new Label();
            txt_RemainingFunds = new TextBox();
            label8 = new Label();
            dt_Creation = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgv_transactions).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 19);
            label1.Name = "label1";
            label1.Size = new Size(119, 25);
            label1.TabIndex = 0;
            label1.Text = "Account Type";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 58);
            label2.Name = "label2";
            label2.Size = new Size(129, 25);
            label2.TabIndex = 1;
            label2.Text = "Account Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 102);
            label3.Name = "label3";
            label3.Size = new Size(102, 50);
            label3.TabIndex = 2;
            label3.Text = "Initial Bank \r\nBalance";
            // 
            // combo_AccountType
            // 
            combo_AccountType.FormattingEnabled = true;
            combo_AccountType.Items.AddRange(new object[] { "BANK", "CREDIT" });
            combo_AccountType.Location = new Point(159, 19);
            combo_AccountType.Name = "combo_AccountType";
            combo_AccountType.Size = new Size(198, 33);
            combo_AccountType.TabIndex = 3;
            combo_AccountType.SelectedIndexChanged += combo_AccountType_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 163);
            label4.Name = "label4";
            label4.Size = new Size(111, 25);
            label4.TabIndex = 4;
            label4.Text = "Interest Rate";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 210);
            label5.Name = "label5";
            label5.Size = new Size(102, 25);
            label5.TabIndex = 5;
            label5.Text = "Credit Limit";
            // 
            // txt_AccName
            // 
            txt_AccName.Location = new Point(159, 58);
            txt_AccName.Name = "txt_AccName";
            txt_AccName.Size = new Size(198, 31);
            txt_AccName.TabIndex = 6;
            // 
            // txt_BankBalance
            // 
            txt_BankBalance.Location = new Point(159, 102);
            txt_BankBalance.Name = "txt_BankBalance";
            txt_BankBalance.Size = new Size(198, 31);
            txt_BankBalance.TabIndex = 7;
            // 
            // txt_BankInterest
            // 
            txt_BankInterest.Location = new Point(159, 157);
            txt_BankInterest.Name = "txt_BankInterest";
            txt_BankInterest.Size = new Size(198, 31);
            txt_BankInterest.TabIndex = 8;
            // 
            // txt_credlimit
            // 
            txt_credlimit.Location = new Point(159, 207);
            txt_credlimit.Name = "txt_credlimit";
            txt_credlimit.Size = new Size(198, 31);
            txt_credlimit.TabIndex = 9;
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.Red;
            btn_cancel.ForeColor = Color.White;
            btn_cancel.Location = new Point(24, 401);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(112, 34);
            btn_cancel.TabIndex = 10;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_submit
            // 
            btn_submit.Location = new Point(245, 401);
            btn_submit.Name = "btn_submit";
            btn_submit.Size = new Size(112, 34);
            btn_submit.TabIndex = 11;
            btn_submit.Text = "Submit";
            btn_submit.UseVisualStyleBackColor = true;
            btn_submit.Click += btn_submit_Click;
            // 
            // dgv_transactions
            // 
            dgv_transactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_transactions.Location = new Point(430, 102);
            dgv_transactions.Name = "dgv_transactions";
            dgv_transactions.RowHeadersWidth = 62;
            dgv_transactions.Size = new Size(544, 322);
            dgv_transactions.TabIndex = 12;
            dgv_transactions.CellContentClick += dgv_transactions_CellContentClick;
            // 
            // btn_AddTransaction
            // 
            btn_AddTransaction.Location = new Point(430, 19);
            btn_AddTransaction.Name = "btn_AddTransaction";
            btn_AddTransaction.Size = new Size(112, 34);
            btn_AddTransaction.TabIndex = 13;
            btn_AddTransaction.Text = "Add";
            btn_AddTransaction.UseVisualStyleBackColor = true;
            btn_AddTransaction.Click += btn_AddTransaction_Click;
            // 
            // btn_ShowTransactions
            // 
            btn_ShowTransactions.Location = new Point(548, 19);
            btn_ShowTransactions.Name = "btn_ShowTransactions";
            btn_ShowTransactions.Size = new Size(170, 34);
            btn_ShowTransactions.TabIndex = 14;
            btn_ShowTransactions.Text = "Show Transactions";
            btn_ShowTransactions.UseVisualStyleBackColor = true;
            btn_ShowTransactions.Click += btn_ShowTransactions_Click_1;
            // 
            // btn_EditTransaction
            // 
            btn_EditTransaction.Location = new Point(724, 19);
            btn_EditTransaction.Name = "btn_EditTransaction";
            btn_EditTransaction.Size = new Size(112, 34);
            btn_EditTransaction.TabIndex = 15;
            btn_EditTransaction.Text = "Edit";
            btn_EditTransaction.UseVisualStyleBackColor = true;
            btn_EditTransaction.Click += btn_EditTransaction_Click;
            // 
            // btn_DeleteTransaction
            // 
            btn_DeleteTransaction.Location = new Point(842, 18);
            btn_DeleteTransaction.Name = "btn_DeleteTransaction";
            btn_DeleteTransaction.Size = new Size(112, 34);
            btn_DeleteTransaction.TabIndex = 16;
            btn_DeleteTransaction.Text = "Delete";
            btn_DeleteTransaction.UseVisualStyleBackColor = true;
            btn_DeleteTransaction.Click += btn_DeleteTransaction_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(639, 65);
            label6.Name = "label6";
            label6.Size = new Size(141, 25);
            label6.TabIndex = 17;
            label6.Text = "TRANSACTIONS";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 337);
            label7.Name = "label7";
            label7.Size = new Size(100, 50);
            label7.TabIndex = 18;
            label7.Text = "Remaining \r\nfunds";
            // 
            // txt_RemainingFunds
            // 
            txt_RemainingFunds.Location = new Point(159, 337);
            txt_RemainingFunds.Name = "txt_RemainingFunds";
            txt_RemainingFunds.Size = new Size(198, 31);
            txt_RemainingFunds.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(26, 269);
            label8.Name = "label8";
            label8.Size = new Size(78, 50);
            label8.TabIndex = 20;
            label8.Text = "Date of \r\nCreation\r\n";
            // 
            // dt_Creation
            // 
            dt_Creation.Location = new Point(159, 269);
            dt_Creation.Name = "dt_Creation";
            dt_Creation.Size = new Size(198, 31);
            dt_Creation.TabIndex = 21;
            dt_Creation.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // AccountDetailsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(992, 447);
            Controls.Add(dt_Creation);
            Controls.Add(label8);
            Controls.Add(txt_RemainingFunds);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btn_DeleteTransaction);
            Controls.Add(btn_EditTransaction);
            Controls.Add(btn_ShowTransactions);
            Controls.Add(btn_AddTransaction);
            Controls.Add(dgv_transactions);
            Controls.Add(btn_submit);
            Controls.Add(btn_cancel);
            Controls.Add(txt_credlimit);
            Controls.Add(txt_BankInterest);
            Controls.Add(txt_BankBalance);
            Controls.Add(txt_AccName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(combo_AccountType);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AccountDetailsForm";
            Text = "AccountDetailsForm";
            ((System.ComponentModel.ISupportInitialize)dgv_transactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox combo_AccountType;
        private Label label4;
        private Label label5;
        private TextBox txt_AccName;
        private TextBox txt_BankBalance;
        private TextBox txt_BankInterest;
        private TextBox txt_credlimit;
        private Button btn_cancel;
        private Button btn_submit;
        private DataGridView dgv_transactions;
        private Button btn_AddTransaction;
        private Button btn_ShowTransactions;
        private Button btn_EditTransaction;
        private Button btn_DeleteTransaction;
        private Label label6;
        private Label label7;
        private TextBox txt_RemainingFunds;
        private Label label8;
        private DateTimePicker dt_Creation;
    }
}