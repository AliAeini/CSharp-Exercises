class Program
{
    static void Main()
    {
        Student student1 = new Student("Ali", 22);
        
        student1.Introduce();

        student1.Name = "Ali";
        student1.Age = 27;
        
        student1.Introduce();
    }
}