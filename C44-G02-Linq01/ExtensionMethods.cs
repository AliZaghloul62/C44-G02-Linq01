using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_Linq01
{
    public static class ExtensionMethods
    {
        public static List<int> OddNumbers  (this List<int> numbers)
        {
            List<int> list = new List<int>();
            foreach (var item in numbers)
            {
                if (item % 2 != 0)
                {
                    list.Add(item);
                }
            }
            return list;
        }
    }
}
