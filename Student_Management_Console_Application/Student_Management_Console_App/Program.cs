namespace Student_Management_Console_App
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine(" Welcome Student Managment App");

			Console.OutputEncoding = System.Text.Encoding.UTF8;
			Console.InputEncoding = System.Text.Encoding.UTF8;

			var students = new Student[10];

			int id = 0;

			while (true)
			{
				Console.WriteLine("""
						1. Yeni tələbə əlavə et
						2. Tələbə sil 
						3. Tələbəyə qiymət əlavə et 
						4. Bütün tələbələri göstər 
						5. Çıxış
						""");

				Console.Write("\nSeciminizi daxil edin: ");
				var choice = Console.ReadLine();


				if (choice == "1")
				{
					Console.Write("\nEnter Name: ");
					var name = Console.ReadLine();

					Console.Write("Enter Surname: ");
					var surname = Console.ReadLine();

					var student = new Student(id, name, surname);

					students[id++] = student;


					Console.WriteLine("\nSuccessfully new Student added\n");
				}
				else if (choice == "2")
				{
					Console.Write("Enter student's id ");
					int studentId = Convert.ToInt32(Console.ReadLine());

					students[studentId] = new Student();
				}
				else if (choice == "3")
				{
					Console.Write("Enter student's id: ");
					int studentId = Convert.ToInt32(Console.ReadLine());

					var student = students[studentId];

					var emptyCount = 0;

					foreach (var item in student.Grades)
					{
						if (item == 0) emptyCount++;
					}

					var lastIndexOfGrade = student.Grades.Length - emptyCount;
					Console.WriteLine($"You add max element count: {emptyCount}");

					Console.Write("How many grade you want to add: ");
					int gradeCount = Convert.ToInt32(Console.ReadLine());

					for (int i = 0; i < gradeCount; i++)
					{
						Console.Write("How many grade you want to add: ");
						var newGrade = Convert.ToInt32(Console.ReadLine());

						student.Grades[lastIndexOfGrade + i] = newGrade;
					}
					Console.WriteLine("Successfully added new grades\n");

				}
				else if (choice == "4")
				{
					foreach (var student in students)
					{
						if (student is not null)
							student.ShowInfo();
					}
				}
				else if (choice == "5")
				{
					Console.WriteLine("Goodbye My dear User");
					break;
				}
				//else if (choice == "6")
				//{
				//	Console.WriteLine("");
				//}
				else
				{
					Console.WriteLine("Wrong Choice");

				}

			}

		}
	}
}