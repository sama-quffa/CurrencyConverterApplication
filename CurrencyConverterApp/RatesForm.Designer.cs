namespace CurrencyConverterApp
{
    partial class RatesForm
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
            GridRates = new DataGridView();
            lblTitle = new Label();
            btnImport = new Button();
            cmbDate = new ComboBox();
            lblDate = new Label();
            lblCurrencyCount = new Label();
            ((System.ComponentModel.ISupportInitialize)GridRates).BeginInit();
            SuspendLayout();
            // 
            // GridRates
            // 
            GridRates.AllowUserToAddRows = false;
            GridRates.AllowUserToDeleteRows = false;
            GridRates.AllowUserToResizeRows = false;
            GridRates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridRates.Location = new Point(46, 91);
            GridRates.Name = "GridRates";
            GridRates.ReadOnly = true;
            GridRates.RightToLeft = RightToLeft.Yes;
            GridRates.Size = new Size(339, 323);
            GridRates.TabIndex = 0;
            GridRates.CellContentClick += GridRates_CellContentClick;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(235, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.RightToLeft = RightToLeft.No;
            lblTitle.Size = new Size(150, 21);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "أسعار العملات اليومية";
            // 
            // btnImport
            // 
            btnImport.BackColor = Color.DarkOrchid;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImport.ForeColor = Color.White;
            btnImport.Location = new Point(46, 42);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(129, 33);
            btnImport.TabIndex = 2;
            btnImport.Text = "إستيراد ملف الأسعار";
            btnImport.UseVisualStyleBackColor = false;
            btnImport.Click += btnImport_Click;
            // 
            // cmbDate
            // 
            cmbDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDate.FormattingEnabled = true;
            cmbDate.Location = new Point(215, 49);
            cmbDate.Name = "cmbDate";
            cmbDate.Size = new Size(121, 23);
            cmbDate.TabIndex = 3;
            cmbDate.SelectedIndexChanged += cmbDate_SelectedIndexChanged;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(342, 48);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(48, 20);
            lblDate.TabIndex = 4;
            lblDate.Text = "التاريخ";
            lblDate.Click += lblDate_Click;
            // 
            // lblCurrencyCount
            // 
            lblCurrencyCount.AutoSize = true;
            lblCurrencyCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCurrencyCount.Location = new Point(276, 417);
            lblCurrencyCount.Name = "lblCurrencyCount";
            lblCurrencyCount.Size = new Size(90, 17);
            lblCurrencyCount.TabIndex = 5;
            lblCurrencyCount.Text = "عدد العملات: 0";
            // 
            // RatesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 443);
            Controls.Add(lblCurrencyCount);
            Controls.Add(lblDate);
            Controls.Add(cmbDate);
            Controls.Add(btnImport);
            Controls.Add(lblTitle);
            Controls.Add(GridRates);
            Name = "RatesForm";
            RightToLeft = RightToLeft.Yes;
            Text = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)GridRates).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView GridRates;
        private Label lblTitle;
        private Button btnImport;
        private ComboBox cmbDate;
        private Label lblDate;
        private Label lblCurrencyCount;
    }
}