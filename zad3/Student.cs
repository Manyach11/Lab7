using System;

class Student
{
    string[] names;
    uint fn;
    string specialty;
    int course;

    public Student(string n1, string n2, string n3, string spec)
    {
        names = new string[3] { n1, n2, n3 };
        specialty = spec;
        fn = (uint)new Random().Next(10000, 99999);
        course = 1;
    }

    public Student(uint fnum, string spec)
    {
        names = new string[3] { "Ivan", "Petrov", "Marinov" };
        fn = fnum;
        specialty = spec;
        course = 2;
    }

    public string FullName()
    {
        return $"{names[0]} {names[1]} {names[2]}";
    }

    public void Show()
    {
        Console.WriteLine($"{FullName()} | FN: {fn} | Spec: {specialty} | Kurs: {course}");
    }

    public void Edit()
    {
        Console.Write("Nova specialnost: ");
        specialty = Console.ReadLine();

        Console.Write("Nov kurs: ");
        course = int.Parse(Console.ReadLine());
    }
}