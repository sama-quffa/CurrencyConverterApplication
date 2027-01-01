namespace CurrencyConverterApp
{
    partial class FavoritesForm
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
            btnUseFavorite = new Button();
            btnDeleteFavorite = new Button();
            GridFavorites = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)GridFavorites).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(231, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(130, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "التحويلات المفضلة";
            // 
            // btnUseFavorite
            // 
            btnUseFavorite.BackColor = Color.DarkOrchid;
            btnUseFavorite.FlatStyle = FlatStyle.Flat;
            btnUseFavorite.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUseFavorite.ForeColor = Color.White;
            btnUseFavorite.Location = new Point(217, 85);
            btnUseFavorite.Name = "btnUseFavorite";
            btnUseFavorite.Size = new Size(144, 35);
            btnUseFavorite.TabIndex = 1;
            btnUseFavorite.Text = "استخدام الزوج";
            btnUseFavorite.UseVisualStyleBackColor = false;
            btnUseFavorite.Click += btnUseFavorite_Click;
            // 
            // btnDeleteFavorite
            // 
            btnDeleteFavorite.BackColor = Color.DarkOrchid;
            btnDeleteFavorite.FlatStyle = FlatStyle.Flat;
            btnDeleteFavorite.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteFavorite.ForeColor = Color.White;
            btnDeleteFavorite.Location = new Point(56, 85);
            btnDeleteFavorite.Name = "btnDeleteFavorite";
            btnDeleteFavorite.Size = new Size(144, 35);
            btnDeleteFavorite.TabIndex = 2;
            btnDeleteFavorite.Text = "حذف المحدد";
            btnDeleteFavorite.UseVisualStyleBackColor = false;
            btnDeleteFavorite.Click += btnDeleteFavorite_Click;
            // 
            // GridFavorites
            // 
            GridFavorites.AllowUserToAddRows = false;
            GridFavorites.AllowUserToDeleteRows = false;
            GridFavorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridFavorites.Location = new Point(40, 141);
            GridFavorites.Name = "GridFavorites";
            GridFavorites.ReadOnly = true;
            GridFavorites.Size = new Size(321, 153);
            GridFavorites.TabIndex = 3;
            GridFavorites.CellContentClick += GridFavorites_CellContentClick;
            GridFavorites.CellDoubleClick += GridFavorites_CellDoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateBlue;
            label1.Location = new Point(144, 316);
            label1.Name = "label1";
            label1.Size = new Size(217, 17);
            label1.TabIndex = 4;
            label1.Text = "انقر نقراً مزدوجاً على الصف نقراً مزدوجاً";
            // 
            // FavoritesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(446, 439);
            Controls.Add(label1);
            Controls.Add(GridFavorites);
            Controls.Add(btnDeleteFavorite);
            Controls.Add(btnUseFavorite);
            Controls.Add(lblTitle);
            Name = "FavoritesForm";
            RightToLeft = RightToLeft.Yes;
            Text = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)GridFavorites).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnUseFavorite;
        private Button btnDeleteFavorite;
        private DataGridView GridFavorites;
        private Label label1;
    }
}