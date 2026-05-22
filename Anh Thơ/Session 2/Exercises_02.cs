using System;
using System.Text;
using System.Linq;
using System.Reflection.Metadata;
using System.Transactions;
namespace Anh_Thơ.Session_2
{
    public class Exercises_02
    {
        public static void Main(string[] args)
        {
            //c1();
            //c2();
            //c3();
            //c4();
            //c5();
            //c6();
            //c7();
            //c8();
            //c9();
            //c10();
            //c11();
            //c12();
            //c13();
            //c14();
            //c15();
            //c16();
            //c17();
            //c18();
            //c19();
            //c20();
        }
        public static void c1()
        {
            //1. Print Hello and Name
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 1:");
            Console.Write("Hello: ");
            Console.WriteLine("Alexandra Abramov");
        }
        public static void c2()
        {
            //2. Sum of Two Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 2:");
            Console.WriteLine("Nhập số thứ nhất:");
            double sothunhat = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai:");
            double sothuhai = double.Parse(Console.ReadLine());
            double tong = sothunhat + sothuhai;
            Console.WriteLine($"Tổng của hai số {sothunhat} và {sothuhai} là: {tong}");
        }
        public static void c3()
        {
            //3. Divide Two Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 3:");
            Console.WriteLine("Nhập số bị chia:");
            double sobichia = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số chia:");
            double sochia = double.Parse(Console.ReadLine());
            double thuong = sobichia / sochia;
            Console.WriteLine($"Thương của hai số là: {thuong}");
        }
        public static void c4()
        {
            //4. Specified Operations Results
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 4:");
            int ketqua1 = -1 + 4 * 6;
            int ketqua2 = (35 + 5) % 7;
            int ketqua3 = 14 + (-4) * 6 / 11;
            int ketqua4 = 2 + 15 / 6 * 1 - 7 % 2;
            Console.WriteLine($"-1 + 4 * 6 = {ketqua1}");
            Console.WriteLine($"(35 + 5) % 7 = {ketqua2}");
            Console.WriteLine($"14 + (-4) * 6 / 11 = {ketqua3}");
            Console.WriteLine($"2 + 15 / 6 * 1 - 7 % 2 = {ketqua4}");
        }
        public static void c5()
        {
            //5. Swap Two Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 5:");
            int a = 5, b = 6;
            Console.WriteLine("Trước khi hoán đổi: a = 5 , b = 6");
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine($"Sau khi hoán đổi: a = {a} , b = {b}");
        }
        public static void c6()
        {
            //6. Multiply Three Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 6:");
            Console.WriteLine("Nhập số thứ nhất: ");
            double s1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            double s2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ ba: ");
            double s3 = double.Parse(Console.ReadLine());
            double kq = s1 * s2 * s3;
            Console.WriteLine($"Tích của ba số: {s1} * {s2} * {s3} là: {kq}");
        }
        public static void c7()
        {
            //7. Arithmetic Operations
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 7:");
            Console.WriteLine("Nhập số thứ nhất: ");
            int so1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            int so2 = int.Parse(Console.ReadLine());
            int cong = so1 + so2;
            int tru = so1 - so2;
            int nhan = so1 * so2;
            int chia = so1 / so2;
            int chialaydu = so1 % so2;
            Console.WriteLine($"{so1} + {so2} = {cong}");
            Console.WriteLine($"{so1} - {so2} = {tru}");
            Console.WriteLine($"{so1} x {so2} = {nhan}");
            Console.WriteLine($"{so1} / {so2} = {chia}");
            Console.WriteLine($"{so1} mod {so2} = {chialaydu}");
        }
        public static void c8()
        {
            //8. Multiplication Table
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 8:");
            Console.WriteLine("Nhập bất kỳ một số:");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i <= 10; i++)
                Console.WriteLine("{0} * {1} = {2}", n, i, n * i);
        }
        public static void c9()
        {
            //9. Average of Four Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 9:");
            int[] So = new int[4];
            Console.WriteLine("Nhập số thứ nhất: ");
            So[0] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            So[1] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ ba: ");
            So[2] = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhập số thứ tư: ");
            So[3] = Convert.ToInt32(Console.ReadLine());
            int tbc = (int)So.Average();
            Console.WriteLine($"Trung bình cộng của 4 số là: {So[0]}, {So[1]}, {So[2]} và {So[3]} là: {tbc}");
        }
        public static void c10()
        {
            //10. Specified Formula of Three Numbers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 10:");
            Console.WriteLine("Nhập số thứ nhất: ");
            double x = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            double y = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ ba: ");
            double z = double.Parse(Console.ReadLine());
            double rs1 = (x + y) * z;
            double rs2 = x * y + y * z;
            Console.WriteLine($"Kết quả của các số đã cho {x}, {y} và {z} là: (x + y).z = {rs1} và x.y + y.z = {rs2}");
        }
        public static void c11()
        {
            //11. Print Age Message
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 11:");
            Console.WriteLine("Nhập số tuổi của bạn: ");
            int sotuoi = int.Parse(Console.ReadLine());
            Console.WriteLine($"You look older than {sotuoi}");
        }
        public static void c12()
        {
            //12. Repeat Numbers in Rows
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 12:");
            Console.WriteLine("Nhập số: ");
            string num = Console.ReadLine();
            Console.Write($"{num}" + " ");
            Console.Write($"{num}" + " ");
            Console.Write($"{num}" + " ");
            Console.Write($"{num}" + "\n");
            Console.Write($"{num}");
            Console.Write($"{num}");
            Console.Write($"{num}");
            Console.WriteLine($"{num}");
            Console.WriteLine("{0} {0} {0} {0}", num);
            Console.WriteLine("{0}{0}{0}{0}", num);
        }
        public static void c13()
        {
            //13. Rectangle Pattern with Number
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 13:");
            Console.WriteLine("Nhập số: ");
            int nb = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 5; i++)
            {
                if (i == 1 || i == 5)
                {
                    Console.WriteLine("{0}{0}{0}", nb);
                }
                else
                {
                    Console.WriteLine("{0} {0}", nb);
                }
            }
        }
        public static void c14()
        {

            //14. Celsius to Kelvin and Fahrenheit
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 14:");
            Console.WriteLine("Nhập độ C: ");
            double doC = double.Parse(Console.ReadLine());
            double doK = doC + 273;
            double doF = (doC * 1.8) + 32;
            Console.WriteLine($"{doC} độ C = {doK} độ K");
            Console.WriteLine($"{doC} độ C = {doF} độ F");
        }
        public static void c15()
        {
            //15. Remove Character by Index
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 15:");
            Console.WriteLine("Nhập chuỗi: ");
            string chuoi = Console.ReadLine();
            Console.WriteLine("Nhập index cần xoá: ");
            int index = int.Parse(Console.ReadLine());
            string result = chuoi.Remove(index, 1);
            Console.WriteLine($"Kết quả: {result}");
        }
        public static void c16()
        {
            //16. Swap First and Last Characters
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 16:");
            Console.WriteLine("Nhập chuỗi: ");
            string ch = Console.ReadLine();
            StringBuilder sb = new StringBuilder(ch);
            char tp = sb[0];
            sb[0] = sb[sb.Length - 1];
            sb[sb.Length - 1] = tp;
            Console.WriteLine("Chuỗi sau khi thay đổi: " + sb.ToString());
        }
        public static void c17()
        {
            //17. Add First Character to Front and Back
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 17:");
            Console.WriteLine("Nhập chuỗi: ");
            string str = Console.ReadLine();
            if (str.Length > 1)
            {
                string firstchar = str.Substring(0, 1);
                string rs = firstchar + str + firstchar;
                Console.WriteLine("Chuỗi mới: {0}", rs);
            }
            else
            {
                Console.WriteLine("Chuỗi phải có ít nhất 1 ký tự!");
            }
        }
        public static void c18()
        {
            //18. Check Positive and Negative Pair
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 18:");
            Console.WriteLine("Nhập số thứ nhất: ");
            int nb1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            int nb2 = int.Parse(Console.ReadLine());
            if (nb1 > 0 && nb2 < 0 || nb1 < 0 && nb2 > 0)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }
        public static void c19()
        {
            //19. Sum of Triple Sum of Integers
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Câu 19:");
            Console.WriteLine("Nhập số thứ nhất: ");
            double S1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            double S2 = double.Parse(Console.ReadLine());
            double tonghaiso = S1 + S2;
            if (S1 == S2)
            {
                double tongcong = 3 * tonghaiso;
                Console.WriteLine($"Kết quả bằng 3 lần của tổng: {tongcong}");
            }
            else
            {
                Console.WriteLine($"Tổng của hai số {S1} và {S2} là: {tonghaiso}");
            }
        }
        public static void c20()
        {
            //20. Absolute Difference or Double It
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("Câu 20:");
                Console.WriteLine("Nhập số thứ nhất:");
                double number1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Nhập số thứ hai:");
                double number2 = double.Parse(Console.ReadLine());
                double hieu = Math.Abs(number1 - number2);
                if (number1 > number2)
                {
                    double hieuhaiso = 2 * hieu;
                    Console.WriteLine($"Kết quả bằng hai lần giá trị tuyệt đối của hiệu: {hieuhaiso}");
                }
                else
                {
                    Console.WriteLine($"Giá trị tuyệt đối hiệu của hai số là: {hieu}");
                }
        }
    }
}

