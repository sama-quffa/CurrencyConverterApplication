using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp
{
    // أنشأت كلاس لتمثيل وتخزين بيانات أسعار العملات من ملفات JSON
    internal class CurrencyData
    {
        //تخزين تاريخ ملف أسعار العملات
        public DateTime Date { get; set; }
        //تخزين العملة الأساسية USD
        public string Base { get; set; }
        //تخزين رموز العملات وأسعارها باستخدام Dictionary و نوصل للسعر بسهولة باستخدام رمز العملة كمفتاح
        public Dictionary<string, decimal> Rates { get; set; }
    }
}
