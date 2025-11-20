using System;
using System.Collections;
using System.Linq;

namespace myExtension
{
    public static class MyHelper
    {
        public static bool honest(this int a)
        {
            return a % 2 == 0;
        }

        public static string ConwertToString (this IEnumerable collection)
        { string result = " ";
            foreach (var item in collection)
            {
                result += item.ToString() + " /r/n "; //TODO Line breaks don't work

            }
                return result;
        }

       
        public static MyData CreateMyDataRandom(this MyData myData)
        { 
            var rnd = new Random(Guid.NewGuid().ToByteArray().Sum(x =>x));
            myData.current = rnd.Next(1, 100);
            myData.voltage = rnd.Next(1, 1000);

            return myData;
        }
    }
}
