using System;
using System.Runtime.InteropServices;

// class Program
// {   
//     class Product
//     {
//         public int a;
//         public string b="default";
//         public Product(int a, string b){this.a = a; this.b = b;}
//     }
//     public static void Main(string[] args)
//     {
//         Product a = new Product(1, "안녕 ");
//         Console.WriteLine(a.a + a.b);

//     }
// }
// class Program
// {   
//     class MyMath
//     {
//         public string a = "default";
//         public int grade;

//     }
//     public static void Main(string[] args)
//     {

//         List<MyMath> list = new List<MyMath>(){
//         new MyMath(){a = "ghddkf11", grade = 1},
//         new MyMath(){a = "ghddkf22", grade = 2},
//         new MyMath(){a = "ghddkf33", grade = 3},
//         new MyMath(){a = "ghddkf44", grade = 2},};

//         foreach (var i in list)
//         {
//             Console.WriteLine($"{i.a}:{i.grade}");

//         }


//     }
// }
// using System;
// class Program
// {   
//     class Randnum
//     {
//         Random r = new Random();
//         int t;
//         bool tf;
//         string[] mate = new string[]{"강동호", "김재현", "성찬", 
//                                   "김지니수", "서재윤", "임현택", 
//                                   "한민수", "안가빈", "임수인",
//                                   "박하연", "김동수", "이성진",
//                                   "이승연", "김민지", "김민찬",
//                                   "이형주", "최재빈","김용찬" };
//         int [] lunch  = new int[18];
//         int len = 0;

//         public void print()
//         {   for(int i=0; i< 6; i++){
//                 Console.Write($"{i+1}조 :");
//                 for(int j=0;j<3; j++)
//                 {
//                     int h = lunch[3*i+j];
//                     if(h>=lunch.Length){break;}
//                     Console.WriteLine($"{mate[h]}");
//                 }
//                 }
//         }
//         public void group()
//         {
//             while (len < 18)
//             {
//                  t = r.Next(0,18);
//                  tf = false;

//                  for (int i=0; i < len; i++)
//                 {
//                     if (lunch[i] == t)
//                     {
//                         tf= true; break;
//                     }}
//                     if(!tf)
//                     {
//                         lunch[len] = t;
//                         len++;
//                     }
//             }
//         }
//     }
//     public static void Main(string[] args)
//     {
//         Randnum a = new Randnum();
//         a.group();
//         a.print();
//     }
//     }

// using System;
// class Program
// {   
//     class Randnum
//     {

//         List<string[]> inputs = new List<string[]>();
//         string input="";
//         int order_num;
//         string name="";
//         string phone_num="";
//         string memo="";
  

//         public void print()
//         {   for (int i=0; i<inputs.Count;i++){
                
//                 name = inputs [i][0];
//                 phone_num = inputs [i][1];
//                 memo = inputs [i][2];

//             Console.WriteLine($"{i},{name},{phone_num},{memo}");
//             }
//         }
//         public void loops()
//         {
//             while (true)
//             {
//             Console.WriteLine("1. 친구추가 2. 친구삭제 3. 전체출력");
//             Console.Write("메뉴:");

//             order_num = int.Parse(Console.ReadLine());




//                 if (order_num ==1)
//                 {
//                     Console.Write("이름, 전화번호, 메모형식으로 입력:");

//                     input = Console.ReadLine();
//                     string[] input1 = input.Split(",");
//                     Console.Write("저장완료");
//                     if(input1.Length>3){Console.Write("잘못된 서식입니다.");}
//                     inputs.Add(input1);
//                 }
//                 else if (order_num ==2)
//                 {
//                     Console.WriteLine("삭제대상번호(인덱스)를 입력:"); 
//                         int c = int.Parse(Console.ReadLine());
//                         if(c<0 || c>=inputs.Count){
//                             Console.WriteLine("해당 인덱스가 없습니다."); continue;
//                         }
//                     inputs.RemoveAt(c);
//                     Console.WriteLine("삭제완료");
//                 }
//                 else if (order_num == 3)
//                 {

//                     print();
//                 }

//                 else {Console.WriteLine("번호를 제대로 입력하세요:");}

//             }
            
//         }

