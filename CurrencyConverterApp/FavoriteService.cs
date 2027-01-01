using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp
{
    //كلاس مسؤول عن تخزين أزواج العملات المفضلة
    internal class FavoriteService
    {
        //إنشاء قائمة لتخزين أزواج العملات المفضلة
        //static يعني القائمة مشتركة بين الشاشات، وما بنحتاج ننشئ كائن جديد منها كل مرة
        public static List<Tuple<string, string>> favorites = new List<Tuple<string, string>>();
    }
}
