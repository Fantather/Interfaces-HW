using Interfaces_HW;

MyArray arr = new MyArray {1, 2, 3, 3, 3, 4, 5, 6 };
int numForTask = 3;

Console.WriteLine($"Array: {arr.ToString()}\n");
Console.WriteLine("Task 1");
Console.WriteLine($"The number of values smaller than {numForTask}: {arr.Less(numForTask)}");
Console.WriteLine($"The number of values larger than {numForTask}: {arr.Greater(numForTask)}");
Console.WriteLine();


Console.WriteLine("Task 2");
Console.Write($"Even values: ");
arr.ShowEven();

Console.Write($"\nOdd values: ");
arr.ShowOdd();
Console.WriteLine("\n");


Console.WriteLine("Task 3");
Console.WriteLine($"The number of unique values: {arr.CountDistinct()}");
Console.WriteLine($"The number of array elements equal to three {numForTask}: {arr.EqualToValue(numForTask)}");
Console.WriteLine();