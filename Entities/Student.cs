using System;

public class Student
{
    private string _name;
    private int _age;

    public Student(string name, int age)
    {
        _name = name;
        _age = age;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public int Age
    {
        get { return _age; }
        set { _age = value; }
    }

    public void Introduce()
    {
        Console.WriteLine($"Hello, my name is {_name} and I am {_age} years old");
    }
}