using System;

namespace Anh_Thơ.Session_1
{
    public class Exercises_01
    {
        public static void Main(string[] args)
        {
            //Câu1();
            //Câu2();
            //Câu3();
            //Câu4();
            //Câu5();
            //Câu6();
            //Câu7();
            //Câu8();
            //Câu9();
            //Câu10();

        }
        public static void Câu1()
        {
            //Câu 1: to Add/Sum Two Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 1:");
            Console.WriteLine("Nhập số thứ nhất:");
            double sothunhat = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai:");
            double sothuhai = double.Parse(Console.ReadLine());
            double tong = sothunhat + sothuhai;
            Console.WriteLine("Tổng của hai số {0} và {1} là: {2}", sothunhat, sothuhai, tong);
        }
        public static void Câu2()
        {
            //Câu 2:  to Swap Values of Two Variables
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 2:");
            int a = 2, b = 6;
            Console.WriteLine($"Trước khi hoán đổi: a = {a}, b = {b}");
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine($"Sau khi hoán đổi: a = {a}, b = {b}");
        }
        public static void Câu3()
        {
            //Câu 3: to Multiply two Floating Point Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 3:");
            Console.WriteLine("Nhập số thực thứ nhất:");
            float f1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thực thứ hai:");
            float f2 = float.Parse(Console.ReadLine());
            Console.WriteLine($"Tích của hai số thực: {f1 * f2}");
        }
        public static void Câu4()
        {
            //Câu 4: to convert feet to meter
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 4:");
            Console.WriteLine("Nhập số feet:");
            double feet = double.Parse(Console.ReadLine());
            double meter = feet * 0.3048;
            Console.WriteLine($"{feet} feet = {meter} meter");
        }
        public static void Câu5()
        {
            //Câu 5: to convert Celsius to Fahrenheit and vice versa
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 5:");
            Console.WriteLine("Chuyển đổi nhiệt độ");
            Console.WriteLine("1. Từ Celsius sang Fahrenheit");
            Console.WriteLine("2. Từ Fahrenheit sang Celsius");
            Console.WriteLine("Chọn 1 hoặc 2");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                double doC, doF;
                Console.WriteLine("Nhập độ C:");
                doC = Convert.ToDouble(Console.ReadLine());
                doF = (doC * 1.8) + 32;
                Console.WriteLine($"{doC} độ C = {doF} độ F");
            }
            else if (choice == "2")
            {
                double doC, doF;
                Console.WriteLine("Nhập độ F:");
                doF = Convert.ToDouble(Console.ReadLine());
                doC = (doF - 32) * 1.8;
                Console.WriteLine($"{doF} độ F = {doC} độ C");
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        public static void Câu6()
        {
            //Câu 6: to find the Size of data types
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 6:");
            Console.WriteLine("Kích thước của các kiểu dữ liệu trong C#:");
            Console.WriteLine($"Size of Bool: {sizeof(bool)} byte");
            Console.WriteLine($"Size of Char: {sizeof(char)} bytes (Unicode)");
            Console.WriteLine($"Size of Sbyte: {sizeof(sbyte)} byte");
            Console.WriteLine($"Size of Byte: {sizeof(byte)} byte");
            Console.WriteLine($"Size of Short: {sizeof(short)} bytes");
            Console.WriteLine($"Size of Int: {sizeof(int)} bytes");
            Console.WriteLine($"Size of Long: {sizeof(long)} bytes");
            Console.WriteLine($"Size of Float: {sizeof(float)} bytes");
            Console.WriteLine($"Size of Double: {sizeof(double)} bytes");
           Console.WriteLine($"Size of Decimal: {sizeof(decimal)} bytes");
        }
        public static void Câu7()
        {
            //Câu 7: to Print ASCII Value (tip: read character, print number of this char)
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 7:");
            Console.WriteLine("Nhập vào một kí tự:");
            char kytu = Console.ReadKey().KeyChar;
            Console.WriteLine();
            int maAscii = (int)kytu;
            Console.WriteLine($"Mã ASCII của ký tự {kytu} là: {maAscii}");
        }
    public static void Câu8()
        {
            //Câu 8: to Calculate Area of Circle
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 8:");
            Console.WriteLine("Nhập bán kính:");
            double r = double.Parse(Console.ReadLine());
            double dientich = Math.Pow(r, 2) * Math.PI;
            Console.WriteLine($"Diện tích hình tròn S = {dientich}");
        }
    public static void Câu9()
        {
            //Câu 9: to Calculate Area of Square
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 9:");
            Console.WriteLine("Nhập độ dài cạnh:");
            double canh = double.Parse(Console.ReadLine());
            double dientich = Math.Pow(canh, 2);
            Console.WriteLine($"Diện tích hình vuông S = {dientich}");
        }
    public static void Câu10()
        {
            //Câu 10: to convert days to years, weeks and days
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 10:");
            Console.WriteLine("Nhập số ngày cần chuyển đổi:");
            int totalDays = int.Parse(Console.ReadLine());
            int years = totalDays / 365;
            int remainingDaysAfterYears = totalDays % 365;
            int weeks = remainingDaysAfterYears / 7;
            int days = remainingDaysAfterYears % 7;
            Console.Write($"{totalDays} ngày tương đương với: ");
            Console.WriteLine($"{years} năm {weeks} tuần {days} ngày.");
        }
    }
}
