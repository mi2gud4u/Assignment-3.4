using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._4
{
    enum CoffeeType
    {
        Arabica = 1, 
        Robusta, 
        Liberica, 
        Excelsa
    }
    enum RoastLevel
    {
        Heavy = 1,
        Medium,
        Light
    }
    internal class Coffee : Beverage
    {
        public int CoffeeID
        {
            get => BeverageID; 
            set => BeverageID = value; 
        }
        public CoffeeType CoffeeType { get; set; }
        public RoastLevel RoastLevel { get; set; }
        public bool isDecaf { get; set; }
        public double CoffeePrice { get; set; }


    }
}
