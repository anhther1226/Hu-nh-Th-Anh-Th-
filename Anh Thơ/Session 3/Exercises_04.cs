using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace Anh_Thơ.Session_3
{
    public class Exercises_04
    {
        public static void Main(string[] args)
        {
            //b1();
            //b2();
            //b3();
            //b4();
            //b5();
            //ex1();
            //ex2();
            //ex3();
            //e1();
            //e2();
            //e3();
            //e4();
            //e5();
            //e6();
            //e7();
        }
        public static void b1()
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
        public static void b2()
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
        public static void b3()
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
        public static void b4()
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
        public static void b5()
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
        public static void ex1()
        {
            //Câu 1
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 1:");
            Console.WriteLine("Nhập một số bất kì để kiểm tra: ");
            int number = int.Parse(Console.ReadLine());
            if (number % 2 == 0)
            {
                Console.WriteLine($"Số {number} là số chẵn");
            }
            else
            {
                Console.WriteLine($"Số {number} là số lẻ");
            }
        }
        public static void ex2()
        {
            //Câu 2
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 2:");
            Console.WriteLine("Nhập số thứ nhất: ");
            int nb1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            int nb2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ ba: ");
            int nb3 = int.Parse(Console.ReadLine());
            if (nb1 > nb2 && nb1 > nb3)
            {
                Console.WriteLine($"Số {nb1} là số lớn nhất");
            }
            else if (nb2 > nb1 && nb2 > nb3)
            {
                Console.WriteLine($"Số {nb2} là số lớn nhất");
            }
            else
            {
                Console.WriteLine($"Số {nb3} là số lớn nhất");
            }
        }
        public static void ex3()
        {
            //Câu 3
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 3:");
            Console.Write("Nhập giá trị cho tọa độ X: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Nhập giá trị cho tọa độ Y: ");
            int y = int.Parse(Console.ReadLine());
            switch ((x, y))
            {
                case ( > 0, > 0):
                    Console.WriteLine($"Điểm tọa độ ({x},{y}) nằm ở Góc phần tư thứ nhất");
                    break;
                case ( < 0, > 0):
                    Console.WriteLine($"Điểm tọa độ ({x},{y}) nằm ở Góc phần tư thứ hai");
                    break;
                case ( < 0, < 0):
                    Console.WriteLine($"Điểm tọa độ ({x},{y}) nằm ở Góc phần tư thứ ba");
                    break;
                case ( > 0, < 0):
                    Console.WriteLine($"Điểm tọa độ ({x},{y}) nằm ở Góc phần tư thứ tư");
                    break;
                case (0, 0):
                    Console.WriteLine($"Điểm tọa độ ({x},{y}) nằm tại Gốc tọa độ");
                    break;

                default:
                    Console.WriteLine($"Điểm tọa độ ({x},{y}) nằm trên trục tọa độ");
                    break;
            }
        }
        public static void e1()
        {
            //Câu 1
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 1:");
            Console.WriteLine("Nhập độ dài cạnh thứ nhất: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập độ dài cạnh thứ hai: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập độ dài cạnh thứ ba: ");
            double c = double.Parse(Console.ReadLine());
            if (Math.Abs(b - c) < a && a < b + c)
            {
                if (a == b && b == c)
                {
                    Console.WriteLine("Đây là tam giác đều");
                }
                else if (a == b || b == c || c == a)
                {
                    Console.WriteLine("Đây là tam giác cân");
                }
                else
                {
                    Console.WriteLine("Đây là tam giác thường");
                }
            }
            else
            {
                Console.WriteLine("Đây không phải là tam giác");
            }
        }
        public static void e2()
        {
            //Câu 2
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 2:");
            int[] So = new int[10];
            Console.WriteLine("Nhập số thứ nhất: ");
            So[0] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            So[1] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ ba: ");
            So[2] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ tư: ");
            So[3] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ năm: ");
            So[4] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ sáu: ");
            So[5] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ bảy: ");
            So[6] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ tám: ");
            So[7] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ chín: ");
            So[8] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ mười: ");
            So[9] = Convert.ToInt32(Console.ReadLine());
            int sum = (int)So.Sum();
            int average = (int)So.Average();
            Console.WriteLine($"Tổng của 10 số: {sum}");
            Console.WriteLine($"Trung bình cộng của 10 số: {average}");
        }
        public static void e3()
        {
            //Câu 3
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 3:");
            Console.WriteLine("Nhập một số bất kì: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine("{0} * {1} = {2}", n, i, n * i);
            }
        }
        public static void e4()
        {
            //Câu 4
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 4:");
        }
        public static void e5()
        {
            //Câu 5
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 5:");
            Console.WriteLine("Nhập số lượng số hạng: ");
            int sohang = int.Parse(Console.ReadLine());
            double tongcacsohang = 0.0;
            for (int t = 1; t <= sohang; t++)
            {
                double giatrisohang = 1.0 / t;
                tongcacsohang += giatrisohang;
                if (t < sohang)
                {
                    Console.Write($"1/{t} + ");
                }
                else
                {
                    Console.WriteLine($"1/{t} = {tongcacsohang}");
                }
            }
        }
        public static void e6()
        {
            //Câu 6
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 6:");
            Console.WriteLine("Tìm số hoàn hảo");
            Console.WriteLine("Nhập số bắt đầu: ");
            int start = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số kết thúc: ");
            int end = int.Parse(Console.ReadLine());
            for (int i = start; i <= end; i++)
            {
                int tonguoc = 0;
                for (int p = 1; p <= i / 2; p++)
                {
                    if (i % p == 0)
                    {
                        tonguoc += p;
                    }
                }
                if (tonguoc == i && i > 1)
                {
                    Console.WriteLine($"Số {i} là số hoàn hảo");
                }
            }
        }
        public static void e7()
        {
            //Câu 7
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 7:");
            Console.WriteLine("Nhập một số nguyên bất kỳ để kiểm tra: ");
            int songuyento = int.Parse(Console.ReadLine());
            if (songuyento > 2 && songuyento % 1 == 0 && songuyento % songuyento == 0)
            {
                Console.WriteLine($"Số {songuyento} là số nguyên tố");
            }
            else
            {
                Console.WriteLine($"Số {songuyento} không phải là số nguyên tố");
            }
        }
    }
}
