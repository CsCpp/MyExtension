using System;
using System.Collections.Generic;


namespace myExtension
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region int Extrension
            int a = 5;
            bool ia = a.honest();
            Console.WriteLine(ia);
            #endregion

            #region Class Extension
            var listMyData = new List<MyData>();
           
            for (int i = 0; i<10; i++)
            {
                var data = new MyData();
                data.CreateMyDataRandom();
                listMyData.Add(data);
            }

            var myDataName = listMyData.ConwertToString();

            Console.Write(myDataName);
            #endregion

            Console.ReadLine();




        }

    }
}
