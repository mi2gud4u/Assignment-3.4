using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._4
{
    internal class Data
    {
        public static List<Coffee> coffeeMenu = new List<Coffee>()
        {
            new Coffee
            {
                CoffeeID = 1,
                BeverageName = "Espresso",
                BeverageDescription = "Strong and bold espresso shot",
                CoffeePrice = 2.50,
                CoffeeType = CoffeeType.Liberica,
                RoastLevel = RoastLevel.Heavy,
                isDecaf = false
            },
            new Coffee
            {
                CoffeeID = 2,
                BeverageName = "Latte",
                BeverageDescription = "Creamy latte with steamed milk",
                CoffeePrice = 3.50,
                CoffeeType = CoffeeType.Robusta,
                RoastLevel = RoastLevel.Medium,
                isDecaf = false
            },
            new Coffee
            {
                CoffeeID = 3,
                BeverageName = "Decaf Cappuccino",
                BeverageDescription = "Decaffeinated cappuccino with foam",
                CoffeePrice = 3.00,
                CoffeeType = CoffeeType.Arabica,
                RoastLevel = RoastLevel.Light,
                isDecaf = true
            }
        };
    }
}
