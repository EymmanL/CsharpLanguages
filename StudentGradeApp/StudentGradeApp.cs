Console.WriteLine("STUDENT GRADE APP");

while(true)
{
    Console.Write("Enter student name: ");
    string? studentName = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(studentName))
    {
        Console.WriteLine("Error: Student name cannot be empty.");
        continue;
    }

    double mathGrade = GetGrade("Math");
    double englishGrade = GetGrade("English");
    double scienceGrade = GetGrade("Science");
    double average = (mathGrade + englishGrade + scienceGrade) / 3;

    Console.WriteLine();
    Console.WriteLine($"Student: {studentName}");
    Console.WriteLine($"Average: {average:F2}");

    if (average >= 75)
    {
        Console.WriteLine("Result: Passed");
        Console.WriteLine("Exit?");
        string? exit = Console.ReadLine();

        if  (exit == "yes" || exit == "Yes" || exit == "YES")
        {
            break;
        }
        else
        {
            Console.WriteLine("Unli Loop");
            continue;
        }
    }
    else
    {
        Console.WriteLine("Result: Failed");
        Console.WriteLine("Exit?");
        string? exit = Console.ReadLine();

        if  (exit == "yes" || exit == "Yes" || exit == "YES")
        {
            break;
        }

        else
        {
            Console.WriteLine("Unli Loop");
            continue;
        }
    }


}

static double GetGrade(string subject)
{
    Console.Write($"{subject} grade (0-100): ");
    
    double grade = Console.ReadLine() is string input && double.TryParse(input, out double parsedGrade) ? parsedGrade : -1;

    if (grade <0)
    {   
        Console.WriteLine("No grade less than 0 bitch");
                return GetGrade(subject);
    }
    else if (grade == 0)
    {   
        Console.WriteLine("Perfect 0 amp!. Not valid");
                return GetGrade(subject);
    }

    else if (grade >0 && grade <= 74)
    {   
        Console.WriteLine("Accepted, but you're still a noob.");
                return grade;
    }   

    else if (grade == 75)
    {   
         Console.WriteLine("Perfect! You're like a god.");
                return grade;
    }   

    else if (grade >=76 && grade <= 79)
    {   
         Console.WriteLine("Accepted, but you're still a noob.");
                return grade;
    }   

    else if (grade >= 80 && grade <= 100)
    {
         Console.WriteLine("Congrats! Lang");
        return grade;
    }

    Console.WriteLine("Invalid grade. Please enter a number from 0 to 100.");
    return GetGrade(subject);
}
