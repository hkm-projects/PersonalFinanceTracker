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
    public partial class TransactionForm : Form
    {

        AccountDetailsForm parentform = null;
        int Acc_ID = 0;
        int T_ID = 0;
        DatabaseManager dbmanager = null;
        public TransactionForm()
        {
            InitializeComponent();
            combo_category.SelectedIndex = 0;
            combo_category.DropDownStyle = ComboBoxStyle.DropDownList;
            dbmanager = new DatabaseManager();

        }

        public TransactionForm(AccountDetailsForm adform, int acc_ID)
        {
            InitializeComponent();
            combo_category.SelectedIndex = 0;
            combo_category.DropDownStyle = ComboBoxStyle.DropDownList;
            parentform = adform;
            Acc_ID = acc_ID;
            dbmanager = new DatabaseManager();
        }

        public TransactionForm(AccountDetailsForm adform, Transaction t)
        {
            InitializeComponent();
            combo_category.DropDownStyle = ComboBoxStyle.DropDownList;

            parentform = adform;
            Acc_ID = t.AccountID;
            T_ID = t.TransactionID;

            txt_name.Text = t.Name;
            txt_amount.Text = Convert.ToString(t.Amount);
            combo_category.SelectedItem = t.Category;
            dt_date.Value = t.Date;

            dbmanager = new DatabaseManager();
        }




        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            parentform.Show();
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            try
            {
                double amt = Convert.ToDouble(txt_amount.Text);
                string name = txt_name.Text;
                string category = combo_category.Text;
                DateTime date = dt_date.Value;

                Transaction t = new Transaction(Acc_ID, amt, name, T_ID, category, date);
                if (T_ID == 0)
                {
                    dbmanager.Add(t);
                }

                else
                {
                    dbmanager.Update(t);
                }

            }

            catch (Exception)
            {
                MessageBox.Show("Please enter valid values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.Hide();

            parentform.Show();
        }

        private void combo_category_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
