using FinanceTrackerV2._1.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FinanceTrackerV2._1.DataTypes;

namespace FinanceTrackerV2._1 
{
    public partial class GoalForm : Form
    {
        DatabaseManager DBManager = null;
        GoalsDisplayForm parentform = null;
        int GoalID = 0;

        public GoalForm(GoalsDisplayForm f1, int goalID)
        {
            InitializeComponent();
            parentform = f1;
            GoalID = goalID;
           
            DBManager = new DatabaseManager();
            Goal g = DBManager.RetrieveGoal(goalID);
            txt_GoalName.Text = g.Name;
            txt_GoalAmount.Text = Convert.ToString(g.Amount);
            txt_description.Text = g.Description;
            
        }

        public GoalForm()
        {
            InitializeComponent();
            DBManager = new DatabaseManager();
        }

        public GoalForm(GoalsDisplayForm f1)
        {
            InitializeComponent();
            DBManager = new DatabaseManager();

            parentform = f1;

        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            parentform.Show();
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            double value = 0;

            if(txt_GoalName.Text == "")
            {
                MessageBox.Show("Goal name cannot be empty", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            if ((txt_GoalAmount.Text == "") || !(double.TryParse(txt_GoalAmount.Text,out value)) || ( value <= 0 ))
            {
                MessageBox.Show("Please enter a goal amount greater than zero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Goal g = new Goal(GoalID, value, txt_GoalName.Text, txt_description.Text);
            if(g.GoalID == 0)
            {
                DBManager.Add(g);

            }

            else
            {
                DBManager.Update(g);
            }


                this.Hide();
            parentform.Show();


            


        }
    }
}
