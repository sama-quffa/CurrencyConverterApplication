using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp
{
    // واجهة تحدد الوظائف التي يجب أن توفرها خدمة التعامل مع بيانات العملات
    internal interface ICurrencyService
    {
        SortedList<DateTime, CurrencyData> LoadRates();
    }
}
