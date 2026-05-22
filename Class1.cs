using System;

public class Person
{
	public Person()
	{
		Student s = new Student();
		Console.WriteLine(s.ID);
	}
	public class Student
	{
		public int ID = 114123;
	}
}

