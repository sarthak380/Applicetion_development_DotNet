// See https://aka.ms/new-console-template for more information
using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using static System.Runtime.InteropServices.JavaScript.JSType;



/* genrice are an allows to an defin classs method or collection with an plase holder with an datatype so they work ith an any type they minting typesefty
 */
//ArrayList list = new ArrayList();
//list.Add(10);
//list.Add("sarthak");// typesefty need to an convert to an type casting 
////Genric exmple
//List<int>number= new List<int>();
//number.Add(10);
//number.Add(20);
////number.Add("sarthak)";error compling type type chaking 


class MyClass<T>
{
    public T Data= default!;

    public void Fun()
    {
        Console.WriteLine(Data);
    }
     
}

class Genrix_labExprshan
{
    static void Main()
    {
        //MyClass<int> obj = new MyClass<int>();
        //MyClass<String> obj2 = new MyClass<String>();
        //obj2.Data = "sarthak";
        //obj2.Fun();
        //obj.Data = 2000;
        //obj.Fun();
        List<int> number = new List<int>() { 1, 2, 3, 4, 5, 6 };
        var even = number.Where(n => n % 2 == 0);
        foreach (var item in even)
        {
            Console.WriteLine(item);
        }
    }
}
//write  an two exmapl, with genrics whair we an use an geric in an comply lavel tar
//labda exrahn is ArgumentNullException short way to an write an anonomus method using the aroow oprater => 
//  Syntax=(parmaers)=>exprshan
//what is an genrix ,whay is an baterr than arry list ,what is an constrent in an genric ,what is an labda exprshan ,diffens betwwn deligit and labada 
Assing awet in an sesharam
    singcromns and uncicorances 
    1.taskes excute one by one 
    2.
