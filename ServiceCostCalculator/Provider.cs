namespace ServiceCostCalculator
{
     class Provider
    {
        //hodiny, sazbu, km, sazbu/km, noci, cenu/noc a materiál
         public Provider(int hours, decimal hourCost, decimal travelCost_km, decimal kmCost, int hotelNightCount, decimal hotelNightCost, decimal materialCost)
        {
            this.hours = hours;
            this.hourCost = hourCost;
            this.travelCost_km = travelCost_km;
            this.kmCost = kmCost;
            this.hotelNight = hotelNightCount;
            this.hotelNightCost = hotelNightCost;
            this.materialCost = materialCost;
            
        }

      
        private const decimal VAT = 0.21m; // 21% DPH


        public int hours { get; private set; }
        public decimal hourCost { get; private set; }
        public decimal travelCost_km { get; private set; }
        public decimal kmCost { get; private set; }
        public int hotelNight { get; private set; }
        public decimal hotelNightCost { get; private set; }
        public decimal materialCost { get; private set; }

            public decimal CalculateTotalCost()
        {
            decimal totalCost = 0m;

            // Výpočet nákladů na práci
            totalCost += CalculateHoursCost();
            // Výpočet nákladů na cestu
            totalCost += CalculateTravelCost();
            // Výpočet nákladů na hotel
            totalCost += CalculateHotelCost();
            // Přidání ceny materiálu
            totalCost += materialCost;

            return totalCost;
        }


        public decimal CalculateHoursCost()
        {
            // Výpočet nákladů na práci
            decimal hoursCost = (decimal)hours * hourCost;
            return hoursCost;
        }

        public decimal CalculateHotelCost()
        {
            // Výpočet nákladů na hotel
            decimal hotelCost = (decimal)hotelNight * hotelNightCost;
            return hotelCost;
        }
        public decimal CalculateTravelCost()
        {
            // Výpočet nákladů na cestu
            decimal travelCost = travelCost_km * kmCost;
            return travelCost;
        }
        public decimal CalculateVatAmount(decimal totalCost)
        {
            // Výpočet částky DPH
            decimal vatAmount = totalCost * VAT;
            return vatAmount;
        }
       public decimal CalculateTotalCostWithVat(decimal totalCost, decimal vatAmount)
        {
            // Výpočet celkové ceny služby včetně DPH
            decimal totalCostWithVat = totalCost + vatAmount;
            return totalCostWithVat;
        }
    }
}
