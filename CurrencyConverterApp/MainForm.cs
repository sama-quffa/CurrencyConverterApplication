using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (pnlSidebar.Width == 190)
            {
                pnlSidebar.Width = 60;
            }
            else
            {
                pnlSidebar.Width = 190;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            // إعادة عرض عناصر الصفحة الرئيسية داخل منطقة المحتوى
            pnlContent.Controls.Clear();

            pnlContent.Controls.Add(lblTitle);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(lblDescription);
            pnlContent.Controls.Add(lblInstruction);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            RatesForm ratesForm = new RatesForm();

            ratesForm.TopLevel = false;
            ratesForm.FormBorderStyle = FormBorderStyle.None;
            ratesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(ratesForm);

            ratesForm.Show();
        }

        private void lblInstruction_Click(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            ConvertForm convertForm = new ConvertForm();
            convertForm.TopLevel = false;
            convertForm.FormBorderStyle = FormBorderStyle.None;
            convertForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(convertForm);
            convertForm.Show();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            //تمرير الشاشة الرئيسية الحالية إلى شاشة المفضلة باستخدام this
            FavoritesForm favoritesForm = new FavoritesForm(this);

            favoritesForm.TopLevel = false;
            favoritesForm.FormBorderStyle = FormBorderStyle.None;
            favoritesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(favoritesForm);
            favoritesForm.Show();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            HistoryForm historyForm = new HistoryForm();

            historyForm.TopLevel = false;
            historyForm.FormBorderStyle = FormBorderStyle.None;
            historyForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(historyForm);
            historyForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // مسح قائمة العملات المفضلة عند تسجيل الخروج
            FavoriteService.favorites.Clear();

            // فتح شاشة تسجيل الدخول
            Form1 loginForm = new Form1();
            loginForm.Show();

            // إغلاق الشاشة الرئيسية
            this.Close();
        }
        
        //الدالة هادي بتنقل المستخدم من شاشة المفضلة إلى شاشة التحويل، وبتعرض له زوج العملات الذي اختاره مباشرة
        // فتح شاشة التحويل وعرض زوج العملات القادم من المفضلة
        public void OpenConvertForm(string fromCurrency, string toCurrency)
        {
            pnlContent.Controls.Clear();

            ConvertForm convertForm = new ConvertForm();

            convertForm.TopLevel = false;
            convertForm.FormBorderStyle = FormBorderStyle.None;
            convertForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(convertForm);//إضافة شاشة التحويل إلى مساحة المحتوى إلي هي pnlContent
            convertForm.Show();

            // تحديد العملتين وتنفيذ عملية التحويل
            convertForm.SetCurrencies(fromCurrency, toCurrency);
        }
    }
}
