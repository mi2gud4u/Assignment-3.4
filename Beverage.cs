using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._4
{
    public abstract class Beverage
    {
        protected int BeverageID { get; set; }
        public string? BeverageName { get; set; }
        public string? BeverageDescription { get; set; }
    }
}
