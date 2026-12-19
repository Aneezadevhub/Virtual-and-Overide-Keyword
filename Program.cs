using System;

class Teacher
{
    public virtual void result()
    {
        Console.WriteLine("Result is issue by teacher");
    }
}
class Student:Teacher
{
    
    public override void result()
    {
        Console.WriteLine("Result of student is issue by teacher");

    }

}
class program
{
    static void Main()
    {
        Teacher t1 = new Teacher();
        t1.result();
        Student s1 = new Student();
        s1.result();
    }
    
}