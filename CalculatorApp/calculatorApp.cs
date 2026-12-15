Console.WriteLine("==== This is use for learning git / github ====");
Console.WriteLine("==== Calculator ====");
Console.WriteLine("1. Add");
Console.WriteLine("2. Subtract");
Console.WriteLine("3. Multiply");
Console.WriteLine("4. Divide");

Console.Write("Choose: ");
int choice = int.Parse(Console.ReadLine());

Console.Write("First Number: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Second Number: ");
double num2 = double.Parse(Console.ReadLine());

double result = 0;

switch (choice)
{
    case 1:
        result = num1 + num2;
        break;

    case 2:
        result = num1 - num2;
        break;

    case 3:
        result = num1 * num2;
        break;

    case 4:
        result = num1 / num2;
        break;
        
        default:
    Console.WriteLine("Invalid Choice!");
    return;
}

Console.WriteLine($"Result: {result}");