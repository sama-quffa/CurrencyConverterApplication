using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace CurrencyConverterApp
{
    public partial class RatesForm : Form
    {
        // إنشاء كائن من CurrencyService لاستخدامه في قراءة بيانات أسعار العملات.
        private CurrencyService currencyService = new CurrencyService();
        //إنشاء أرشيف لتخزين بيانات الأسعار مرتبة حسب التاريخ
        private SortedList<DateTime, CurrencyData> ratesArchive = new SortedList<DateTime, CurrencyData>();

        // ربط رموز العملات بأسمائها العربية
        private Dictionary<string, string> currencyNames = new Dictionary<string, string>()
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عُماني" },
            { "TRY", "ليرة تركية" }
        };
        public RatesForm()
        {
            InitializeComponent();
            //تحميل بيانات الأسعار وتخزينها في الأرشيف.
            ratesArchive = currencyService.LoadRates();

            // إضافة تواريخ ملفات الأسعار إلى قائمة الاختيار بصيغة يوم-شهر-سنة
            foreach (DateTime date in ratesArchive.Keys)
            {
                cmbDate.Items.Add(date.ToString("dd-MM-yyyy"));
            }
            // عشان نمنع إنشاء أعمدة تلقائياً
            GridRates.AutoGenerateColumns = false;

            GridRates.Columns.Add("colCode", "الرمز");
            GridRates.Columns.Add("colCurrency", "العملة");
            GridRates.Columns.Add("colRate", "لكل دولار");

            //عرض السعر بأربع منازل عشرية
            GridRates.Columns[2].DefaultCellStyle.Format = "F4";
        }

        private void GridRates_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            // هان إحنا بدنا نتأكد من إختيار المستخدم التاريخ
            //إذا المستخدم ما اختار تاريخ، ما ينفذ باقي الكود
            if (cmbDate.SelectedIndex == -1)
                return;
            //هان بدنا نحدد التاريخ المختار
            DateTime selectedDate = ratesArchive.Keys[cmbDate.SelectedIndex];

            //هان بنجيب أسعار العملات الخاصة بالتاريخ الذي اختاره المستخدم
            CurrencyData selectedData = ratesArchive[selectedDate];          

            // هان بمسح صفوف الجدول القديمة، حتى ما تتكرر البيانات لما نختار تاريخ آخر
            GridRates.Rows.Clear();

            //هان بنعرض العملات في الجدول
            //يعني بنمر على كل العملات وبنضيف كل عملة في صف مستقل
            foreach (var rate in selectedData.Rates)
            {
                GridRates.Rows.Add
                (
                    rate.Key,
                    currencyNames[rate.Key],
                    rate.Value
                );

            }
            //هان بنعرض عرض عدد العملات الموجودة أسفل الجدول 
            lblCurrencyCount.Text = "عدد العملات: " + selectedData.Rates.Count;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            // إنشاء نافذة تسمح للمستخدم باختيار ملفات من جهازه
            OpenFileDialog openFileDialog = new OpenFileDialog();

            //هان بنحدد نوع الملفات
            //يعني نخلي نافذة الاختيار تعرض ملفات JSON لأنها نوع الملفات المسموح باستيرادها
            openFileDialog.Filter = "JSON Files (*.json)|*.json";
            //هان المستخدم يقدر يختار ملف واحد أو عدة ملفات معاً
            openFileDialog.Multiselect = true;

            //التأكد من اختيار الملفات قبل متابعة عملية الاستيراد
            //إذا المستخدم ما اختار ملفات أو أغلق نافذة الاختيار دون الضغط على فتح،أوقف عملية الاستيراد ولا تكمل تنفيذ الكود
            //أما إذا اختار ملفات وضغط فتح، البرنامج بكمل تنفيذ باقي الكود
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            //بمر على جميع الملفات التي اختارها المستخدم من نافذة الاستيراد
            foreach (string file in openFileDialog.FileNames)
            {
                //هذا السطر بقرأ محتويات الملف بالكامل ويخزنها في متغير اسمه json
                string json = File.ReadAllText(file);

                //تحويل محتوى JSON إلى كائن CurrencyData مع تجاهل اختلاف حالة الأحرف
                CurrencyData? data = JsonSerializer.Deserialize<CurrencyData>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                //هان إذا فشل تحويل محتوى JSON إلى كائن CurrencyData وكانت النتيجة null 
                //نعرض رسالة تنبيه وبنتجاوز الملف الحالي
                if (data == null)
                {
                    MessageBox.Show("ملف الأسعار غير صالح");
                    continue;
                }
                // التأكد أن العملة الأساسية في الملف هي USD
                //بفحص إذا العملة الأساسية مش USD و بعرض رسالة تنبيه و بعدها بتجاوز الملف غير المطابق وبنتقل للملف التالي
                if (data.Base != "USD")
                {
                    MessageBox.Show("العملة الأساسية في الملف غير صحيحة");
                    continue;
                }

                // التأكد من وجود أسعار العملات وسعر USD داخل الملف
                if (data.Rates == null || !data.Rates.ContainsKey("USD"))
                {
                    MessageBox.Show("بيانات أسعار العملات غير مكتملة");
                    continue;
                }

                // بنتأكد أن سعر الدولار يساوي 1
                if (data.Rates["USD"] != 1m)
                {
                    MessageBox.Show("سعر الدولار غير صحيح");
                    continue;
                }

                // بنتأكد أن جميع أسعار العملات موجبة
                if (data.Rates.Values.Any(rate => rate <= 0))
                {
                    MessageBox.Show("يجب أن تكون جميع أسعار العملات موجبة");
                    continue;
                }
                // التأكد من صحة تاريخ بيانات الأسعار
                //لو الملف ما كان فيه تاريخ أو ما تم تعيين تاريخ للبيانات أو ما تم تعيين تاريخ للبيانات
                //ممكن سي شارب يعطي المتغير قيمة افتراضية اسمها DateTime.MinValue 
                if (data.Date == DateTime.MinValue)
                {
                    MessageBox.Show("تاريخ بيانات الأسعار غير صحيح");
                    continue;
                }
                // إضافة بيانات الملف الصحيح إلى أرشيف الأسعار حسب التاريخ
                ratesArchive[data.Date] = data;
            }
            // إضافة التواريخ الجديدة إلى قائمة الاختيار دون تكرار التواريخ الموجودة
            foreach (DateTime date in ratesArchive.Keys)
            {
                string dateText = date.ToString("dd-MM-yyyy");

                if (!cmbDate.Items.Contains(dateText))
                {
                    cmbDate.Items.Add(dateText);
                }
            }
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }
    }
}
