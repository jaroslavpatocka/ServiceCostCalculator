using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace ServiceCostCalculator
{
     class Provider //(int hours, double hourCost, double travelCost_km, int hotelNight, decimal materialCost)
    {
        //hodiny, sazbu, km, sazbu/km, noci, cenu/noc a materiál


        public Provider(int hours, double hourCost, double travelCost_km, decimal kmCost, int hotelNight, decimal materialCost)
        {
            this.hours = hours;
            this.hourCost = hourCost;
            this.travelCost_km = travelCost_km;
            this.kmCost = kmCost;
            this.hotelNight = hotelNight;
            this.materialCost = materialCost;
        }

        public int hours { get; private set; }
        public double hourCost { get; private set; }
        public double travelCost_km { get; private set; }
        public decimal kmCost { get; private set; }
        public int hotelNight { get; private set; }
        public decimal materialCost { get; private set; }

    }
}
