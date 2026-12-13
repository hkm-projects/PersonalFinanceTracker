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
            combo_ChooseGoal = new ComboBox();
            lbl_GoalPredict = new Label();
            lbl_averageChange = new Label();
            label2 = new Label();
            txt_additionalMonthly = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // btn_Goals
            // 
            btn_Goals.Location = new Point(28, 23);
            btn_Goals.Name = "btn_Goals";
            btn_Goals.Size = new Size(169, 34);
            btn_Goals.TabIndex = 0;
            btn_Goals.Text = "View Goals";
            btn_Goals.UseVisualStyleBackColor = true;
            btn_Goals.Click += btn_Goals_Click;
            // 
            // btn_Portfolios
            // 
            btn_Portfolios.Location = new Point(203, 23);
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
            chart1.Location = new Point(20, 195);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(1114, 681);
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
            // combo_ChooseGoal
            // 
            combo_ChooseGoal.FormattingEnabled = true;
            combo_ChooseGoal.Items.AddRange(new object[] { "Choose goal" });
            combo_ChooseGoal.Location = new Point(28, 70);
            combo_ChooseGoal.Name = "combo_ChooseGoal";
            combo_ChooseGoal.Size = new Size(169, 33);
            combo_ChooseGoal.TabIndex = 4;
            combo_ChooseGoal.SelectedIndexChanged += combo_ChooseGoal_SelectedIndexChanged;
            // 
            // lbl_GoalPredict
            // 
            lbl_GoalPredict.AutoSize = true;
            lbl_GoalPredict.Location = new Point(225, 70);
            lbl_GoalPredict.Name = "lbl_GoalPredict";
            lbl_GoalPredict.Size = new Size(0, 25);
            lbl_GoalPredict.TabIndex = 5;
            // 
            // lbl_averageChange
            // 
            lbl_averageChange.AutoSize = true;
            lbl_averageChange.Location = new Point(378, 28);
            lbl_averageChange.Name = "lbl_averageChange";
            lbl_averageChange.Size = new Size(213, 25);
            lbl_averageChange.TabIndex = 6;
            lbl_averageChange.Text = "Average Monthly Change";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 128);
            label2.Name = "label2";
            label2.Size = new Size(331, 25);
            label2.TabIndex = 7;
            label2.Text = "How much more can you save monthly?";
            // 
            // txt_additionalMonthly
            // 
            txt_additionalMonthly.Location = new Point(378, 128);
            txt_additionalMonthly.Name = "txt_additionalMonthly";
            txt_additionalMonthly.Size = new Size(150, 31);
            txt_additionalMonthly.TabIndex = 8;
            txt_additionalMonthly.Text = "0";
            // 
            // button1
            // 
            button1.Location = new Point(534, 128);
            button1.Name = "button1";
            button1.Size = new Size(108, 34);
            button1.TabIndex = 9;
            button1.Text = "Recalculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 903);
            Controls.Add(button1);
            Controls.Add(txt_additionalMonthly);
            Controls.Add(label2);
            Controls.Add(lbl_averageChange);
            Controls.Add(lbl_GoalPredict);
            Controls.Add(combo_ChooseGoal);
            Controls.Add(btn_refresh);
            Controls.Add(chart1);
            Controls.Add(btn_Portfolios);
            Controls.Add(btn_Goals);
            Name = "HomePage";
            Text = "HomePage";
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Goals;
        private Button btn_Portfolios;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Button btn_refresh;
        private ComboBox combo_ChooseGoal;
        private Label lbl_GoalPredict;
        private Label lbl_averageChange;
        private Label label2;
        private TextBox txt_additionalMonthly;
        private Button button1;
    }
}