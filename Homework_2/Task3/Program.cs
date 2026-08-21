


using Task3;

Console.Write("please enter number1 : ");
int number_one = int.Parse(Console.ReadLine());

Console.Write("please enter number2 : ");
int number_two = int.Parse(Console.ReadLine());

Console.Write("please enter number3 : ");
int number_three = int.Parse(Console.ReadLine());

Console.WriteLine("orginal number :");
Console.WriteLine($"number 1 : {number_one} ");
Console.WriteLine($"number 2 : {number_two} ");
Console.WriteLine($"number 3 : {number_three} ");

Statistics statistics = new Statistics(); 
statistics.AnalyzeNumber(number_one, ref number_two, out number_three);

 


Console.WriteLine("modify number :");
Console.WriteLine($"number 1 : {number_one} ");
Console.WriteLine($"number 2 : {number_two} ");
Console.WriteLine($"number 3 : {number_three} ");
