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
    public partial class FavoritesForm : Form
    {
        // الاحتفاظ بمرجع للشاشة الرئيسية
        private MainForm mainForm;

        // هان بنستقبل الشاشة الرئيسية عشان نستخدامها في فتح شاشة التحويل عند اختيار زوج من المفضلة
        public FavoritesForm(MainForm mainForm)
        {
            InitializeComponent();
            // استلام الشاشة الرئيسية وحفظها لاستخدامها في التنقل بين الشاشات
            this.mainForm = mainForm;

            GridFavorites.AllowUserToAddRows = false;//منع إنشاء صف فارغ في نهاية جدول المفضلة
            GridFavorites.ReadOnly = true;//منع تعديل بيانات العملات مباشرة داخل الجدول
            GridFavorites.AllowUserToDeleteRows = false;//منع حذف الصفوف مباشرة من الجدول

            //إنشاء العمود الأول لعرض العملة المصدر
            GridFavorites.Columns.Add("colFrom", "من عملة");

            //إنشاء العمود الثاني لعرض العملة الهدف
            GridFavorites.Columns.Add("colTo", "إلى عملة");

            //هان بدي أخلي العمودين يملآن عرض الجدول بالتساوي
            GridFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // توسيط عناوين الأعمدة
            GridFavorites.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //وهان بدي أخلي رموز العملات في الوسط داخل خلايا الجدول 
            GridFavorites.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //المرور على أزواج العملات المخزنة في قائمة المفضلة
            foreach (var favorite in FavoriteService.favorites)
            {
                //إضافة العملة المصدر والعملة الهدف إلى صف في الجدول
                GridFavorites.Rows.Add(favorite.Item1, favorite.Item2);
            }
        }

        private void GridFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnUseFavorite_Click(object sender, EventArgs e)
        {
            //نتأكد من اختيار صف من جدول المفضلة
            if (GridFavorites.CurrentRow == null)
                return;

            //فتح شاشة التحويل باستخدام العملتين الموجودتين في الصف المحدد
            //استدعينا الدالة الموجودة في MainForm ووظيفتها فتح شاشة تحويل العملات
            mainForm.OpenConvertForm
             (

                GridFavorites.CurrentRow.Cells[0].Value?.ToString() ?? "",
                GridFavorites.CurrentRow.Cells[1].Value?.ToString() ?? ""
             );
        }

        private void btnDeleteFavorite_Click(object sender, EventArgs e)
        {
            //نتأكد من إختيار الصف
            if (GridFavorites.CurrentRow == null) return;

            //هان نحذف زوج العملات من قائمة المفضلة
            FavoriteService.favorites.RemoveAt(GridFavorites.CurrentRow.Index);

            //وهان نحذف الصف من الجدول
            GridFavorites.Rows.RemoveAt(GridFavorites.CurrentRow.Index);
        }

        private void GridFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //RowIndex رقم الصف الذي نقر عليه المستخدم
            //يعني ذا كانت القيمة أقل من صفر، فهذا يعني أن النقر كان على عنوان العمود وليس على صف بيانات
            if (e.RowIndex < 0) return;

            // الحصول على العملة المصدر والعملة الهدف من الصف إلي تم النقر عليهم مرتين
            string fromCurrency = GridFavorites.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
            string toCurrency = GridFavorites.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";

            // فتح شاشة التحويل وتحديد العملتين إلي اختارهم المستخدم
            //يرسل العملتين إلى الدالة الموجودة في MainForm التي تفتح شاشة التحويل وتحدد العملات تلقائي
            mainForm.OpenConvertForm(fromCurrency, toCurrency);
        }
    }
}
