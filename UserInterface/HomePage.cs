using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinanceTrackerV2._1.UserInterface
{
    public partial class HomePage : Form
    {
        GoalsDisplayForm gdform = null;
        PortfolioDetailsForm pform = null;
        public HomePage()
        {
            InitializeComponent();
            gdform = new GoalsDisplayForm(this);
            pform = new PortfolioDetailsForm(this);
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
    }
}
