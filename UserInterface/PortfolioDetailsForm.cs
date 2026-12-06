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
using FinanceTrackerV2._1.DataTypes;


namespace FinanceTrackerV2._1.UserInterface
{
    public partial class PortfolioDetailsForm : Form
    {
        HomePage parentform = null;
        DatabaseManager dbmanager = null;
        AccountDetailsForm adform = null;
        List<Portfolio> Portfolios = null;

        
        public PortfolioDetailsForm()
        {
            InitializeComponent();
            dbmanager = new DatabaseManager();
            adform = new AccountDetailsForm();

            Portfolios = dbmanager.RetrievePortfolios();
            if (Portfolios.Count == 0)
            {
                Portfolio p = new Portfolio(1, "default");
                Portfolios = new List<Portfolio>();
                Portfolios.Add(p);
                dbmanager.Add(p);
            }
        }

        public PortfolioDetailsForm(HomePage hp)
        {
            InitializeComponent();
            parentform = hp;
            dbmanager = new DatabaseManager();
            adform = new AccountDetailsForm(this);

            Portfolios = dbmanager.RetrievePortfolios();
            if (Portfolios.Count == 0)
            {
                Portfolio p = new Portfolio(1, "default");
                Portfolios = new List<Portfolio>();
                Portfolios.Add(p);
                dbmanager.Add(p);
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();
            parentform.Show();
        }

        private void btn_AddAccount_Click(object sender, EventArgs e)
        {
            this.Hide();
            adform.Show();
            
        }

        private void btn_ShowAccounts_Click(object sender, EventArgs e)
        {

            Portfolios = dbmanager.RetrievePortfolios();
            refreshAccounts(sender , e, Portfolios[0]);



        }

        private void refreshAccounts(object sender, EventArgs e, Portfolio p)
        {
           
            var table = new DataTable();
            table.Columns.Add("AccountID", typeof(int));
            table.Columns.Add("Account Name", typeof(string));
            table.Columns.Add("Account Type", typeof(string));
            table.Columns.Add("Account Balance", typeof(double));
            table.Columns.Add("Interest Rate", typeof(double));
            table.Columns.Add("Credit Limit", typeof(double));
            table.Columns.Add("Remaining Funds", typeof(double));
            foreach (Account a in p.Accounts)
            {
                DataRow row = table.NewRow();

                row["AccountID"] = a.AccountID;
                row["Account Name"] = a.Name;
                row["Remaining Funds"] = a.RetrieveBalance();

                if( a is BankAccount)
                {
                    BankAccount b = (BankAccount)a;
                    row["Account Type"] = "BANK";
                    row["Account Balance"] = b.BankBalance;
                    row["Interest Rate"] = b.InterestRate;
                   
                }

                else
                {
                    CreditAccount c = (CreditAccount)a;
                    row["Account Type"] = "CREDIT";
                    row["Credit Limit"] = c.CreditLimit;

                }

                   

                table.Rows.Add(row);

            }
            dgv_Accounts.DataSource = table;
        }

        private void btn_EditAccounts_Click(object sender, EventArgs e)
        {
            
            if (dgv_Accounts.SelectedRows.Count != 1)
            {
                MessageBox.Show("Only choose 1 row from the table", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            else
            {

                DataGridViewRow acc_row = dgv_Accounts.SelectedRows[0];
                int acc_ID = Convert.ToInt32(acc_row.Cells[0].Value);

                Account CurrentAccount = null;

                foreach (Account a in Portfolios[0].Accounts)
                {
                    
                    if (a.AccountID == acc_ID)
                    {
                        CurrentAccount = a;

                    }

                }

                this.Hide();
                adform = new AccountDetailsForm(this,CurrentAccount);
                adform.Show();
            }
        }

        private void btn_DeleteAccount_Click(object sender, EventArgs e)
        {
            if (dgv_Accounts.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please choose 1 account to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            DataGridViewRow acc_row = dgv_Accounts.SelectedRows[0];
            int acc_ID = Convert.ToInt32(acc_row.Cells[0].Value);
            dbmanager.DeleteAccount(acc_ID);
            Portfolios = dbmanager.RetrievePortfolios();
            refreshAccounts(sender, e, Portfolios[0]);
        }

        private void dgv_Accounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
