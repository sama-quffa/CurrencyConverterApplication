namespace CurrencyConverterApp
{
    partial class HistoryForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbCurrency = new ComboBox();
            dtpFromDate = new DateTimePicker();
            dtpToDate = new DateTimePicker();
            btnShowChart = new Button();
            chartHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblDays = new Label();
            lblMin = new Label();
            lblMax = new Label();
            lblAverage = new Label();
            ((System.ComponentModel.ISupportInitialize)chartHistory).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 47);
            label1.Name = "label1";
            label1.Size = new Size(42, 17);
            label1.TabIndex = 0;
            label1.Text = "العملة";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateBlue;
            label2.Location = new Point(209, 9);
            label2.Name = "label2";
            label2.Size = new Size(192, 20);
            label2.TabIndex = 1;
            label2.Text = "التحليل التاريخي مقابل الدولار";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(364, 44);
            label3.Name = "label3";
            label3.Size = new Size(54, 17);
            label3.TabIndex = 2;
            label3.Text = "من تاريخ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(363, 80);
            label4.Name = "label4";
            label4.Size = new Size(55, 17);
            label4.TabIndex = 3;
            label4.Text = "إلى تاريخ";
            // 
            // cmbCurrency
            // 
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Location = new Point(23, 44);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(121, 23);
            cmbCurrency.TabIndex = 4;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(198, 44);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(159, 23);
            dtpFromDate.TabIndex = 5;
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(198, 80);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(159, 23);
            dtpToDate.TabIndex = 6;
            // 
            // btnShowChart
            // 
            btnShowChart.BackColor = Color.DarkOrchid;
            btnShowChart.FlatStyle = FlatStyle.Flat;
            btnShowChart.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowChart.ForeColor = Color.White;
            btnShowChart.Location = new Point(23, 72);
            btnShowChart.Name = "btnShowChart";
            btnShowChart.Size = new Size(121, 31);
            btnShowChart.TabIndex = 7;
            btnShowChart.Text = "عرض الرسم";
            btnShowChart.UseVisualStyleBackColor = false;
            btnShowChart.Click += btnShowChart_Click;
            // 
            // chartHistory
            // 
            chartArea3.AxisX.Interval = 1D;
            chartArea3.Name = "ChartArea1";
            chartHistory.ChartAreas.Add(chartArea3);
            legend3.Enabled = false;
            legend3.Name = "Legend1";
            chartHistory.Legends.Add(legend3);
            chartHistory.Location = new Point(12, 141);
            chartHistory.Name = "chartHistory";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.IsXValueIndexed = true;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartHistory.Series.Add(series3);
            chartHistory.Size = new Size(440, 184);
            chartHistory.TabIndex = 8;
            chartHistory.Text = "chart1";
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDays.ForeColor = Color.DarkSlateBlue;
            lblDays.Location = new Point(328, 340);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(74, 17);
            lblDays.TabIndex = 9;
            lblDays.Text = "عدد الأيام: 0";
            lblDays.Click += lblDays_Click;
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblMin.ForeColor = Color.DarkSlateBlue;
            lblMin.Location = new Point(209, 340);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(76, 17);
            lblMin.TabIndex = 10;
            lblMin.Text = "أدنى سعر: 0";
            lblMin.Click += lblMin_Click;
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblMax.ForeColor = Color.DarkSlateBlue;
            lblMax.Location = new Point(68, 340);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(77, 17);
            lblMax.TabIndex = 11;
            lblMax.Text = "أعلى سعر: 0";
            lblMax.ChangeUICues += lblMax_ChangeUICues;
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAverage.ForeColor = Color.DarkSlateBlue;
            lblAverage.Location = new Point(185, 357);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(119, 17);
            lblAverage.TabIndex = 12;
            lblAverage.Text = "المتوسط الحسابي: 0";
            lblAverage.Click += lblAverage_Click;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 394);
            Controls.Add(lblAverage);
            Controls.Add(lblMax);
            Controls.Add(lblMin);
            Controls.Add(lblDays);
            Controls.Add(chartHistory);
            Controls.Add(btnShowChart);
            Controls.Add(dtpToDate);
            Controls.Add(dtpFromDate);
            Controls.Add(cmbCurrency);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.DarkSlateBlue;
            Name = "HistoryForm";
            RightToLeft = RightToLeft.Yes;
            Text = "HistoryForm";
            ((System.ComponentModel.ISupportInitialize)chartHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbCurrency;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Button btnShowChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistory;
        private Label lblDays;
        private Label lblMin;
        private Label lblMax;
        private Label lblAverage;
    }
}