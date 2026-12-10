// C# Collections
// Topic: Dictionary<TKey, TValue>
// Concepts: Add, Remove, ContainsKey, ContainsValue,
// TryGetValue, Keys, Values, Count
using System;
using System.Collections.Generic;
public class HelloWorld {
    public static void Main(string[] args) {
       Dictionary<int , string> students= new Dictionary<int , string>();
        students.Add(1, "shruti");
        students.Add(2, "pranay");
        students.Add(3, "sneha");
        students.Add(4, "Rhythm");
        Console.WriteLine(students.ContainsKey(5));
         Console.WriteLine(students.ContainsValue("pranay"));
       Console.WriteLine(string.Join(",", students));
        
        Console.WriteLine(students[1]);
        if(students.TryGetValue(2, out string name)){
            Console.WriteLine(name);
        }
        else{
            Console.WriteLine("student not found");
        }
        Console.WriteLine(students.Count);
        Console.WriteLine(students.Remove(4));
         Console.WriteLine(string.Join(",", students));
        foreach (int id in students.Keys){
            Console.WriteLine(id);
        }
        foreach(string n in students.Values){
            Console.WriteLine(n);
            
        }
         foreach ( KeyValuePair< int , string>  stud in students ){
             Console.WriteLine(stud.Key + " : "+ stud.Value);
         }
    }
}

