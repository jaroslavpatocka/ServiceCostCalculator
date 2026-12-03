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

        private decimal hotelNightCost = 2000m; // Cena za noc v hotelu
        private const double VAT = 0.21; // 21% DPH


        public int hours { get; private set; }
        public double hourCost { get; private set; }
        public double travelCost_km { get; private set; }
        public decimal kmCost { get; private set; }
        public int hotelNight { get; private set; }
        public decimal materialCost { get; private set; }
        

       

        public decimal CalculateTotalCost()
        {
            decimal totalCost = 0;
            

            // Výpočet nákladů na práci
            totalCost += (decimal)hours * (decimal)hourCost;
            // Výpočet nákladů na cestu
            totalCost += (decimal)travelCost_km * kmCost;
            // Výpočet nákladů na hotel
            totalCost += (decimal)hotelNight * (decimal)hotelNightCost;
            // Přidání ceny materiálu
            totalCost += materialCost;

            

            return totalCost;
        }

       
        public decimal CalculateVatAmount()
        {
            decimal totalCost = CalculateTotalCost();

            decimal vatAmount = totalCost * (decimal)VAT;
            return vatAmount;
        }
       public decimal CalculateTotalCostWithVat()
        {
            decimal totalCost = CalculateTotalCost();

            decimal totalCostWithVat = totalCost + CalculateVatAmount();
            return totalCostWithVat;
        }
    }
}
