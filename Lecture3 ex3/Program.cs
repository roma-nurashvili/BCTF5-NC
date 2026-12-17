Console.WriteLine("=== Exercise 3 ===");

string[] students =
{
    "Nika",
    "Giorgi",
    "Ana",
    "Mariam",
    "Luka"
};

Console.WriteLine("Student Names:");

foreach(var student in students)
{
    Console.WriteLine(student);
}

Console.WriteLine($"Student Count: {students.Length} students.");

Console.WriteLine("Number for each student:");

for(int i = 1; i <= students.Length; i++)
{
    Console.WriteLine($"{i}: {students[i - 1]}");
}

Console.WriteLine("Student names with more than 4 characters:");

foreach(var student in students)
{
    if(student.Length > 4)
    {
        Console.WriteLine(student);
    }
}