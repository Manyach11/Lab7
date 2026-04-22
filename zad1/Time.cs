using System;

class Time
{
    public int hour;
    public int minute;
    public int second;

    public Time(int h, int m, int s)
    {
        hour = h;
        minute = m;
        second = s;
    }

    public void ShowTime()
    {
        Console.WriteLine($"{hour:D2}:{minute:D2}:{second:D2}");
    }

    public void SetTime()
    {
        Console.Write("Chas: ");
        hour = int.Parse(Console.ReadLine());

        Console.Write("Minuta: ");
        minute = int.Parse(Console.ReadLine());

        Console.Write("Sekunda: ");
        second = int.Parse(Console.ReadLine());
    }
}