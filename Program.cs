


// startvärden
int gold = 50;
int potionPrice = 10;

// Karaktär
System.Console.WriteLine("Vad heter din karaktär?");
string Nova = Console.ReadLine();

System.Console.WriteLine("Vilken klass vill du spela?");
string Magiker = Console.ReadLine();

System.Console.WriteLine("Vilket startvapen vill du spela?");
string Isstav = Console.ReadLine();

// Dryck antal
System.Console.WriteLine("Hur många hälsodrycker vill du köpa? (0-5)");
string potionInput = Console.ReadLine();
int potions = int.Parse(potionInput);

// Kvarvarande guld
int totalCost = potions * potionPrice;
int remainingGold = gold - totalCost;

// Utskrift av karaktären
System.Console.WriteLine();
System.Console.WriteLine("=== Karaktärskort ===");
System.Console.WriteLine("Namn: " + Nova);
System.Console.WriteLine("Klass " + Magiker);
System.Console.WriteLine("Vapen: " + Isstav);
System.Console.WriteLine("Hälsodrycker: " + potions);
System.Console.WriteLine("Guld kvar: " + remainingGold + "g");