using System;

class Product
{
    public double CalPer100;
    public double Grams;

    public Product(double c, double g)
    {
        CalPer100 = c;
        Grams = g;
    }

    public string GetString()
    {
        return $"Калорийность: {CalPer100} ккал/100г, Вес: {Grams} г";
    }

    public double Calculate()
    {
        return (CalPer100 * Grams) / 100;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Калорийность 100г: ");
        double c = double.Parse(Console.ReadLine());
        Console.Write("Вес в граммах: ");
        double g = double.Parse(Console.ReadLine());
        Product p = new Product(c, g);
        Console.WriteLine("\n--- Результат ---");
        Console.WriteLine(p.GetString());
        Console.WriteLine($"Общая калорийность: {p.Calculate():F2} ккал");
    }
}