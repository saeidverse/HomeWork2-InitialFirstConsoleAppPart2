

using Task4;




Console.Write("Enter the array length : ");
int arrayLength = int.Parse(Console.ReadLine());

int[] arrayNumbers = new int[arrayLength];
int max = 0;
double average;

for (int i = 0; i < arrayLength; i++)
{
    Console.Write($"Enter the array an  member[{i}] :  ");
    arrayNumbers[i] = int.Parse(Console.ReadLine());
}

ArrayAnalyzer arrayAnalyzer = new ArrayAnalyzer();
arrayAnalyzer.AnalyzArray(arrayNumbers,ref  max,out average);


Console.WriteLine($"max :{max}");
Console.WriteLine($"average :{average}");



Console.ReadKey();
