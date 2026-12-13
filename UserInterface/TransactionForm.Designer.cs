namespace FinanceTrackerV2._1.UserInterface
{
    partial class TransactionForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btn_cancel = new Button();
            btn_submit = new Button();
            dt_date = new DateTimePicker();
            txt_name = new TextBox();
            txt_amount = new TextBox();
            combo_category = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 75);
            label1.Name = "label1";
            label1.Size = new Size(49, 25);
            label1.TabIndex = 0;
            label1.Text = "Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 123);
            label2.Name = "label2";
            label2.Size = new Size(539, 50);
            label2.TabIndex = 1;
            label2.Text = "Amount \r\n(Enter a positive value for income or a negative value for expenses)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 26);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 2;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 201);
            label4.Name = "label4";
            label4.Size = new Size(84, 25);
            label4.TabIndex = 3;
            label4.Text = "Category";
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.Red;
            btn_cancel.ForeColor = Color.White;
            btn_cancel.Location = new Point(29, 377);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(112, 34);
            btn_cancel.TabIndex = 4;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_submit
            // 
            btn_submit.Location = new Point(177, 377);
            btn_submit.Name = "btn_submit";
            btn_submit.Size = new Size(112, 34);
            btn_submit.TabIndex = 5;
            btn_submit.Text = "Submit";
            btn_submit.UseVisualStyleBackColor = true;
            btn_submit.Click += btn_submit_Click;
            // 
            // dt_date
            // 
            dt_date.Location = new Point(139, 75);
            dt_date.Name = "dt_date";
            dt_date.Size = new Size(308, 31);
            dt_date.TabIndex = 6;
            // 
            // txt_name
            // 
            txt_name.Location = new Point(139, 26);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(308, 31);
            txt_name.TabIndex = 7;
            // 
            // txt_amount
            // 
            txt_amount.Location = new Point(139, 120);
            txt_amount.Name = "txt_amount";
            txt_amount.Size = new Size(308, 31);
            txt_amount.TabIndex = 8;
            // 
            // combo_category
            // 
            combo_category.FormattingEnabled = true;
            combo_category.Items.AddRange(new object[] { "Income", "Housing", "Utilities", "Subscriptions", "Food", "Transport", "Entertainment", "Education" });
            combo_category.Location = new Point(139, 201);
            combo_category.Name = "combo_category";
            combo_category.Size = new Size(308, 33);
            combo_category.TabIndex = 9;
            combo_category.SelectedIndexChanged += combo_category_SelectedIndexChanged;
            // 
            // TransactionForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(575, 450);
            Controls.Add(combo_category);
            Controls.Add(txt_amount);
            Controls.Add(txt_name);
            Controls.Add(dt_date);
            Controls.Add(btn_submit);
            Controls.Add(btn_cancel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "TransactionForm";
            Text = "TransactionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btn_cancel;
        private Button btn_submit;
        private DateTimePicker dt_date;
        private TextBox txt_name;
        private TextBox txt_amount;
        private ComboBox combo_category;
    }
}