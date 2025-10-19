using ConsoleApp6;

class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();


    restart:
        Console.WriteLine("1. Create new Student");
        Console.WriteLine("2. Delete Student");
        Console.WriteLine("3. Print All Students");
        Console.WriteLine("4. Print Fav Students (Grade > 91)");
        Console.WriteLine("0. Exit");
        Console.Write("Enter: ");
        int input = int.Parse(Console.ReadLine());

        switch (input)
        {
            case 1:
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Surname: ");
                string surname = Console.ReadLine();

                Console.Write("Age: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Grade: ");
                int grade = int.Parse(Console.ReadLine());

                Student newStudent = new Student(name, surname, age, grade);
                students.Add(newStudent);
                Console.WriteLine("Student is added!");
                break;

            case 2:
                if (students.Count == 0)
                {
                    Console.WriteLine("The list is empty!");
                    break;
                }
                Console.WriteLine("Enter the index of the student:");
                for (int i = 0; i < students.Count; i++)
                    Console.WriteLine($"{i}. {students[i]}");
                int index = 0;
                if (index >= 0 && index < students.Count)
                {
                    Console.WriteLine($"{students[index].Name} {students[index].Surname} is deleted.");
                    students.RemoveAt(index);
                }
                else
                {
                    Console.WriteLine("Wrong index");
                }
                break;

            case 3:
                if (students.Count == 0)
                    Console.WriteLine("The lis t empty.");
                else
                {
                    Console.WriteLine("All students:");
                    foreach (var student in students)
                        Console.WriteLine(student);
                }
                break;

            case 4:
                Console.WriteLine("Fav students:");
                foreach (var student in students)
                {
                    if (student.Grade > 91)
                        Console.WriteLine(student);
                }
                break;

            case 0:
                Console.WriteLine("goodbye");
                break;

            default:
                Console.WriteLine("Enter correctly!");
                goto restart;
        }
        

    }
}