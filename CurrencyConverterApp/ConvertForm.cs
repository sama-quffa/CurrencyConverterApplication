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
    public partial class ConvertForm : Form
    {
        // تخزين أرشيف أسعار العملات وأحدث بيانات متاحة لاستخدامها في التحويل
        private SortedList<DateTime, CurrencyData> ratesArchive;
        private CurrencyData latestData;

        //تحديد عملتي التحويل من شاشة المفضلة وإعادة حساب الناتج
        public void SetCurrencies(string fromCurrency, string toCurrency)
        {
            cmbFrom.SelectedItem = fromCurrency;//تحديد العملة المصدر في القائمة الأولى
            cmbTo.SelectedItem = toCurrency;// تحديد العملة الهدف في القائمة الثانية

            //تنفيذ عملية التحويل بعد تحديد العملتين
            btnConvert_Click(this, EventArgs.Empty);
        }
        public ConvertForm()
        {
            InitializeComponent();

            // تحميل أرشيف أسعار العملات
            // أنشأنا كائن من الواجهة ICurrencyService لاستدعاء دالة تحميل الأسعار وبعدها خزنا البيانات في SortedList
            ICurrencyService service = new CurrencyService();
            ratesArchive = service.LoadRates();

            // تحديد أحدث بيانات متاحة
            //هان تحققنا من وجود بيانات 
            if (ratesArchive.Count > 0)
            {
                //حددنا آخر عنصر باعتباره أحدث بيانات متاحة
                latestData = ratesArchive.Values[ratesArchive.Count - 1];

                // عرض أحدث تاريخ للأسعار
                lblLatestDate.Text = "أحدث تاريخ للأسعار: " + latestData.Date.ToString("dd-MM-yyyy");

                //استخدمنا foreach للمرور على مفاتيح قاموس أسعار العملات الموجود في أحدث بيانات
                foreach (string currencyCode in latestData.Rates.Keys)
                {
                    //أضفنا رموز العملات إلى القائمتين (من عملة و إلى عملة) 
                    cmbFrom.Items.Add(currencyCode);
                    cmbTo.Items.Add(currencyCode);
                }

                //في if نتحقق من وجود عملات 
                if (cmbFrom.Items.Count > 0)
                {
                    //تحديد أول عملة في كل قائمة
                    cmbFrom.SelectedIndex = 0;
                    cmbTo.SelectedIndex = 0;
                }
            }
        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }
        private void lblResult_Click(object sender, EventArgs e)
        {

        }
        private void btnConvert_Click(object sender, EventArgs e)
        {
            // التحقق من اختيار العملتين
            if (cmbFrom.SelectedIndex == -1 || cmbTo.SelectedIndex == -1)
                return;

            // هان بدنا نحصل على رمز العملة المصدر والعملة الهدف
            string fromCurrency = cmbFrom.Text;
            string toCurrency = cmbTo.Text;

            // هان بدنا نحصل على المبلغ إلي يدخله المستخدم
            decimal amount = numAmount.Value;

            // جلب سعر العملة المصدر والعملة الهدف من أحدث بيانات أسعار العملات
            decimal fromRate = latestData.Rates[fromCurrency];
            decimal toRate = latestData.Rates[toCurrency];

            //هان بدنا نحسب الناتج بإستخدام معادلة التحويل
            //الناتج=المبلغ×(سعر العملة الهدف ÷ سعر العملة المصدر)
            decimal result = amount * (toRate / fromRate);

            // عرض نتيجة التحويل
            //إستخدمنا ToString لتحويل القيمة الرقمية إلى نص
            txtResult.Text = result.ToString("F4");

            // حساب سعر وحدة واحدة من العملة المصدر بالعملة الهدف
            //نقسم سعر العملة الهدف على سعر العملة المصدر
            decimal unitRate = toRate / fromRate;
            // عرض سعر الوحدة على الشاشة مع رموز العملتين
            lblUnitRate.Text = "1 " + fromCurrency + " = " + (unitRate * 1).ToString("F6") + " " + toCurrency;
        }

        private void lblLatestDate_Click(object sender, EventArgs e)
        {

        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            //حفظ العملة المصدر داخل temp حتى ما نفقدها لما نغير القيم
            //ولو بدّلنا القيم مباشرةً بدون متغير مؤقت رح نفقد قيمة العملة المصدر القديمة
            string temp = cmbFrom.Text;
            //وضع العملة الهدف مكان العملة المصدر
            cmbFrom.Text = cmbTo.Text;
            //وضع العملة المصدر القديمة مكان العملة الهدف
            cmbTo.Text = temp;

            // إعادة حساب الناتج بعد تبديل العملات
            // هان استدعينا حدث زر التحويل حتى يعيد الحساب باستخدام العملتين بعد تبديل العملات
            btnConvert_Click(sender, e);
        }

        //يعني لما المستخدم يغيّر المبلغ،نستدعي كود زر التحويل مرة ثانية حتى نحسب الناتج بالمبلغ الجديد
        private void numAmount_ValueChanged(object sender, EventArgs e)
        {
            btnConvert_Click(sender, e);
        }

        //لما المستخدم يختار عملة هدف مختلفة بنستدعي كود التحويل مرة ثانية حتى تتحدث النتيجة تلقائياً
        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnConvert_Click(sender, e);
        }

        //لما المستخدم يختار عملة مصدر مختلفة بنستدعي كود التحويل مرة ثانية حتى تتحدث النتيجة تلقائياً
        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnConvert_Click(sender, e);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            //الحصول على رمز العملة المصدر والعملة الهدف من القائمتين المحددتين في شاشة التحويل
            string fromCurrency = cmbFrom.Text;
            string toCurrency = cmbTo.Text;

            //إنشاء زوج من العملات باستخدام Tuple لتخزين العملة المصدر والعملة الهدف مع بعض
            var favorite = Tuple.Create(fromCurrency, toCurrency);

            //التحقق من أن زوج العملات غير موجود من قبل في قائمة المفضلة لتجنب تكراره
            if (!FavoriteService.favorites.Contains(favorite))
            {
                //إضافة زوج العملات إلى قائمة المفضلة إذا ما كان موجود فيها
                FavoriteService.favorites.Add(favorite);

                //عرض رسالة للمستخدم لتأكيد إنه إنضاف الزوج إلى المفضلة
                MessageBox.Show("تمت إضافة الزوج إلى المفضلة");
            }
            else
            {
                //عرض رسالة للمستخدم إذا كان زوج العملات موجود من قبل في قائمة المفضلة
                MessageBox.Show("زوج العملات موجود بالفعل في المفضلة");
            }
        }
    }
}
