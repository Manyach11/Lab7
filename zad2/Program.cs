/*Да се създаде конзолно приложение, с което се декларират класове
описващи следните фигури: правоъгълник, триъгълник и кръг. Всеки един
от класовете да съдържа по два конструктора, които инициализират
стойностите на полетата и методи за намиране площ на фигурата. Да се
създаде конзолно приложение, което демонстрира работата на
класовете.*/

using System;
using System.Drawing;

class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle(5, 4);
        Triangle t = new Triangle(6, 3);
        Circle c = new Circle(2);

        Console.WriteLine("Rectangle: " + r.Area());
        Console.WriteLine("Triangle: " + t.Area());
        Console.WriteLine("Circle: " + c.Area());
    }
}