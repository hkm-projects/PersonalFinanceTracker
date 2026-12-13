using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using FinanceTrackerV2._1.DataAccess;
using FinanceTrackerV2._1.DataTypes;

namespace FinanceTrackerV2._1.UserInterface
{
    public partial class HomePage : Form
    {
        GoalsDisplayForm gdform = null;
        PortfolioDetailsForm pform = null;
        DatabaseManager dbmanager = null;
        List<Goal> goals = null;
        List<Portfolio> portfolios = null;
        double averageChange = 0;

        public HomePage()
        {
            InitializeComponent();
            dbmanager = new DatabaseManager();
            gdform = new GoalsDisplayForm(this);
            pform = new PortfolioDetailsForm(this);
            combo_ChooseGoal.DropDownStyle = ComboBoxStyle.DropDownList;
            combo_ChooseGoal.SelectedIndex = 0;

            UpdateChart();

        }

        private void UpdateChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            ChartArea chartArea1 = new ChartArea("Finances");
            chart1.ChartAreas.Add(chartArea1);
            goals = dbmanager.RetrieveGoals();
            combo_ChooseGoal.Items.Clear();
            combo_ChooseGoal.Items.Add("Choose goal");
            combo_ChooseGoal.SelectedIndex = 0;

            foreach (Goal g in goals)
            {
                combo_ChooseGoal.Items.Add(g.Name);
            }

            portfolios = dbmanager.RetrievePortfolios();
            DateTime Oldest = portfolios[0].OldestAccountDate();

            DateTime x1 = Oldest;
            var s1 = new Series("Total Funds");
            s1.ChartType = SeriesChartType.Column;
            double previousFunds = 0;
            bool firstMonth = true;
            int numMonths = 0;

            while (x1 <= DateTime.Now)
            {
                double y = portfolios[0].TotalBalance(x1);
                s1.Points.AddXY(x1, y);
                x1 = x1.AddMonths(1);
                if (firstMonth)
                {
                    firstMonth = false;
                    previousFunds = y;
                }
                else
                {
                    double monthlyChange = y - previousFunds;
                    previousFunds = y;
                    numMonths += 1;
                    averageChange = CalculateAverage(averageChange, monthlyChange, numMonths);

                }


            }
            s1.ChartArea = "Finances";
            chart1.Series.Add(s1);

            foreach (Account a in portfolios[0].Accounts)
            {
                var s = new Series(a.Name);
                s.ChartType = SeriesChartType.Line;
                s.BorderWidth = 6;
                DateTime x = Oldest;
                while (x <= DateTime.Now)
                {
                    double y = a.RetrieveBalance(x);
                    s.Points.AddXY(x, y);
                    x = x.AddMonths(1);

                }

                s.ChartArea = "Finances";
                chart1.Series.Add(s);

            }

            foreach (Goal g in goals)
            {
                var s = new Series("(goal) " + g.Name);
                s.ChartType = SeriesChartType.Line;
                s.BorderDashStyle = ChartDashStyle.Dash;
                s.BorderWidth = 6;
                DateTime x = Oldest;
                while (x <= DateTime.Now)
                {
                    double y = g.Amount;
                    s.Points.AddXY(x, y);
                    x = x.AddMonths(1);

                }

                s.ChartArea = "Finances";
                chart1.Series.Add(s);

            }

            lbl_averageChange.Text = "Average Monthly Change: " + averageChange.ToString("F1");


        }

        private void btn_Goals_Click(object sender, EventArgs e)
        {
            this.Hide();
            gdform.Show();



        }

        private void btn_Portfolios_Click(object sender, EventArgs e)
        {
            this.Hide();
            pform.Show();
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            UpdateChart();
        }

        private void combo_ChooseGoal_SelectedIndexChanged(object sender, EventArgs e)
        {
            forecastCalculation();
        }

        private void forecastCalculation()
        {
            lbl_GoalPredict.Text = "";
            if (combo_ChooseGoal.SelectedIndex != 0)
            {
                string g_name = combo_ChooseGoal.SelectedItem.ToString();

                double additionalMonthly = 0;
                try
                {
                    additionalMonthly = Convert.ToDouble(txt_additionalMonthly.Text);
                }

                catch
                {
                    additionalMonthly = 0;
                }

                foreach (Goal g in goals)
                {
                    if (g.Name == g_name)
                    {
                        double remaining = g.Amount - portfolios[0].TotalBalance();

                        if (remaining > 0)
                        {
                            double CompletionTime = remaining / (averageChange + additionalMonthly);
                            lbl_GoalPredict.Text = "Need " + CompletionTime.ToString("F1") + " months to reach goal.";
                        }

                        else
                        {
                            lbl_GoalPredict.Text = "Goal Achieved!";
                        }
                    }
                }

            }
        }

        private double CalculateAverage(double previous, double newValue, int n)
        {
            double average = 0;

            average = ((previous * (n - 1)) + newValue) / n;

            return average;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            forecastCalculation();
        }
    }
}
