using System;

class PS
{
    string gpu, cpu, os;
    double price;

    public PS() { }

    public PS(string g, string c, string o, double p)
    {
        gpu = g;
        cpu = c;
        os = o;
        price = p;
    }

    public void Input()
    {
        Console.Write("GPU: ");
        gpu = Console.ReadLine();

        Console.Write("CPU: ");
        cpu = Console.ReadLine();

        Console.Write("OS: ");
        os = Console.ReadLine();

        Console.Write("Price: ");
        price = double.Parse(Console.ReadLine());
    }

    public void Print()
    {
        Console.WriteLine($"{gpu}, {cpu}, {os}, {price} lv");
    }
}