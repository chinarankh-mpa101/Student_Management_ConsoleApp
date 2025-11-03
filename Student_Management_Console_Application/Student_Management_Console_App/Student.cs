namespace Student_Management_Console_App;

public class Student
{
	public int Id { get; set; }
	public string Name { get; set; }
	public string Surname { get; set; }
	public int[] Grades { get; set; } = new int[10];

	public Student() { }


	public Student(int id, string name, string surname)
	{
		Id = id;
		Name = name;
		Surname = surname;
	}

	public Student(int id, string name, string surname, int[] grades) : this(id, name, surname)
	{
		Grades = grades;
	}

	// Student class-ında aşağıdakı metodları yaradın:
	//ShowInfo() → tələbənin adını, soyadını və orta qiymətini göstərsin.
	//GetAverage() → tələbənin qiymət ortalamasını hesablasın və geri qaytarsın.


	public void ShowInfo() => Console.WriteLine(@$"
===================================
	Student's id: {Id}
	Student's Name {Name}
	Student's Surname {Surname}
	Student's Grades: {GetAverage()}
===================================
");


	public double GetAverage()
	{
		double sum = 0;
		int count = 0;
		foreach (var grade in Grades)
		{
			if (grade != 0)
			{
				sum += grade;
				count ++;
			}
		}

		return sum / count;
		// return Grades.Average();
	}
}
