using System;
using System.Collections.Generic;
using System.Text;

namespace Anh_Thơ.Session_3
{
    public class Exercises_03
    {
        public static void Main(string[] args)
        {
            //Bài1();
            //Bài2();
            //Bài3();
            //Bài4();
            //Bài5();
        }
        public static void Bài1()
        {
            //Câu 1
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 1:");
            Console.WriteLine("Nhập số thứ nhất: ");
            double s1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            double s2 = double.Parse(Console.ReadLine());
            double tong = s1 + s2;
            double hieu = s1 - s2;
            double tich = s1 * s2;
            double thuong = s1 / s2;
            Console.WriteLine($"{s1} + {s2} = {tong}");
            Console.WriteLine($"{s1} - {s2} = {hieu}");
            Console.WriteLine($"{s1} * {s2} = {tich}");
            Console.WriteLine($"{s1} / {s2} = {thuong}");
        }
        public static void Bài2()
        {
            //Câu 2
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 2:");
            for (int o = -5; o <= 5; o++)
            {
                double u = Math.Pow(o, 2) + 2 * o + 1;
                Console.WriteLine($"Khi y = {o} thì x = {u}");
            }
        }
        public static void Bài3()
        {
            //Câu 3
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 3:");
            Console.WriteLine("Nhập quãng đường (kilometers): ");
            double quangduong = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số giờ: ");
            double h = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số phút: ");
            double m = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số giây: ");
            double s = double.Parse(Console.ReadLine());
            double thoigian = h + m / 60 + s / 3600;
            double kmh = quangduong / thoigian;
            double damh = kmh * 0.621371;
            Console.WriteLine($"Vận tốc km/h là: {kmh} km/h");
            Console.WriteLine($"Vận tốc dặm/h là: {damh} mph");
        }
        public static void Bài4()
        {
            //Câu 4
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 4:");
            Console.WriteLine("Nhập bán kính: ");
            double r = double.Parse(Console.ReadLine());
            double S = 4 * Math.PI * Math.Pow(r, 2);
            double V = 4 / 3 * Math.PI * Math.Pow(r, 3);
            Console.WriteLine($"Diện tích bề mặt của hình cầu S = {S:f2}");
            Console.WriteLine($"Thể tích của hình cầu V = {V:f2}");
        }
        public static void Bài5()
        {
            //Câu 5
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 5:");
            Console.WriteLine("Nhập một kí tự bất kỳ: ");
            char kitu = Console.ReadKey().KeyChar;
            char lowerkitu = char.ToLower(kitu);
            switch (lowerkitu)
            {
                case 'a':
                case 'o':
                case 'e':
                case 'u':
                case 'i':
                    Console.WriteLine($"{lowerkitu} là nguyên âm");
                    break;
                case >= '0' and <= '9':
                    Console.WriteLine($"{lowerkitu} là chữ số");
                    break;
                default:
                    Console.WriteLine($"{lowerkitu} là kí tự khác");
                    break;
            }
        }
    }
}
