using System;

class Program
{
    static void Main()
    {
        PS[] systems = new PS[10];

        for (int i = 0; i < 10; i++)
        {
            systems[i] = new PS("RTX" + i, "i5-" + i, "Windows", 1000 + i * 100);
        }

        foreach (var s in systems)
            s.Print();
    }
}
