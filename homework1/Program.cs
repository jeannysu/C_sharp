// // Console.WriteLine("정수를 입력해주세요 : ");
// // int c = int.Parse(Console.ReadLine());

// // if (c % 2 == 0){Console.WriteLine("짝수입니다");}
// // if(c%2==1) {Console.WriteLine("홀수입니다");}

// // Console.WriteLine(DateTime.Now.Year);
// // Console.WriteLine(DateTime.Now.Month);
// // Console.WriteLine(DateTime.Now.Day);
// // Console.WriteLine(DateTime.Now.Hour);
// // Console.WriteLine(DateTime.Now.Minute);
// // Console.WriteLine(DateTime.Now.Second);


// if (DateTime.Now.Hour < 11){
//     Console.WriteLine("아침");}
// else{
//     if(DateTime.Now.Hour<15) {Console.WriteLine("점심");}
//     else {Console.WriteLine("저녁");}
// }
// while(true){
// Console.WriteLine("과목을 입력하세요");
// Console.WriteLine("1. C#, 2.C 3.C++ 4.Python");
// Console.Write("과목번호");
// int subject = int.Parse(Console.ReadLine());

// if(subject == 1){
//     Console.WriteLine("R101호입니다.");
// }
// else if(subject == 2){
//     Console.WriteLine("R102호입니다.");
// }
// else if(subject == 3){
//     Console.WriteLine("R103호입니다.");
// }
// else if(subject == 4){
//     Console.WriteLine("R104호입니다.");
// }
// else {
//     Console.WriteLine("상담원에게 문의하세요"); break;
// }}

// Console.Write("입력하세요:");
// int subject = int.Parse(Console.ReadLine());

// switch(subject){
//     case 12:
//         Console.WriteLine("12월은 31일까지 입니다."); break;
//     case 1:
//         Console.WriteLine("1월은 31일까지 입니다."); break;
//     case 2:
//         Console.WriteLine("2월은 28일까지 입니다."); break;
//     case 3:
//         Console.WriteLine("3월은 31일까지 입니다."); break;
//     case 4:
//          Console.WriteLine("4월은 30일까지 입니다."); break;
//     case 5:
//         Console.WriteLine("5월은 31일까지 입니다."); break;
//     case 6:
//         Console.WriteLine("6월은 30일까지 입니다."); break;
//     case 7:
//         Console.WriteLine("7월은 31일까지 입니다."); break;
//     case 8:
//         Console.WriteLine("8월은 31일까지 입니다."); break;
//     case 9:
//         Console.WriteLine("9월은 30일까지 입니다."); break;
//     case 10:
//         Console.WriteLine("10월은 31일까지 입니다."); break;
//     case 11:
//         Console.WriteLine("11월은 30일까지 입니다."); break;
//     default:
//         break;

// }
//using System;
//static void Main(string[] args){
// Console.Write("입력하세요:");
// string subject = Console.ReadLine();
// if(subject.Contains("안녕")){
//     Console.WriteLine("안녕하세요");
// }else{
//     Console.WriteLine("^^");
// }
// while(true){
// Console.WriteLine("입력하세요");
// ConsoleKeyInfo info = Console.ReadKey();
// switch(info.Key){
//     case ConsoleKey.UpArrow:
//         Console.WriteLine("위쪽으로 이동"); break;
//     case ConsoleKey.RightArrow:
//         Console.WriteLine("오른쪽으로 이동"); break;
//     case ConsoleKey.DownArrow:
//         Console.WriteLine("아래쪽으로 이동"); break;
//     case ConsoleKey.LeftArrow:
//         Console.WriteLine("왼쪽으로 이동"); break;}}

// // }
// string [] array = {"사과", "배","포도", "딸기","바나나"};
// foreach (string item in array){
//     Console.WriteLine(item);
// }
// string input;
// for(int i =0; ; i++){
//     Console.Write("입력하세요:");
//     input = Console.ReadLine();
//     if(input=="exit"){break;}
//     else continue;
// }
// long start = DateTime.Now.Ticks;
// long count = 0;
// while (start +(10000000)>DateTime.Now.Ticks){count++;}
// Console.WriteLine(count+"번");

// Console.Write("숫자를 입력하세요:");
// int c = int.Parse(Console.ReadLine());
// for(int i=1; i<=9;i++){
//     Console.WriteLine(c+"*"+i+"="+c*i);
// }
// string input = "a, b, c";
// string[] inputs = input.Split(",");

// foreach (var item in inputs){
//     Console.WriteLine(int.Parse(item));

// }
// int x = 1;
// while (x < 50)
// {
//     Console.Clear();
//     Console.SetCursorPosition(x, 5);
//     if (x % 3 == 0)
//     {
//         Console.WriteLine(" __@");
//     }
//     else if (x % 3 == 1)
//     {
//         Console.WriteLine(" _^@");
//     }
//     else { Console.WriteLine(" ^_@"); }
//     Thread.Sleep(100);
//     x++;

// }
// List<int> list = new List<int>(){1,2,3,4};
// list.Remove(1);
// foreach (var item in list){
//     Console.WriteLine(item);
    
// }
// Console.WriteLine(list.Count); //> Length랑 동일

