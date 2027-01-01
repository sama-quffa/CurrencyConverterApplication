using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace CurrencyConverterApp
{
    // كلاس مسؤول عن التعامل مع بيانات الأسعار وقراءة ملفات JSON وتطبيق الواجهة ICurrencyService
    internal class CurrencyService : ICurrencyService
    {
        //تحميل بيانات أسعار العملات وترتيبها حسب التاريخ
        public SortedList<DateTime, CurrencyData> LoadRates()
        {
            //هان برتب البيانات حسب التاريخ تلقائياً
            SortedList<DateTime, CurrencyData> ratesArchive =
                new SortedList<DateTime, CurrencyData>();
            // هان إحنا بنحكيله إبحث عن المجلد إلى إسمه Data الموجود بجانب ملفات تشغيل البرنامج
            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Data");
            //هان إحنا بدنا نبحث عن ملفات JSON الموجودة داخل مجلد Data نخزينها في المصفوفة files
            string[] files = Directory.GetFiles(folderPath, "*.json");
            //هان أنشأنا foreach للمرور على جميع ملفات JSON وقراءة بياناتها ثم تحويلها إلي كائنات CurrencyData ثم إضافتها إلى الأرشيف حسب التاريخ
            foreach (string file in files)
            {
                string json = File.ReadAllText(file);

                CurrencyData? data = JsonSerializer.Deserialize<CurrencyData>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (data != null)
                {
                    ratesArchive.Add(data.Date, data);
                }
            }
            //إرجاع الأرشيف الذي يحتوي على بيانات أسعار العملات مرتبة حسب التاريخ
            return ratesArchive;
        }
    }
}
