//Write a C# Sharp program to accept two integers and check whether they are equal or not.

Console.WriteLine("Enter first number:");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter second number:");
int num2 = Convert.ToInt32(Console.ReadLine());

// Output to the console whether the numbers are equal or not using shorthand if -else statement.
Console.WriteLine((num1 == num2) ? "The numbers are equal" : "The numbers are not equal");
