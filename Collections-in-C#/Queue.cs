using System;
using System.Collections.Generic;
public class HelloWorld {
    public static void Main(string[] args) {
        Queue<string> q= new Queue<string>();
        q.Enqueue("Shruti");
        q.Enqueue("Pranay");
        q.Enqueue("Sneha");
        Console.WriteLine(" Waiting customer : ");
        foreach (string cust in q){
            Console.WriteLine(cust);
        }
        string servedCustomer= q.Dequeue();
        Console.WriteLine(servedCustomer + " servedCustomer");
        if(q.Count>0){
        Console.WriteLine("Next customer : " + q.Peek());
        }
         Console.WriteLine(" Next  Waiting customer : ");
         foreach (string cust in q){
            Console.WriteLine(cust);
        }
        
    }
}
