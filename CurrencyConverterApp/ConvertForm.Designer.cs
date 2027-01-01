namespace CurrencyConverterApp
{
    partial class ConvertForm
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
            lblTitle = new Label();
            lblLatestDate = new Label();
            label1 = new Label();
            cmbFrom = new ComboBox();
            cmbTo = new ComboBox();
            label2 = new Label();
            numAmount = new NumericUpDown();
            btnSwap = new Button();
            txtResult = new TextBox();
            label3 = new Label();
            lblResult = new Label();
            btnAddFavorite = new Button();
            btnConvert = new Button();
            lblUnitRate = new Label();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(194, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(104, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "تحويل العملات";
            // 
            // lblLatestDate
            // 
            lblLatestDate.AutoSize = true;
            lblLatestDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLatestDate.ForeColor = Color.DarkSlateBlue;
            lblLatestDate.Location = new Point(114, 53);
            lblLatestDate.Name = "lblLatestDate";
            lblLatestDate.Size = new Size(116, 17);
            lblLatestDate.TabIndex = 1;
            lblLatestDate.Text = ": أحدث تاريخ للأسعار";
            lblLatestDate.Click += lblLatestDate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(291, 92);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 2;
            label1.Text = "من عملة";
            // 
            // cmbFrom
            // 
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(73, 89);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.RightToLeft = RightToLeft.Yes;
            cmbFrom.Size = new Size(212, 23);
            cmbFrom.TabIndex = 3;
            cmbFrom.SelectedIndexChanged += cmbFrom_SelectedIndexChanged;
            // 
            // cmbTo
            // 
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(73, 218);
            cmbTo.Name = "cmbTo";
            cmbTo.RightToLeft = RightToLeft.Yes;
            cmbTo.Size = new Size(212, 23);
            cmbTo.TabIndex = 4;
            cmbTo.SelectedIndexChanged += cmbTo_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(291, 131);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 2;
            label2.Text = "المبلغ";
            // 
            // numAmount
            // 
            numAmount.Location = new Point(73, 131);
            numAmount.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.RightToLeft = RightToLeft.Yes;
            numAmount.Size = new Size(212, 23);
            numAmount.TabIndex = 5;
            numAmount.ValueChanged += numAmount_ValueChanged;
            // 
            // btnSwap
            // 
            btnSwap.BackColor = Color.DarkOrchid;
            btnSwap.FlatStyle = FlatStyle.Flat;
            btnSwap.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSwap.ForeColor = Color.White;
            btnSwap.Location = new Point(73, 165);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(212, 36);
            btnSwap.TabIndex = 6;
            btnSwap.Text = "تبديل العملات";
            btnSwap.UseVisualStyleBackColor = false;
            btnSwap.Click += btnSwap_Click;
            // 
            // txtResult
            // 
            txtResult.BackColor = Color.White;
            txtResult.Location = new Point(73, 258);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.RightToLeft = RightToLeft.Yes;
            txtResult.Size = new Size(212, 23);
            txtResult.TabIndex = 7;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(291, 221);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 8;
            label3.Text = "إلى عملة";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(291, 261);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(123, 20);
            lblResult.TabIndex = 9;
            lblResult.Text = "المبلغ بعد التحويل";
            lblResult.Click += lblResult_Click;
            // 
            // btnAddFavorite
            // 
            btnAddFavorite.BackColor = Color.DarkOrchid;
            btnAddFavorite.FlatStyle = FlatStyle.Flat;
            btnAddFavorite.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddFavorite.ForeColor = Color.White;
            btnAddFavorite.Location = new Point(181, 296);
            btnAddFavorite.Name = "btnAddFavorite";
            btnAddFavorite.Size = new Size(148, 34);
            btnAddFavorite.TabIndex = 10;
            btnAddFavorite.Text = "إضافة للمفضلة";
            btnAddFavorite.UseVisualStyleBackColor = false;
            btnAddFavorite.Click += btnAddFavorite_Click;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.DarkOrchid;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(73, 296);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(102, 34);
            btnConvert.TabIndex = 11;
            btnConvert.Text = "تحويل";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // lblUnitRate
            // 
            lblUnitRate.AutoSize = true;
            lblUnitRate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUnitRate.ForeColor = Color.DarkBlue;
            lblUnitRate.Location = new Point(157, 343);
            lblUnitRate.Name = "lblUnitRate";
            lblUnitRate.Size = new Size(0, 17);
            lblUnitRate.TabIndex = 12;
            // 
            // ConvertForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 378);
            Controls.Add(lblUnitRate);
            Controls.Add(btnConvert);
            Controls.Add(btnAddFavorite);
            Controls.Add(lblResult);
            Controls.Add(label3);
            Controls.Add(txtResult);
            Controls.Add(btnSwap);
            Controls.Add(numAmount);
            Controls.Add(cmbTo);
            Controls.Add(cmbFrom);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblLatestDate);
            Controls.Add(lblTitle);
            Name = "ConvertForm";
            RightToLeft = RightToLeft.No;
            Text = "ConvertForm";
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblLatestDate;
        private Label label1;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Label label2;
        private NumericUpDown numAmount;
        private Button btnSwap;
        private TextBox txtResult;
        private Label label3;
        private Label lblResult;
        private Button btnAddFavorite;
        private Button btnConvert;
        private Label lblUnitRate;
    }
}