namespace CurrencyConverterApp
{
    partial class MainForm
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
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnHistory = new Button();
            btnFavorites = new Button();
            btnConvert = new Button();
            btnRates = new Button();
            btnHome = new Button();
            btnMenu = new Button();
            pnlContent = new Panel();
            lblDescription = new Label();
            lblInstruction = new Label();
            lblWelcome = new Label();
            lblTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.MediumPurple;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnHistory);
            pnlSidebar.Controls.Add(btnFavorites);
            pnlSidebar.Controls.Add(btnConvert);
            pnlSidebar.Controls.Add(btnRates);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(btnMenu);
            pnlSidebar.Dock = DockStyle.Right;
            pnlSidebar.Location = new Point(416, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(190, 441);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.MediumPurple;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(9, 360);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(169, 40);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "تسجيل الخروج";
            btnLogout.TextAlign = ContentAlignment.MiddleRight;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.MediumPurple;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(9, 302);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(169, 40);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "التحليل التاريخي";
            btnHistory.TextAlign = ContentAlignment.MiddleRight;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnFavorites
            // 
            btnFavorites.BackColor = Color.MediumPurple;
            btnFavorites.FlatAppearance.BorderSize = 0;
            btnFavorites.FlatStyle = FlatStyle.Flat;
            btnFavorites.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavorites.ForeColor = Color.White;
            btnFavorites.Location = new Point(9, 244);
            btnFavorites.Name = "btnFavorites";
            btnFavorites.Size = new Size(169, 40);
            btnFavorites.TabIndex = 4;
            btnFavorites.Text = "المفضلة";
            btnFavorites.TextAlign = ContentAlignment.MiddleRight;
            btnFavorites.UseVisualStyleBackColor = false;
            btnFavorites.Click += btnFavorites_Click;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.MediumPurple;
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(9, 187);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(169, 40);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "تحويل العملات";
            btnConvert.TextAlign = ContentAlignment.MiddleRight;
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnRates
            // 
            btnRates.BackColor = Color.MediumPurple;
            btnRates.FlatAppearance.BorderSize = 0;
            btnRates.FlatStyle = FlatStyle.Flat;
            btnRates.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRates.ForeColor = Color.White;
            btnRates.Location = new Point(9, 128);
            btnRates.Name = "btnRates";
            btnRates.Size = new Size(169, 40);
            btnRates.TabIndex = 2;
            btnRates.Text = "أسعار العملات";
            btnRates.TextAlign = ContentAlignment.MiddleRight;
            btnRates.UseVisualStyleBackColor = false;
            btnRates.Click += btnRates_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.MediumPurple;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(9, 68);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(169, 40);
            btnHome.TabIndex = 1;
            btnHome.Text = "الرئيسية";
            btnHome.TextAlign = ContentAlignment.MiddleRight;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.MediumPurple;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(18, 22);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(160, 40);
            btnMenu.TabIndex = 0;
            btnMenu.Text = "القائمة";
            btnMenu.TextAlign = ContentAlignment.MiddleRight;
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.Lavender;
            pnlContent.Controls.Add(lblDescription);
            pnlContent.Controls.Add(lblInstruction);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(lblTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.ForeColor = Color.DarkSlateBlue;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(416, 441);
            pnlContent.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblDescription.ForeColor = Color.DarkSlateBlue;
            lblDescription.Location = new Point(71, 198);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(329, 20);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "إدارة أسعار الصرف و تحويل العملاء و تحليلها تاريخياً ";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.DarkSlateBlue;
            lblInstruction.Location = new Point(149, 244);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(251, 21);
            lblInstruction.TabIndex = 4;
            lblInstruction.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            lblInstruction.Click += lblInstruction_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblWelcome.ForeColor = Color.DarkSlateBlue;
            lblWelcome.Location = new Point(122, 143);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(278, 25);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "مرحباً بك في نظام تحويل العملات ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(179, 85);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(221, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "نظام تحويل العملات ";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(606, 441);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "MainForm";
            Text = "Currency Converter Application";
            pnlSidebar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Button btnMenu;
        private Button btnConvert;
        private Button btnRates;
        private Button btnHome;
        private Button btnLogout;
        private Button btnHistory;
        private Button btnFavorites;
        private Label lblTitle;
        private Label lblInstruction;
        private Label lblDescription;
        private Label lblWelcome;
        
    }
}