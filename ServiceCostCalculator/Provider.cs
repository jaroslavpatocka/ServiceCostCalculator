using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace ServiceCostCalculator
{
     class Provider //(int hours, double hourCost, double travelCost_km, int hotelNight, decimal materialCost)
    {
        //hodiny, sazbu, km, sazbu/km, noci, cenu/noc a materiál


        public Provider(int hours, double hourCost, double travelCost_km, decimal kmCost, int hotelNightCount, decimal hotelNightCost, decimal materialCost)
        {
            this.hours = hours;
            this.hourCost = hourCost;
            this.travelCost_km = travelCost_km;
            this.kmCost = kmCost;
            this.hotelNight = hotelNightCount;
            this.hotelNightCost = hotelNightCost;
            this.materialCost = materialCost;
            
        }

      
        private const double VAT = 0.21; // 21% DPH

        private decimal totalCost = 0m;

        public int hours { get; private set; }
        public double hourCost { get; private set; }
        public double travelCost_km { get; private set; }
        public decimal kmCost { get; private set; }
        public int hotelNight { get; private set; }
        public decimal hotelNightCost { get; private set; }
        public decimal materialCost { get; private set; }


        /*###############################################################################################################################*/
        /*###############################################################################################################################*/
        /*###############################################################################################################################*/

        public decimal CalculateTotalCost()
        {
            totalCost = 0m; // Reset totalCost before calculation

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


        public decimal CalculateHotelCost()
        {
            // Výpočet nákladů na hotel
            decimal hotelCost = (decimal)hotelNight * (decimal)hotelNightCost;
            return hotelCost;
        }
        public decimal CalculateTravelCost()
        {
            // Výpočet nákladů na cestu
            decimal travelCost = (decimal)travelCost_km * kmCost;
            return travelCost;
        }
        public decimal CalculateVatAmount()
        {
            // Výpočet částky DPH
            decimal vatAmount = CalculateTotalCost() * (decimal)VAT;
            return vatAmount;
        }
       public decimal CalculateTotalCostWithVat()
        {
            // Výpočet celkové ceny služby včetně DPH
            decimal totalCostWithVat = CalculateTotalCost() + CalculateVatAmount();
            return totalCostWithVat;
        }
    }
}
