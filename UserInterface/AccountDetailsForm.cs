using FinanceTrackerV2._1.DataTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FinanceTrackerV2._1.DataAccess;

namespace FinanceTrackerV2._1.UserInterface
{
    public partial class AccountDetailsForm : Form
    {
        PortfolioDetailsForm parent = null;
        DatabaseManager dbmanager = null;
        TransactionForm tform = null;
        int Acc_ID = 0;
        Account CurrentAccount = null;
        Transaction current = null;


        public AccountDetailsForm()
        {
            InitializeComponent();
            combo_AccountType.SelectedIndex = 0;
            txt_credlimit.Enabled = false;
            combo_AccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            dbmanager = new DatabaseManager();
            tform = new TransactionForm();
            btn_AddTransaction.Enabled = false;

        }

        public AccountDetailsForm(PortfolioDetailsForm pform)
        {
            InitializeComponent();
            parent = pform;
            combo_AccountType.SelectedIndex = 0;
            txt_credlimit.Enabled = false;
            combo_AccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            dbmanager = new DatabaseManager();
            tform = new TransactionForm();
            btn_AddTransaction.Enabled = false;
        }

        public AccountDetailsForm(PortfolioDetailsForm pform, Account a)
        {
            InitializeComponent();
            CurrentAccount = a;
            parent = pform;
            dt_Creation.Value = a.CreationDate;
            if (a is BankAccount)
            {
                BankAccount b = (BankAccount)a;
                combo_AccountType.SelectedIndex = 0;
                txt_AccName.Text = a.Name;
                txt_BankBalance.Text = Convert.ToString(b.BankBalance);
                txt_BankInterest.Text = Convert.ToString(b.InterestRate);
            }

            else
            {
                txt_credlimit.Enabled = true;
                CreditAccount c = (CreditAccount)a;
                combo_AccountType.SelectedIndex = 1;
                txt_AccName.Text = a.Name;
                txt_credlimit.Text = Convert.ToString(c.CreditLimit);

            }

            txt_credlimit.Enabled = false;
            combo_AccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            dbmanager = new DatabaseManager();
            tform = new TransactionForm();
            btn_AddTransaction.Enabled = true;
            Acc_ID = a.AccountID;


        }

        private void btn_EditTransaction_Click(object sender, EventArgs e)
        {
            if (dgv_transactions.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please choose 1 transaction to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            DataGridViewRow trow = dgv_transactions.SelectedRows[0];
            int tid = Convert.ToInt32(trow.Cells[0].Value);
            List<Transaction> transactions = dbmanager.RetrieveTransactions(Acc_ID);

            foreach (Transaction t in transactions)
            {
                if (t.TransactionID == tid)
                {
                    current = t;
                }
            }

            if (current != null)
            {
                this.Hide();
                tform = new TransactionForm(this, current);
                tform.Show();
            }
        }

        private void btn_AddTransaction_Click(object sender, EventArgs e)
        {
            this.Hide();
            tform = new TransactionForm(this, Acc_ID);
            tform.Show();

        }

        private void btn_DeleteTransaction_Click(object sender, EventArgs e)
        {
            if (dgv_transactions.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please choose only one transaction to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DataGridViewRow trow = dgv_transactions.SelectedRows[0];
            int tid = Convert.ToInt32(trow.Cells[0].Value);
            dbmanager.DeleteTransaction(tid);
            refreshTransactions(sender, e);

        }

        private void dgv_transactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void combo_AccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo_AccountType.SelectedIndex == 0)
            {
                txt_BankBalance.Enabled = true;
                txt_BankInterest.Enabled = true;
                txt_credlimit.Enabled = false;
                txt_credlimit.Text = "";
            }

            else
            {
                txt_BankBalance.Enabled = false;
                txt_BankInterest.Enabled = false;
                txt_credlimit.Enabled = true;

                txt_BankBalance.Text = "";
                txt_BankInterest.Text = "";
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            parent.Show();
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            try
            {



                if (combo_AccountType.SelectedIndex == 0)
                {
                    string acc_name = txt_AccName.Text;
                    double balance = Convert.ToDouble(txt_BankBalance.Text);
                    double rate = Convert.ToDouble(txt_BankInterest.Text);
                    DateTime creation = dt_Creation.Value;
                    BankAccount b = new BankAccount(Acc_ID, 1, acc_name, rate, balance,creation);

                    if (Acc_ID == 0)
                    {
                        dbmanager.Add(b);
                    }

                    else
                    {
                        dbmanager.Update(b);
                    }
                }

                else
                {
                    string acc_name = txt_AccName.Text;
                    double limit = Convert.ToDouble(txt_credlimit.Text);
                    DateTime creation = dt_Creation.Value;
                    CreditAccount c = new CreditAccount(Acc_ID, 1, acc_name, limit,creation);


                    if (Acc_ID == 0)
                    {
                        dbmanager.Add(c);
                    }

                    else
                    {
                        dbmanager.Update(c);
                    }
                }

            }

            catch (Exception)
            {
                MessageBox.Show("Please enter valid values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            this.Hide();
            parent.Show();

        }



        private void refreshTransactions(object sender, EventArgs e)
        {
            List<Transaction> transactions = dbmanager.RetrieveTransactions(Acc_ID);
            var table = new DataTable();
            table.Columns.Add("Transaction ID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Amount", typeof(double));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("Date", typeof(DateTime));

            CurrentAccount.Transactions = transactions;

            foreach (Transaction t in transactions)
            {
                DataRow row = table.NewRow();
                row["Transaction ID"] = t.TransactionID;
                row["Name"] = t.Name;
                row["Amount"] = t.Amount;
                row["Category"] = t.Category;
                row["Date"] = t.Date;

                table.Rows.Add(row);


            }
            dgv_transactions.DataSource = table;

            txt_RemainingFunds.Text = Convert.ToString(CurrentAccount.RetrieveBalance());




        }

        private void btn_ShowTransactions_Click_1(object sender, EventArgs e)
        {
            if (Acc_ID != 0)
            {
                refreshTransactions(sender, e);

            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
