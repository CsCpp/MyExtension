using System;

namespace myExtension
{
    public  sealed  class MyData
    {
        public int current { get; set; }
        public int voltage { get; set; }
     
        public override string ToString()
        {
            return $" Ток = {current}А , Напряжение = {voltage}В";
        }
       
    }
}
