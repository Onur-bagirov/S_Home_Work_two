using System;
using System.Threading.Tasks;
namespace S_Home_Work_two
{
    public class Program
    {
        static int Addition(int num1,int num2)
        {
            return num1 + num2;
        }
        static int Subtraction(int num1,int num2)
        {
            return num1 - num2;
        }
        static int Multiplication(int num1,int num2)
        {
            return num1 * num2;
        }
        static int Division(int num1 , int  num2)
        {
            return num1 / num2;
        }
        static async Task Main(string[] args)
        {
            Console.Write("\n\t Enter number one : ");
            int Num1 = int.Parse(Console.ReadLine());

            Console.Write("\n\t Enter number two : ");
            int Num2 = int.Parse(Console.ReadLine());

            var Add = await Task.Run(() => Addition(Num1, Num2));
            var Sub = await Task.Run(() => Subtraction(Num1, Num2));
            var Mul = await Task.Run(() => Multiplication(Num1, Num2));
            var Div = await Task.Run(() => Division(Num1, Num2));

            Console.Write($"\n\n\t Addition result       : {Add}");
            Console.Write($"\n\n\t Subtraction result    : {Sub}");
            Console.Write($"\n\n\t Multiplication result : {Mul}");
            Console.Write($"\n\n\t Division result       : {Div}");
        }
    }
}