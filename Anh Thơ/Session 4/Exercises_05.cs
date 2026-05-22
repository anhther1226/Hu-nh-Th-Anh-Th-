using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Security;
using System.Text;
namespace Anh_Thơ.Session_4
{
    public class Exercises_05
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //PHẦN 1
            Console.WriteLine("PHẦN 1");
            //Câu 1
            Console.WriteLine("Câu 1:");
            int ketqua = TinhTong(2, 4);
            Console.WriteLine("Tổng của hai số là: " + ketqua);
            //Câu 2
            Console.WriteLine("Câu 2:");
            Console.Write("Nhập số bất kì: ");
            int nb = int.Parse(Console.ReadLine());
            Console.WriteLine(KiemTraChan(nb));
            //Câu 3
            Console.WriteLine("Câu 3:");
            Console.WriteLine("Số lớn nhất là: " + TimMax(6, 8, 0));
            //Câu 4
            Console.WriteLine("Câu 4:");
            Console.Write("Nhập số: ");
            int so = int.Parse(Console.ReadLine());
            Console.WriteLine($"{so}! = " + TinhGiaiThua(so));
            //Câu 5
            Console.WriteLine("Câu 5:");
            Console.Write("Nhập chuỗi: ");
            string chuoinhap = Console.ReadLine();
            Console.WriteLine("Chuỗi đảo ngược là: " + DaoNguocChuoi(chuoinhap));
            //PHẦN 2
            Console.WriteLine("PHẦN 2");
            //Câu 6
            Console.WriteLine("Câu 6:");
            Console.Write("Nhập số bất kì để kiểm tra: ");
            int songuyento = int.Parse(Console.ReadLine());
            Console.WriteLine(KiemTraNguyenTo(songuyento));
            //Câu 7
            Console.WriteLine("Câu 7:");
            Console.Write("Nhập số lượng phần tử Fibonacci cần in: ");
            int soluong = int.Parse(Console.ReadLine());
            InFibonacci(soluong);
            //Câu 8
            Console.WriteLine("Câu 8:");
            Console.Write("Nhập chuỗi: ");
            string chuoi = Console.ReadLine();
            int dem = DemNguyenAm(chuoi);
            Console.WriteLine($"Số lượng nguyên âm trong chuỗi: {dem}");
            //Câu 9
            Console.WriteLine("Câu 9:");
            Console.Write("Nhập x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Nhập y: ");
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine($"{x}^{y} = " + TinhLuyThua(x, y));
            //Câu 10
            Console.WriteLine("Câu 10:");
            int[] arr10 = { 4, 5, 6, 7 };
            Console.WriteLine("Điểm trung bình của mảng: " + TinhTrungBinh(arr10));
            //Câu 11
            Console.WriteLine("Câu 11:");
            Console.Write("Nhập chuỗi: ");
            string s11 = Console.ReadLine();
            Console.WriteLine("Chuỗi đối xứng? " + KiemTraDoiXung(s11));
            //Câu 12
            Console.WriteLine("Câu 12:");
            Console.Write("Nhập độ C: ");
            double doc = double.Parse(Console.ReadLine());
            Console.WriteLine($"{doc} độ C = " + CelsiusToFahrenheit(doc) + " độ F");
            //Câu 13
            Console.WriteLine("Câu 13:");
            int[] arr13 = { 10, 5, 8, 2, 9 };
            Console.WriteLine("Giá trị nhỏ nhất trong mảng: " + TimMin(arr13));
            //Câu 14
            Console.WriteLine("Câu 14:");
            Console.Write("Nhập số nguyên n: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"Tổng từng chữ số tạo nên số {n} là: " + TongCacChuSo(n));
            //Câu 15
            Console.WriteLine("Câu 15:");
            int[] arr15 = { 3, 1, 4, 2 };
            SapXepMang(arr15);
            //Câu 16
            Console.WriteLine("Câu 16:");
            Console.Write("Nhập chuỗi: ");
            string s16 = Console.ReadLine();
            Console.WriteLine("Chuỗi sau khi xóa trùng lặp: " + XoaTrungLap(s16));
            //Câu 17
            Console.WriteLine("Câu 17:");
            Console.Write("Nhập a: ");
            int a17 = int.Parse(Console.ReadLine());
            Console.Write("Nhập b: ");
            int b17 = int.Parse(Console.ReadLine());
            Console.WriteLine("UCLN của hai số là: " + UCLN(a17, b17));
            //Câu 18
            Console.WriteLine("Câu 18:");
            Console.Write("Nhập số thập phân: ");
            int dec = int.Parse(Console.ReadLine());
            Console.WriteLine("Dạng nhị phân: " + DecimalToBinary(dec));
            //Câu 19
            Console.WriteLine("Câu 19:");
            Console.Write("Nhập năm: ");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine(KiemTraNamNhuan(year));
            //Câu 20
            Console.WriteLine("Câu 20:");
            Console.Write("Nhập câu: ");
            string sentence = Console.ReadLine();
            Console.WriteLine("Số lượng từ trong câu: " + DemSoTu(sentence));
        }
        //Câu 1
        static int TinhTong(int a, int b) => a + b;
        //Câu 2
        static bool KiemTraChan(int n) => n % 2 == 0;
        //Câu 3
        static int TimMax(int a, int b, int c) => Math.Max(Math.Max(a, b), c);
        //Câu 4
        static long TinhGiaiThua(int n)
        {
            long kq = 1;
            for (int i = 1; i <= n; i++) kq *= i;
            return kq;
        }
        //Câu 5
        static string DaoNguocChuoi(string input)
        {
            char[] arr = input.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
        //Câu 6
        static bool KiemTraNguyenTo(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            for (int i = 3; i <= Math.Sqrt(n); i += 2)
                if (n % i == 0) return false;
            return true;
        }
        //Câu 7
        static void InFibonacci(int n)
        {
            int a = 0, b = 1;
            for (int i = 0; i < n; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
            Console.WriteLine();
        }
        //Câu 8
        static int DemNguyenAm(string s)
        {
            int dem = 0;
            s = s.ToLower();
            foreach (char c in s)
                if ("aeiou".Contains(c)) dem++;
            return dem;
        }
        //Câu 9
        static double TinhLuyThua(double x, int y)
        {
            double result = 1;
            int giatrituyetdoi = Math.Abs(y);
            for (int i = 1; i <= giatrituyetdoi; i++) result *= x;
            return result;
        }
        //Câu 10
        static double TinhTrungBinh(int[] arr)
        {
            if (arr.Length == 0) return 0;
            int tong = 0;
            foreach (int so in arr) tong += so;
            return (double)tong / arr.Length;
        }
        //Câu 11
        static bool KiemTraDoiXung(string s)
        {
            int left = 0, right = s.Length - 1;
            while (left < right)
            {
                if (s[left] != s[right]) return false;
                left++; right--;
            }
            return true;
        }
        //Câu 12
        static double CelsiusToFahrenheit(double c) => c * 1.8 + 32;
        //Câu 13
        static int TimMin(int[] arr)
        {
            int min = arr[0];
            foreach (int so in arr) if (so < min) min = so;
            return min;
        }
        //Câu 14
        static int TongCacChuSo(int n)
        {
            int tong = 0;
            n = Math.Abs(n);
            while (n > 0)
            {
                tong += n % 10;
                n /= 10;
            }
            return tong;
        }
        //Câu 15
        static void SapXepMang(int[] arr)
        {
            Array.Sort(arr);
            Console.WriteLine("Mảng sau khi sắp xếp tăng dần:");
            foreach (int so in arr)
            {
                Console.Write(so + " ");
            }
            Console.WriteLine();
        }
        //Câu 16
        static string XoaTrungLap(string s)
        {
            string result = "";
            foreach (char c in s)
            {
                if (!result.Contains(c))
                {
                    result += c;
                }
            }
            return result;
        }
        //Câu 17
        static int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        //Câu 18
        static string DecimalToBinary(int n)
        {
            return Convert.ToString(n, 2);
        }
        //Câu 19
        static bool KiemTraNamNhuan(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
        //Câu 20
        static int DemSoTu(string sentence)
        {
            string[] words = sentence.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }
    }
}
