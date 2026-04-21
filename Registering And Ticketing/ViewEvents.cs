using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registering_And_Ticketing
{
    public class ViewEvents
    {
        public string Name { get; set; }
        public string Date { get; set; }
        public double Price { get; set; }
        //public string FormattedPrice => $" R {Price : F2}";

        public ViewEvents(string name, string date, double price)//Constructor
        {
            Name = name;
            Date = date;
            Price = price;

            
        }
    }
}
