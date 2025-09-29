Console.Write("Insert the first number of this sum >> ");
int firstnumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine();

Console.Write("Insert the second number of this sum >> ");
int secondnumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine();

int result = firstnumber + secondnumber;

Console.WriteLine("The sum of {0} and {1} is {2}", firstnumber, secondnumber, result);