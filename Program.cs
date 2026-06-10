using System.Linq.Expressions;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //========================== TASK 1 ==================================
            //int[] A = new int[5];
            //double[,] B = new double[3, 4];
            //Random rnd = new Random();

            //double max, min, sum = 0, dob = 1, sumP = 0, sumNP = 0;

            //Console.WriteLine("Enter 5 elements of array A:");
            //for (int i = 0; i < A.Length; i++)
            //    A[i] = int.Parse(Console.ReadLine());

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i, j] = rnd.NextDouble() * 100;
            //    }
            //}

            //max = A[0];
            //min = A[0];
            //Console.WriteLine("------------- ARRAY A -------------\n");
            //for (int i = 0; i < A.Length; i++)
            //{
            //    Console.Write($"{A[i]} ");
            //    if (A[i] > max) max = A[i];
            //    if (A[i] < min) min = A[i];
            //    sum += A[i];
            //    dob *= A[i];
            //    if (A[i] % 2 == 0) sumP += A[i];

            //}
            //Console.WriteLine($"\n\nMax = {max}\nMin = {min}\n" +
            //    $"Sum of all elements: {sum}\n" +
            //    $"Dobutok of all elements: {dob}\n" +
            //    $"Sum of all pair elements: {sumP}");
            //Console.WriteLine("=====================================\n");

            //max = B[0, 0];
            //min = B[0, 0];
            //sum = 0;
            //dob = 1;

            //Console.WriteLine("\n------------- ARRAY B -------------\n");
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        Console.Write($"{B[i, j],20} ");
            //        if (B[i, j] > max) max = B[i, j];
            //        if (B[i, j] < min) min = B[i, j];
            //        sum += B[i, j];
            //        dob *= B[i, j];
            //        if (j % 2 != 0) sumNP += B[i, j];
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine($"\nMax = {max}\nMin = {min}\n" +
            //    $"Sum of all elements: {sum}\n" +
            //    $"Dobutok of all elements: {dob}\n" +
            //    $"Sum of all not pair stovbez elements: {sumNP}");
            //Console.WriteLine("=====================================\n");
            //=====================================================================









            //========================== TASK 2 ==================================
            //int[,] arr = new int[5, 5];
            //Random rnd = new Random();
            //int max, min, max_i, max_j, min_i, min_j;

            //Console.WriteLine("Array:");
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        arr[i, j] = rnd.Next(-100, 101);
            //        Console.Write($"{arr[i, j],4} ");
            //    }
            //    Console.WriteLine();
            //}
            //max = arr[0, 0];
            //max_i = 0;
            //max_j = 0;
            //min = arr[0,0];
            //min_i = 0;
            //min_j = 0;

            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        if (arr[i, j] > max)
            //        {
            //            max = arr[i, j];
            //            max_i = i;
            //            max_j = j;
            //        }

            //        if (arr[i, j] < min)
            //        {
            //            min = arr[i, j];
            //            min_i = i;
            //            min_j = j;
            //        }
            //    }
            //}

            //int maxPos = max_i * arr.GetLength(1) + max_j;
            //int minPos = min_i * arr.GetLength(1) + min_j;
            //int start = Math.Min(minPos, maxPos);
            //int end = Math.Max(minPos, maxPos);

            //int sum = 0;

            //for (int pos = start + 1; pos < end; pos++)
            //{
            //    int i = pos / arr.GetLength(1);
            //    int j = pos % arr.GetLength(1);

            //    sum += arr[i, j];
            //}

            //Console.WriteLine($"\nMin = {min} ({min_i},{min_j})");
            //Console.WriteLine($"Max = {max} ({max_i},{max_j})");
            //Console.WriteLine($"Sum between min and max = {sum}");
            //=====================================================================











            //========================== TASK 3 ==================================
            //string text, result = "";

            //Console.WriteLine("Enter some text");
            //text = Console.ReadLine();
            //foreach(char c in text)
            //{
            //    if(c >= 'a' && c <= 'z')
            //    {
            //        result += (char)((c - 'a' + 3) % 26 + 'a');
            //    }
            //    else
            //    {
            //        result += c;
            //    }
            //}
            //Console.WriteLine($"Encrypted: {result}");


            //string decrypted = "";
            //foreach (char c in result)
            //{
            //    if (c >= 'a' && c <= 'z')
            //    {
            //        decrypted += (char)((c - 'a' - 3 + 26) % 26 + 'a');
            //    }
            //    else
            //    {
            //        decrypted += c;
            //    }
            //}

            //Console.WriteLine($"Decrypted: {decrypted}");
            //=====================================================================









            //========================== TASK 4 ==================================
            //int[,] A = new int[5,5];
            //int[,] B = new int[5,5];
            //Random rnd = new Random();

            //Console.WriteLine("Array A:");
            //for(int i = 0; i<A.GetLength(0); i++)
            //{
            //    for(int j = 0; j<A.GetLength(1); j++)
            //    {
            //        A[i,j] = rnd.Next(100);
            //        Console.Write($"{A[i,j],3} ");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n\n----------------------------\n");
            //Console.WriteLine("Array B:");
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i,j] = rnd.Next(100);
            //        Console.Write($"{B[i,j],3} ");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n======================\n\nA * number 7:");
            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        Console.Write($"{A[i,j] * 7,6}");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n======================\n\nA + B:");
            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        Console.Write($"{A[i, j] + B[i,j],6}");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n======================\n\nA * B:");
            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        Console.Write($"{A[i, j] * B[i, j],6}");
            //    }
            //    Console.WriteLine();
            //}
            //=====================================================================







            //========================== TASK 5 ==================================
            //string expression;
            //int a, b;
            //Console.WriteLine("Enter expression:");
            //expression = Console.ReadLine();
            //if(expression.Contains('+'))
            //{
            //    string[] parts = expression.Split('+');

            //    a = int.Parse(parts[0]);
            //    b = int.Parse(parts[1]);

            //    Console.WriteLine($"{a} + {b} = {a + b}");
            //}
            //else if (expression.Contains('-'))
            //{
            //    string[] parts = expression.Split('-');

            //    a = int.Parse(parts[0]);
            //    b = int.Parse(parts[1]);

            //    Console.WriteLine($"{a} - {b} = {a - b}");
            //}
            //=====================================================================








            //========================== TASK 6 ==================================
            //string text;

            //Console.Write("Enter text: ");
            //text = Console.ReadLine();

            //char[] chars = text.ToCharArray();

            //bool newSentence = true;

            //for (int i = 0; i < chars.Length; i++)
            //{
            //    if (newSentence && char.IsLetter(chars[i]))
            //    {
            //        chars[i] = char.ToUpper(chars[i]);
            //        newSentence = false;
            //    }

            //    if (chars[i] == '.' || chars[i] == '!' || chars[i] == '?')
            //    {
            //        newSentence = true;
            //    }
            //}

            //Console.WriteLine(new string(chars));
            //=====================================================================







            //========================== TASK 7 ==================================
            //string text;

            //Console.Write("Enter text: ");
            //text = Console.ReadLine();

            //char[] chars = text.ToCharArray();
            //char[] chars2 = text.ToCharArray();

            //int count = 0;

            //for (int i = 0; i <= chars.Length - 3; i++)
            //{
            //    if (chars[i] == 'd' &&
            //        chars[i + 1] == 'i' &&
            //        chars[i + 2] == 'e')
            //    {
            //        chars2[i] = '*';
            //        chars2[i + 1] = '*';
            //        chars2[i + 2] = '*';
            //        count++;
            //    }
            //}

            //Console.WriteLine(new string(chars2));
            //Console.WriteLine($"Found: {count}");
            //=====================================================================







            //========================== TASK 8 ==================================
            //string text, result = "";
            //int key;

            //Console.WriteLine("Enter some text");
            //text = Console.ReadLine();
            //Console.WriteLine("Enter key");
            //key = int.Parse(Console.ReadLine());
            //foreach (char c in text)
            //{
            //    if (c >= 'a' && c <= 'z')
            //    {
            //        result += (char)((c - 'a' + key) % 26 + 'a');
            //    }
            //    else
            //    {
            //        result += c;
            //    }
            //}
            //Console.WriteLine($"Encrypted: {result}");
            //=====================================================================








            //========================== TASK 9 ==================================
            //string text;
            //int x, y, num;
            //Console.WriteLine("Enter array size and number: (x y n)");
            //text = Console.ReadLine();

            //string[] parts = text.Split(' ');
            //x = int.Parse(parts[0]);
            //y = int.Parse(parts[1]);
            //num = int.Parse(parts[2]);

            //int[,] A = new int[x, y];
            //Random rnd = new Random();

            //Console.WriteLine("Array A:");
            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        A[i, j] = rnd.Next(100);
            //        Console.Write($"{A[i, j],3} ");
            //    }
            //    Console.WriteLine();
            //}
            
            //Console.WriteLine("\n======================\n\nA * number " + num + ":");
            //for (int i = 0; i < A.GetLength(0); i++)
            //{
            //    for (int j = 0; j < A.GetLength(1); j++)
            //    {
            //        Console.Write($"{A[i, j] * num,7}");
            //    }
            //    Console.WriteLine();
            //}
            //=====================================================================








        }
    }
}
