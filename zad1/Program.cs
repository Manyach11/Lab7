/*Да се декларира С# клас Time, описващ време с полета за час, минута и
секунда. Класът да съдържа само едни конструктор с три параметъра,
които дават стойности на полетата. Класът да съдържа следните методи:
• Метод ShowTime, който извежда времето в следния формат: hh:mm:ss
• Метод SetTime, който променя (настройва) час, минута и секунда с
въведени от клавиатурата стойности.
Да се създаде конзолно приложение, което демонстрира работата на класа
по следния начин – създава обекти от клас Time, съответстващи на текущо
време в София, Прага, Лондон, Москва и Пекин. Да се симулира
преминаване от зимно към лятно часово време и обратно. Да се има
предвид, че Русия и Китай не ползват лятно часово време. */

using System;

class Program
{
    static void Main()
    {
        DateTime now = DateTime.Now;

        Time sofia = new Time(now.Hour, now.Minute, now.Second);
        Time prague = new Time(now.AddHours(-1).Hour, now.Minute, now.Second);
        Time london = new Time(now.AddHours(-2).Hour, now.Minute, now.Second);
        Time moscow = new Time(now.AddHours(+1).Hour, now.Minute, now.Second);
        Time beijing = new Time(now.AddHours(+6).Hour, now.Minute, now.Second);

        Console.WriteLine("Normalno vreme:");
        sofia.ShowTime();
        prague.ShowTime();
        london.ShowTime();
        moscow.ShowTime();
        beijing.ShowTime();

        Console.WriteLine("\nLyatno vreme:");
        sofia.hour++;
        prague.hour++;
        london.hour++;

        sofia.ShowTime();
        prague.ShowTime();
        london.ShowTime();
        moscow.ShowTime();
        beijing.ShowTime();
    }
}