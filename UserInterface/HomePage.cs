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
        
        public HomePage()
        {
            InitializeComponent();
            dbmanager = new DatabaseManager();
            gdform = new GoalsDisplayForm(this);
            pform = new PortfolioDetailsForm(this);
            
            UpdateChart();

        }

        private void UpdateChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            ChartArea chartArea1 = new ChartArea("Finances");
            chart1.ChartAreas.Add(chartArea1);
            List<Goal> goals = dbmanager.RetrieveGoals();

            List<Portfolio> portfolios = dbmanager.RetrievePortfolios();
            DateTime Oldest = portfolios[0].OldestAccountDate();

            DateTime x1 = Oldest;
            var s1 = new Series("Total Funds");
            s1.ChartType = SeriesChartType.Column;
            while (x1 <= DateTime.Now)
            {
                double y = portfolios[0].TotalBalance(x1);
                s1.Points.AddXY(x1, y);
                x1 = x1.AddMonths(1);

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
    }
}
