using FinanceTrackerV2._1.DataAccess;
using FinanceTrackerV2._1.DataTypes;
using FinanceTrackerV2._1.UserInterface;
using System.Data;

namespace FinanceTrackerV2._1
{
    public partial class GoalsDisplayForm : Form
    {
        HomePage parentform = null;
        GoalForm goalform = null;
        DatabaseManager DBManager = null;
        public GoalsDisplayForm()
        {
            InitializeComponent();
            DBManager = new DatabaseManager();
            InitialiseDB initialiseDB = new InitialiseDB();
            this.VisibleChanged += refreshGoals;
            goalform = new GoalForm(this);
            goalform.Hide();
        }

        public GoalsDisplayForm(HomePage hp)
        {
            parentform = hp;
            InitializeComponent();
            DBManager = new DatabaseManager();
            InitialiseDB initialiseDB = new InitialiseDB();
            this.VisibleChanged += refreshGoals;
            goalform = new GoalForm(this);
            goalform.Hide();
        }

        private void btn_AddGoal_Click(object sender, EventArgs e)
        {
            this.Hide();
            goalform.Show();


        }

        private void btn_ShowGoals_Click(object sender, EventArgs e)
        {
            refreshGoals(sender, e);

        }

        private void refreshGoals(object sender, EventArgs e)
        {
            List<Goal> goals = DBManager.RetrieveGoals();
            var table = new DataTable();
            table.Columns.Add("GoalID", typeof(int));
            table.Columns.Add("Goal Name", typeof(string));
            table.Columns.Add("Goal Amount", typeof(double));
            table.Columns.Add("Goal Description", typeof(string));
            foreach (Goal g in goals)
            {
                DataRow row = table.NewRow();
                row["GoalID"] = g.GoalID;
                row["Goal Name"] = g.Name;
                row["Goal Amount"] = g.Amount;
                row["Goal Description"] = g.Description;

                table.Rows.Add(row);

            }
            dgv_Data.DataSource = table;
        }

        private void btn_EditGoal_Click(object sender, EventArgs e)
        {
            if (dgv_Data.SelectedRows.Count != 1)
            {
                MessageBox.Show("Only choose 1 row from the table", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            DataGridViewRow goalrow = dgv_Data.SelectedRows[0];
            int goalID = Convert.ToInt32(goalrow.Cells[0].Value);
            this.Hide();
            goalform = new GoalForm(this, goalID);
            goalform.Show();
        }

        private void btn_deletegoal_Click(object sender, EventArgs e)
        {
            if (dgv_Data.SelectedRows.Count != 1)
            {
                MessageBox.Show("Only choose 1 row from the table", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            DataGridViewRow goalrow = dgv_Data.SelectedRows[0];
            int goalID = Convert.ToInt32(goalrow.Cells[0].Value);
            DBManager.DeleteGoal(goalID);
            refreshGoals(sender, e);

        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            parentform.Show();
        }
    }
}
