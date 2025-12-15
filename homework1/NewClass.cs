using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace homework1
{

    public class NewClass
    {   static int input1;
        static int input2;   
        
          public static void input()
        {
            Console.WriteLine("붕어빵 수량을 입력하세요");
            Console.Write("팥붕어빵 갯수:");
            input1 = int.Parse(Console.ReadLine());
            Console.Write("슈크림붕어빵 갯수:");
            input2 = int.Parse(Console.ReadLine());
        
            
        }

            public class Fishbread
    {
        public int price{get; set;}
        public int num{get; set;}
        public int sum{get; set;}
        public Fishbread(int a)
            {
                num = a;
            }

        public int cal()
        {
            this.sum = this.price * this.num;
            return sum;
        }        

    }
        static void Main(string[] args)
        {
            input();
            Fishbread a = new Fishbread(input1);
            a.price = 1000;
            Fishbread b = new Fishbread(input2);
            b.price = 2000;
            Console.WriteLine(a.cal()+b.cal());

        }
    }
}
