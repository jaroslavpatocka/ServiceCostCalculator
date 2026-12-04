
using ServiceCostCalculator;
using System;


/*
 Zadání: 
Program se postupně zeptá na 7 údajů: hodiny, sazbu, km, sazbu/km, noci, cenu/noc a materiál. Zadej 5; 1100; 100; 20; 1; 2000; 500. Vypiš načtené hodnoty; při vstupu abc nebo -1 vyžádej opravu.
Postup: Načti hodiny, kilometry, sazby, noci, cenu hotelu a materiál. Pro peníze použij decimal, pro noci celé číslo; sazbu DPH ulož do pojmenované konstanty. Použij TryParse a odmítni záporné hodnoty.
 */


const decimal standardHourCost = 1100;
const decimal basicHourCost = 500;
decimal hourCost = standardHourCost;


while (true)
{


    Console.WriteLine("Vítejte v kalkulačce nákladů na služby!");


    Console.WriteLine("Zadejte typ zakázky (1 - standardní, 2 - základní, 3 - vlastní):");

    switch (ReadIntInput())
    {
        case 1:
            Console.WriteLine("Zvolili jste standardní zakázku.");
            hourCost = standardHourCost;
            break;
        case 2:
            Console.WriteLine("Zvolili jste základní zakázku.");
            hourCost = basicHourCost;
            break;
        case 3:
            Console.WriteLine("Zvolili jste vlastní sazbu. Zadejte vlastní sazbu za hodinu:");
            hourCost = ReadDecimalInput();
            break;
        default:
            Console.WriteLine("Neplatný typ zakázky. Použije se standardní sazba.");
            hourCost = standardHourCost;
            break;
    }
    

    Console.WriteLine("Zadejte počet hodin:");
    int hours = ReadIntInput();
    //Console.WriteLine("Zadejte sazbu za hodinu:");

    Console.WriteLine("Zadejte počet kilometrů:");
    decimal travelCost_km = ReadDecimalInput();
    Console.WriteLine("Zadejte sazbu za kilometr:");
    decimal kmCost = ReadDecimalInput();
    Console.WriteLine("Zadejte počet nocí:");
    int hotelNightCount = ReadIntInput();
    Console.WriteLine("Zadejte cenu za noc:");
    decimal hotelNightCost = ReadDecimalInput();
    Console.WriteLine("Zadejte cenu materiálu:");
    decimal materialCost = ReadDecimalInput();


   


    Provider provider = new Provider(hours, hourCost, travelCost_km, kmCost, hotelNightCount, hotelNightCost, materialCost);

   

    Console.WriteLine("\nNačtené hodnoty:");
    Console.WriteLine($"Hodiny: {provider.hours}");
    Console.WriteLine($"Sazba za hodinu: {provider.hourCost}");
    Console.WriteLine($"Kilometry: {provider.travelCost_km}");
    Console.WriteLine($"Sazba za kilometr: {provider.kmCost}");
    Console.WriteLine($"Noci: {provider.hotelNight}");
    Console.WriteLine($"Cena za hotel: {provider.hotelNightCost}");
    Console.WriteLine($"Cena materiálu: {provider.materialCost}");

    decimal totalCost = provider.CalculateTotalCost();
    decimal vatAmount = provider.CalculateVatAmount(totalCost);
    decimal totalCostWithVat = provider.CalculateTotalCostWithVat(totalCost, vatAmount);


    Console.WriteLine($"Cena dopravy: {provider.CalculateTravelCost():C}");
    Console.WriteLine($"Cena hotelu: {provider.CalculateHotelCost():C}");
    Console.WriteLine($"Částka DPH: {vatAmount:C}");
    Console.WriteLine($"Částka bez DPH: {totalCost:C}");
    Console.WriteLine($"\nCelková cena služby (včetně DPH): {totalCostWithVat:C}");



    int ReadIntInput()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= 0)
            {
                return value;
            }
            else
            {
                Console.WriteLine("Neplatný vstup. Zadejte prosím celé číslo větší nebo rovno 0.");
            }
        }
    }
    double ReadDoubleInput()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (double.TryParse(input, out double value) && value >= 0)
            {
                return value;
            }
            else
            {
                Console.WriteLine("Neplatný vstup. Zadejte prosím číslo větší nebo rovno 0.");
            }
        }
    }
    decimal ReadDecimalInput()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal value) && value >= 0)
            {
                return value;
            }
            else
            {
                Console.WriteLine("Neplatný vstup. Zadejte prosím číslo větší nebo rovno 0.");
            }
        }
    }
}