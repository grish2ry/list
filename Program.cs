using System;
using System.Collections.Generic;
using System.IO;

public class Tests
{
    public static string Test(IList<int> list)
    {
        var oldOut = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);

        list.Add(1);
        list.Add(7182);
        list.Add(2);
        list.Add(2);
        list.Add(1);
        list.Add(1298);
        list.Add(22);
        list.Add(-1);
        Console.WriteLine($"Count: {list.Count}");
        Console.WriteLine($"list[0]: {list[0]}");
        
        list[1] = 20;
        Console.WriteLine($"list[1]: {list[1]}");
        
        list.Remove(2);
        Console.WriteLine($"After remove Count: {list.Count}");
        
        foreach (var item in list)
            Console.Write($"{item} ");
        Console.WriteLine();
        
        list.Clear();
        Console.WriteLine($"After clear: {list.Count}");
        Console.SetOut(oldOut);
        return writer.ToString();
    }

    public static void Compare()
    {
        Console.WriteLine("Сравнение листов");

        string listResult = Test(new List<int>());
        
        string myListResult = Test(new MyLinkedList<int>());
        
        bool equal = listResult == myListResult;
        Console.WriteLine($"\nРезультаты одинаковы: {equal}");
        
        if (!equal)
        {
            Console.WriteLine("\nРазные результаты:");
            Console.WriteLine($"List:      {listResult}");
            Console.WriteLine($"MyLinkedList: {myListResult}");
        }
    }
    public static void TestCompareTo()
    {
        Console.WriteLine("\nIComparable");
        
        var list1 = new MyLinkedList<int> { 1, 2, -1, 1, 1 };
        var list2 = new MyLinkedList<int> { 1, 33, 828, 12, 1, 1 };
        
        int result = list1.CompareTo(list2);
        Console.WriteLine($"list1 (5 элемента) < list2 (6 элемента): {result < 0}");
    }

    public static void TestClone()
    {
        Console.WriteLine("\nIColoneable");
        var original = new MyLinkedList<int> { 1, 2, 3, 7777, 191, 10000000 };
        var clone = (MyLinkedList<int>)original.Clone();
        
        original.Add(4);
        
        Console.WriteLine($"Оригинал: {string.Join(",", original)}");
        Console.WriteLine($"Клон: {string.Join(",", clone)}");
        Console.WriteLine($"Клон не изменился: {clone.Count == 6}");
    }
    
    public static void TestSort()
    {
        Console.WriteLine("\nSort");
        var list = new MyLinkedList<int> { 3, 1, 2, 1231, 222, 1, 12312313 };
        Console.WriteLine($"До: {string.Join(",", list)}");
        
        list.Sort();
        Console.WriteLine($"После: {string.Join(",", list)}");
    }
}

class Program
{
    static void Main()
    {
        Tests.Compare();
        Tests.TestCompareTo();
        Tests.TestClone();
        Tests.TestSort();
        Console.ReadKey();
    }
        
}