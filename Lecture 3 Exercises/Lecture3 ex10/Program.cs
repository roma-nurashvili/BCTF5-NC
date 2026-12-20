Console.WriteLine("=== Exercise 10 ===");
Console.WriteLine("\n");

Console.WriteLine("Student Information System");
Console.WriteLine("\n");

bool active = true;
List<string> students = new List<string>();
List<int> scores = new List<int>();

do
{
    Console.WriteLine("1. Student registration.");
    Console.WriteLine("2. View the list of students.");
    Console.WriteLine("3. View the student score.");
    Console.WriteLine("4. Get the average score.");
    Console.WriteLine("5. Exit.");
    Console.WriteLine("");

    Console.Write("Enter option from menu: ");
    int opt = int.Parse(Console.ReadLine());

    switch(opt)
    {
        case 1:
            {
                Console.WriteLine("=== STUDENT REGISTRATION === \n");

                bool register = true;

                do
                {
                    Console.Write("Enter the student name: ");
                    string name = Console.ReadLine();
                    students.Add(name);
                    Console.Write("Enter the student score: ");
                    int score = int.Parse(Console.ReadLine());
                    scores.Add(score);
                    Console.WriteLine("\n");
    
                    Console.Write("new studenr registration? (y/n): ");
                    string answer = Console.ReadLine();
    
                    switch(answer)
                    {
                        case "y":
                            {
                                register = true;
                                break;
                            }
                        case "n":
                            {
                                register = false;
                                break;
                            }
                        default:
                            {
                                throw new ArgumentException("Invalid Selection.");
                            }
                    }
                } while (register);

                break;
            }
        case 2:
            {
                Console.WriteLine("=== STUDENT LIST === \n");

                foreach (var student in students)
                {
                    Console.WriteLine($"{student}");
                }

                break;
            }
        case 3:
            {
                foreach (var student in students)
                {
                    for (int i = 1; i <= students.Count; i++)
                    {
                        foreach (var score in scores)
                        {
                            Console.WriteLine($"{i}. {student}: {score}/100.");
                        }
                    }
                }

                break;
            }
    }

} while (active);
