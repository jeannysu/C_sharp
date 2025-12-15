// // // See https://aka.ms/new-console-template for more information
// // // Console.WriteLine("한빛\t아카데미");
// // // Console.WriteLine("한빛\n아카데미");
// // Console.WriteLine("안녕하세요"[0]);
// // Console.WriteLine("안녕하세요"[1]);

// //  Console.WriteLine(sizeof(int));
// //   Console.WriteLine(sizeof(uint));
// //    Console.WriteLine(sizeof(float));
// //     Console.WriteLine(sizeof(double));
// //     Console.WriteLine(sizeof(char));
// //     Console.WriteLine(sizeof(bool));
// //     Console.WriteLine(sizeof(byte));
// string a = "안녕하세요!";
// Console.WriteLine(a[0]);
// Console.WriteLine(a[4]);
// Console.WriteLine(a[5]);
// // Console.WriteLine(sizeof(a));
// Console.WriteLine(a.Length);

// int _int = 10;
// long _long = 12794071240;
// float _float = 52.273F;
// double _double = 52.273;
// char _char = 'a';
// string _string = "abcd";
// bool _bool = true;
// Console.WriteLine(_int.GetType());
// Console.WriteLine(_long.GetType());
// Console.WriteLine(_float.GetType());
// Console.WriteLine(_double.GetType());
// Console.WriteLine(_char.GetType());
// Console.WriteLine(_string.GetType());
// Console.WriteLine(_bool.GetType());
// class Program
// {
//     static void Main(string[] args)
//     {
//         Console.Write("입력하세요:");
//         string input = Console.ReadLine();
        
//         Console.WriteLine(input);
//     }
// }
Console.WriteLine("입력하세요:");
string input = Console.ReadLine();
int C = int.Parse(input);
int F = C * 9/5 +32;
Console.WriteLine(F);
