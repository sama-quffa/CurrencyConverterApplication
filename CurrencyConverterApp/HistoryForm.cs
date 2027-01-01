using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
//عشان نقدر نتحكم بالرسم البياني من خلال الكود، ونضيف إليه التواريخ والأسعار ونرسم الخط البياني

namespace CurrencyConverterApp
{
    public partial class HistoryForm : Form
    {
        // تخزين أسعار العملات مرتبة حسب التاريخ
        private SortedList<DateTime, CurrencyData> ratesArchive;

        // استخدام خدمة قراءة ملفات الأسعار
        private ICurrencyService currencyService = new CurrencyService();
        public HistoryForm()
        {
            InitializeComponent();
            // تحميل ملفات الأسعار
            ratesArchive = currencyService.LoadRates();

            // إضافة العملات إلى القائمة باستثناء الدولار
            foreach (string currency in ratesArchive.Values[0].Rates.Keys)
            {
                if (currency != "USD")
                    cmbCurrency.Items.Add(currency);
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            // بنتأكد من أن المستخدم اختار عملة من القائمة
            if (cmbCurrency.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار العملة");
                return;
            }

            // بنتأكد من أن تاريخ البداية لا يأتي بعد تاريخ النهاية
            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            // مسح الرسم السابق حتى لا تتكرر البيانات عند عرض رسم جديد
            chartHistory.Series.Clear();

            // إنشاء سلسلة جديدة لعرض أسعار العملة
            // تحديد نوع الرسم ليكون خط بياني
            Series series = new Series();

            // تحديد الرسم الخطي
            series.ChartType = SeriesChartType.Line;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;

            // عرض النقاط حسب ترتيبها
            series.IsXValueIndexed = true;

            // بننشئ قائمة لتخزين الأسعار الموجودة داخل الفترة المحددة
            List<decimal> prices = new List<decimal>();
            // الحصول على رمز العملة التي اختارها المستخدم
            string currency = cmbCurrency.Text;

            // المرور على جميع بيانات الأسعار الموجودة في الأرشيف
            foreach (var item in ratesArchive)
            {
                if (item.Key.Date >= dtpFromDate.Value.Date &&
                    item.Key.Date <= dtpToDate.Value.Date)
                {
                    // بنتأكد أن العملة موجودة في بيانات هذا اليوم
                    if (item.Value.Rates.ContainsKey(currency))
                    {
                        decimal rate = item.Value.Rates[currency]; // الحصول على سعر العملة في هذا اليوم

                        prices.Add(rate); // إضافة السعر إلى القائمة لحساب الإحصائيات
                        // بنضيف التاريخ والسعر إلى الرسم البياني
                        series.Points.AddXY(series.Points.Count, (double)rate);
                        series.Points[series.Points.Count - 1].AxisLabel = item.Key.ToString("dd-MM-yyyy");
                    }
                }
            }

            // بنتأكد من وجود أسعار خلال الفترة المحددة
            if (prices.Count == 0)
            {
                chartHistory.Series.Clear();
                MessageBox.Show("لا توجد بيانات في الفترة المحددة");
                return;
            }

            // إضافة الخط إلى الرسم
            chartHistory.Series.Add(series);
            // ضبط مقياس المحور الرأسي 
            chartHistory.ChartAreas[0].AxisY.Minimum = 3.24;
            chartHistory.ChartAreas[0].AxisY.Maximum = 3.30;
            chartHistory.ChartAreas[0].AxisY.Interval = 0.02;

            //هان بكتب عنوان المحور الأفقي وهو التاريخ
            chartHistory.ChartAreas[0].AxisX.Title = "التاريخ";
            //هان بكتب عنوان المحور الرأسي وهو سعر العملة لكل دولار
            chartHistory.ChartAreas[0].AxisY.Title = "سعر العملة لكل دولار";

            // حساب وعرض الإحصائيات
            lblDays.Text = "عدد الأيام: " + prices.Count;//حساب عدد الأيام التي تتوفر فيها أسعار فعلية
            lblMin.Text = "أدنى سعر: " + prices.Min();//حساب أقل سعر للعملة
            lblMax.Text = "أعلى سعر: " + prices.Max();//حساب أعلى سعر للعملة
            lblAverage.Text = "المتوسط الحسابي: " + prices.Average().ToString("F4");//حساب المتوسط الحسابي للأسعار
        }

        private void lblAverage_Click(object sender, EventArgs e)
        {

        }

        private void lblMin_Click(object sender, EventArgs e)
        {

        }

        private void lblDays_Click(object sender, EventArgs e)
        {

        }

        private void lblMax_ChangeUICues(object sender, UICuesEventArgs e)
        {

        }
    }
}
