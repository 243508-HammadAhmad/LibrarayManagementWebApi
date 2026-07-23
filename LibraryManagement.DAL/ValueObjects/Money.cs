using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.ValueObjects
{
    public  class Money
    {
        public decimal Value { get; }
        public Money(decimal value)
        {
            if(value < 0)
            {
                throw new Exception("value");
            }
            
            this.Value = value;


        }

        





    }
}
