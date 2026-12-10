// C# Collections
// Topic: List<T>
// Concepts: Add, Insert, Remove, RemoveAt,
// Contains, Reverse, Count

using System;
using System.Collections.Generic;


public class HelloWorld 
{
    public static void Main(string[] args) 
    {
        List<string> li = new List<string>();
        li.Add("shruti");
        li.Add("pranay");
        li.Add("sneha");
        li.Insert(2, "rohit");
       // li.Remove("shruti");


        // li.clear(); // clear all the elements
       Console.WriteLine(string.Join("," , li));
        li.RemoveAt(1);
      Console.WriteLine(  li.Contains("pranay"));
        li.Reverse();
        Console.WriteLine(string.Join("," , li));
        for (int i = 0; i < li.Count; i++) 
        {
            Console.WriteLine(li[i]);
        }
    }
}
