// C# Collections
// Topic: HashSet<T>
// Concepts: Add, Remove, Contains, Count,
// UnionWith, IntersectWith, ExceptWith

using System;
using System.Collections.Generic;
public class HelloWorld {
    public static void Main(string[] args) {
       HashSet<int> s= new HashSet<int>();
     HashSet<int> s2= new HashSet<int>(){10 , 12 , 14 , 16};
        s.Add(10);
        s.Add(20);
        s.Add(30);
        s.Add(100);
        s.Add(10);
        foreach(int n in s){
            Console.Write(n + " ");
        }
        Console.WriteLine(s.Contains(10));
        s.Remove(20);
        s.UnionWith(s2);
        foreach(int n in s){
            Console.Write(n + " ");
        }
        Console.WriteLine(" ");
        s.IntersectWith(s2);
          foreach(int n in s){
            Console.Write(n + " ");
        }
        s2.ExceptWith(s);
         foreach(int n in s){
            Console.Write(n + " ");
        }
        
    }
}
Queue
