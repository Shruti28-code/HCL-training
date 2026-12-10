using System;
using System.Collections.Generic;
public class HelloWorld {
    public static void Main(string[] args) {
        Stack<string> st= new Stack<string>();
    st.Push("type hello");
        st.Push("Change font");
        st.Push("make bold");
        st.Push("change color");
        Console.WriteLine(" Current Actions  : ");
        foreach (string act in st){
            Console.WriteLine(act);
        }
        string lastAction= st.Pop();
        Console.WriteLine("\n " +lastAction + ":  last action");
       
         Console.WriteLine("\nReamining action : ");
         foreach (string cust in st){
            Console.WriteLine(cust);
        }
        Console.WriteLine("\n Ctrl z undo operation");
            st.Push(lastAction);
                Console.WriteLine("\n Current Actions  : ");
        foreach (string act in st){
            Console.WriteLine(act);
        }
        
    }
}
