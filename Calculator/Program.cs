using System.Xml.Serialization;

CalculatorApp();

void CalculatorApp()
{
    int firstnumber = 0;
    int secondnumber = 0;
    int result = 0;
    int choice = 0;

    Console.Write("Insert the first number >> ");
    firstnumber = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine();

    Console.Write("Insert the second number >> ");
    secondnumber = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine();

    Console.WriteLine("Choose an option from the list below");
    Console.WriteLine("1 - Add");
    Console.WriteLine("2 - Subtract");
    Console.WriteLine("3 - Multiply");
    Console.WriteLine("4 - Divide");

    while (choice < 1 || choice > 4)
        choice = Convert.ToInt32(Console.ReadLine());
    {
        if (choice < 1 || choice > 4)
        {
            Console.WriteLine("Please enter a valid option");
        }
    }

    if (choice == 1)
    {
        result = firstnumber + secondnumber;
        Console.WriteLine("The result is {0}", result);
    }

    else if (choice == 2)
    {
        result = firstnumber - secondnumber;
        Console.WriteLine("The result is {0}", result);
    }

    else if (choice == 3)
    {
        result = firstnumber * secondnumber;
        Console.WriteLine("The result is {0}", result);
    }

    else if (choice == 4)
    {
        result = firstnumber / secondnumber;
        Console.WriteLine("The result is {0}", result);
    }
}
