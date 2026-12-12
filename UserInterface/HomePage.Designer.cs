namespace FinanceTrackerV2._1.UserInterface
{
    partial class HomePage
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            btn_Goals = new Button();
            btn_Portfolios = new Button();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btn_refresh = new Button();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // btn_Goals
            // 
            btn_Goals.Location = new Point(28, 23);
            btn_Goals.Name = "btn_Goals";
            btn_Goals.Size = new Size(112, 34);
            btn_Goals.TabIndex = 0;
            btn_Goals.Text = "View Goals";
            btn_Goals.UseVisualStyleBackColor = true;
            btn_Goals.Click += btn_Goals_Click;
            // 
            // btn_Portfolios
            // 
            btn_Portfolios.Location = new Point(146, 23);
            btn_Portfolios.Name = "btn_Portfolios";
            btn_Portfolios.Size = new Size(169, 34);
            btn_Portfolios.TabIndex = 1;
            btn_Portfolios.Text = "View Portfolio";
            btn_Portfolios.UseVisualStyleBackColor = true;
            btn_Portfolios.Click += btn_Portfolios_Click;
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(28, 77);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(1114, 651);
            chart1.TabIndex = 2;
            chart1.Text = "chart1";
            // 
            // btn_refresh
            // 
            btn_refresh.Location = new Point(1019, 23);
            btn_refresh.Name = "btn_refresh";
            btn_refresh.Size = new Size(112, 34);
            btn_refresh.TabIndex = 3;
            btn_refresh.Text = "Refresh";
            btn_refresh.UseVisualStyleBackColor = true;
            btn_refresh.Click += btn_refresh_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 740);
            Controls.Add(btn_refresh);
            Controls.Add(chart1);
            Controls.Add(btn_Portfolios);
            Controls.Add(btn_Goals);
            Name = "HomePage";
            Text = "HomePage";
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Goals;
        private Button btn_Portfolios;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Button btn_refresh;
    }
}