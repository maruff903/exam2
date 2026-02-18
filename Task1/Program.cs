using Task1;

Task1.Math math = new Task1.Math();

System.Console.WriteLine("Abs double: " + math.Abs(-341.21));
System.Console.WriteLine("Abs float: " + math.Abs(-451.43));
System.Console.WriteLine("Abs int: " + math.Abs(-341));
System.Console.WriteLine("Pow: " + math.Pow(3, 4));
System.Console.WriteLine("Sqrt: " + math.Sqrt(9));
System.Console.WriteLine("Max: " + math.Max(87, 98));
System.Console.WriteLine("Min: " + math.Min(98, 87));