//     }
//     public static void Main(string[] args)
//     {
//         Randnum a = new Randnum();
//         a.loops();
//     }
//     }
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Security.Cryptography.X509Certificates;
// using System.Threading.Tasks;

// namespace project1
// {
//      class Program
//     {
//         class Point
//         {
//             int x;
//             int y;
//             ~Point(){}
//             public void draw(){
//                 Console.WriteLine($"[{x}], [{y}]");
//             }
//             public void draw(bool delete)
//             {   if(!delete){
                
//                 Console.WriteLine($"[{x}], [{y}]를 삭제했습니다.");}
//             }
//             public int getX(int x){
//                 this.x= x;
            
//                 return x; 
               
//             }
//             public int getY(int y){
         
//                 this.y = y;
            
//                 return y;
//             }
//         }

//             public static void Main(string[]args)
//         {
//             Point a = new Point();
//             Point b = new Point();
//             a.getX(5); a.getY(5); 
//             b.getX(10); b.getY(10);

//             a.draw();
//             b.draw();
//             a.draw(false);
//             b.draw(false);
//         }
//     }
// }
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Security.Cryptography.X509Certificates;
// using System.Threading.Tasks;

// namespace project1
// {
//         class Point{
//             public string name="";
//             public int price=0;
//             public int id=0;
//             private static int counter=0;
//             public Point(){counter++;}
//             public Point(string name, int price, int id){
//             this.name = name;
//             this.price = price;
//             this.id = id;
//             counter++;
//         }
//         public int get_counter(){
//             return counter;
//         }
//         }
//      class Program{            
//         public static void Main(string[]args){
//                 Point q = new Point();
//                 Point a = new Point("김지니수", 1000,1);
//                 Console.WriteLine($"{a.name}, {a.price}, 생성자가 생성된 개수:{a.get_counter()}");

//             }
//         }            
// }
// namespace project1
// {
//         class Fibonacci{
//             private static Dictionary<int, long> memo = new Dictionary<int, long>();
//             public long Fibo(int i){
//                 if(i<=0){return 0;}
//                 if(i<=1){return 1;}
//                 if (memo.ContainsKey(i)) { return memo[i]; } 
//                 else{
//                     long value = Fibo(i - 2) + Fibo(i - 1); memo[i] = value; 
//                     return value;
//                 }
//             }


        
//      class Program{            
//         public static void Main(string[]args){
//                 Fibonacci a = new Fibonacci();

                    
//                         Console.WriteLine(a.Fibo(40));
//                         Console.WriteLine(a.Fibo(100));

//             }
//         }
// }
// }

// using System;
// using System.Collections.Generic;
// namespace project1{
// class Animal
// {
//     public virtual void Eat()
//     {
//         Console.WriteLine("Animal eats");
//     }
// }

// class Dog : Animal
// {
//     public override void Eat()
//     {
//         Console.WriteLine("강아지 사료를 먹습니다.");
//     }
// }

// class Cat : Animal
// {
//     public override void Eat()
//     {
//         Console.WriteLine("고양이 사료를 먹습니다.");
//     }
// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         List<Animal> animals = new List<Animal>();

//         for (int i = 0; i < 5; i++)
//             animals.Add(new Dog());

//         for (int i = 0; i < 3; i++)
//             animals.Add(new Cat());

//         foreach (Animal a in animals)
//             a.Eat();
//     }
// }

// }
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
namespace project1{
class Base
{
    public void service(string state)
    {
        if(state == "낮"){day();}
        else{night();}
    }
    public virtual void day(){
        Console.WriteLine("낮");
    }
    public virtual void night(){
        Console.WriteLine("night");
    }
}
class MyBase : Base
    {
    public new void service(string state) 
    {
        if(state == "낮"){day();}
        else if (state =="오후"){afternoon();}
        else{night();}
    }
    public override void day(){
        Console.WriteLine("낮에는 열심히 일하자");
    }
    public void afternoon(){
        Console.WriteLine("오후");
    }
    public override void night()
        {
            base.night();
        }
    }

class Program
{
    static void Main(string[] args)
    {
        Base base1 = new Base();
        base1.service("낮");
        base1.service("밤");
        base1.service("오후");
    }
}

}