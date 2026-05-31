using System;
using System.Collections.Generic;
using System.Text;
namespace Anh_Thơ.Session_6
{
    public class Exercises_08
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Câu 1: Nhập và in chuỗi
            Console.WriteLine("CÂU 1");
            Console.WriteLine("In chuỗi: " + NhapChuoi());
            // Câu 2: Tìm độ dài chuỗi không dùng hàm thư viện
            Console.WriteLine("CÂU 2");
            Console.Write("Nhập chuỗi bất kì để tìm độ dài: ");
            string timdodaichuoi = Console.ReadLine();
            Console.WriteLine("Độ dài chuỗi: " + TimDoDaiChuoi(timdodaichuoi));
            // Câu 3: Tách các ký tự riêng lẻ
            Console.WriteLine("CÂU 3");
            Console.Write("Nhập chuỗi để tách ký tự: ");
            string chuoiCau3 = Console.ReadLine();
            TachKiTuRiengLe(chuoiCau3);
            // Câu 4: In chuỗi đảo ngược
            Console.WriteLine("CÂU 4");
            Console.Write("Nhập chuỗi để đảo ngược: ");
            string chuoiCau4 = Console.ReadLine();
            InChuoiDaoNguoc(chuoiCau4);
            // Câu 5: Đếm số từ trong chuỗi
            Console.WriteLine("CÂU 5");
            Console.Write("Nhập chuỗi để đếm số từ: ");
            string chuoi = Console.ReadLine();
            Console.WriteLine("Số từ trong chuỗi là: " + DemSoTu(chuoi));
            // Câu 6: So sánh 2 chuỗi không dùng hàm thư viện
            Console.WriteLine("CÂU 6");
            Console.Write("Nhập chuỗi thứ nhất: ");
            string s1 = Console.ReadLine();
            Console.Write("Nhập chuỗi thứ hai: ");
            string s2 = Console.ReadLine();
            int ketQuaSoSanh = SoSanhChuoi(s1, s2);
            if (ketQuaSoSanh == 0) Console.WriteLine("Hai chuỗi bằng nhau.");
            else if (ketQuaSoSanh > 0) Console.WriteLine("Chuỗi 1 lớn hơn chuỗi 2.");
            else Console.WriteLine("Chuỗi 1 nhỏ hơn chuỗi 2.");
            // Câu 7: Đếm số chữ cái, chữ số và ký tự đặc biệt
            Console.WriteLine("CÂU 7");
            Console.Write("Nhập chuỗi cần đếm các loại ký tự: ");
            string ch = Console.ReadLine();
            DemCacLoaiKyTu(ch);
            // Câu 8: Đếm số nguyên âm và phụ âm
            Console.WriteLine("CÂU 8");
            Console.Write("Nhập chuỗi để đếm nguyên âm/phụ âm: ");
            string Chuoi = Console.ReadLine();
            DemNguyenAmPhuAn(Chuoi);
            // Câu 9: Kiểm tra chuỗi con có tồn tại không
            Console.WriteLine("CÂU 9");
            Console.Write("Nhập chuỗi cha: ");
            string chuoicha = Console.ReadLine();
            Console.Write("Nhập chuỗi con cần kiểm tra: ");
            string chuoicon = Console.ReadLine();
            if (KiemTraChuoiCon(chuoicha, chuoicon))
                Console.WriteLine("Chuỗi con xuất hiện trong chuỗi cha.");
            else
                Console.WriteLine("Chuỗi con không xuất hiện trong chuỗi cha.");
            // Câu 10: Tìm vị trí xuất hiện đầu tiên của chuỗi con
            Console.WriteLine("CÂU 10");
            Console.Write("Nhập chuỗi cha: ");
            string ChuoiCha = Console.ReadLine();
            Console.Write("Nhập chuỗi con cần tìm vị trí: ");
            string ChuoiCon = Console.ReadLine();
            int viTri = TimViTriChuoiCon(ChuoiCha, ChuoiCon);
            if (viTri != -1)
                Console.WriteLine($"Chuỗi con xuất hiện đầu tiên tại vị trí (index): {viTri}");
            else
                Console.WriteLine("Không tìm thấy chuỗi con.");
            // Câu 11: Kiểm tra chữ cái và xác định hoa/thường
            Console.WriteLine("CÂU 11");
            Console.Write("Nhập một ký tự duy nhất: ");
            string nhapKyTu = Console.ReadLine();
            if (TimDoDaiChuoi(nhapKyTu) > 0)
            {
                KiemTraKyTu(nhapKyTu[0]);
            }
            // Câu 12: Đếm số lần chuỗi con xuất hiện
            Console.WriteLine("CÂU 12");
            Console.Write("Nhập chuỗi cha: ");
            string chcha = Console.ReadLine();
            Console.Write("Nhập chuỗi con cần đếm: ");
            string chcon = Console.ReadLine();
            Console.WriteLine($"Số lần xuất hiện của chuỗi con: {DemSoLanXuatHien(chcha, chcon)}");
            // Câu 13: Chèn chuỗi con trước vị trí xuất hiện đầu tiên
            Console.WriteLine("CÂU 13");
            Console.Write("Nhập chuỗi gốc: ");
            string chuoiGoc = Console.ReadLine();
            Console.Write("Nhập chuỗi cần tìm: ");
            string chuoiCanTim = Console.ReadLine();
            Console.Write("Nhập chuỗi mới cần chèn vào trước: ");
            string chuoiChen = Console.ReadLine();
            string chuoiKetQua = ChenChuoiCon(chuoiGoc, chuoiCanTim, chuoiChen);
            Console.WriteLine("Kết quả sau khi chèn: " + chuoiKetQua);
            Console.ReadLine();
        }
        // Câu 1 
        static string NhapChuoi()
        {
            string chuoi = "Huỳnh Thị Anh Thơ";
            return chuoi;
        }
        // Câu 2
        static int TimDoDaiChuoi(string s)
        {
            int dem = 0;
            foreach (char ch in s)
            {
                dem++;
            }
            return dem;
        }
        // Câu 3
        static void TachKiTuRiengLe(string s)
        {
            Console.Write("Các ký tự riêng lẻ: ");
            foreach (char ch in s)
            {
                Console.Write(ch + " ");
            }
            Console.WriteLine();
        }
        // Câu 4
        static void InChuoiDaoNguoc(string s)
        {
            int len = TimDoDaiChuoi(s);
            Console.Write("Chuỗi đảo ngược: ");
            for (int i = len - 1; i >= 0; i--)
            {
                Console.Write(s[i]);
            }
            Console.WriteLine();
        }
        // Câu 5
        static int DemSoTu(string s)
        {
            int dem = 0;
            bool tuMoi = false;
            foreach (char ch in s)
            {
                if (ch != ' ' && ch != '\t' && ch != '\n')
                {
                    if (!tuMoi)
                    {
                        dem++;
                        tuMoi = true;
                    }
                }
                else
                {
                    tuMoi = false;
                }
            }
            return dem;
        }
        // Câu 6
        static int SoSanhChuoi(string s1, string s2)
        {
            int len1 = TimDoDaiChuoi(s1);
            int len2 = TimDoDaiChuoi(s2);
            int minLen = len1 < len2 ? len1 : len2;

            for (int i = 0; i < minLen; i++)
            {
                if (s1[i] != s2[i])
                {
                    return s1[i] - s2[i]; 
                }
            }
            return len1 - len2; 
        }
        // Câu 7
        static void DemCacLoaiKyTu(string s)
        {
            int chuCai = 0, chuSo = 0, dacBiet = 0;
            foreach (char ch in s)
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))
                    chuCai++;
                else if (ch >= '0' && ch <= '9')
                    chuSo++;
                else
                    dacBiet++;
            }
            Console.WriteLine($"Chữ cái: {chuCai} | Chữ số: {chuSo} | Ký tự đặc biệt: {dacBiet}");
        }
        // Câu 8
        static void DemNguyenAmPhuAn(string s)
        {
            int nguyenAm = 0, phuAn = 0;
            foreach (char ch in s)
            {
                char c = (ch >= 'A' && ch <= 'Z') ? (char)(ch + 32) : ch;
                if (c >= 'a' && c <= 'z')
                {
                    if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                        nguyenAm++;
                    else
                        phuAn++;
                }
            }
            Console.WriteLine($"Số nguyên âm: {nguyenAm} | Số phụ âm: {phuAn}");
        }
        // Câu 9
        static bool KiemTraChuoiCon(string chuoiCha, string chuoiCon)
        {
            return TimViTriChuoiCon(chuoiCha, chuoiCon) != -1;
        }
        // Câu 10
        static int TimViTriChuoiCon(string chuoiCha, string chuoiCon)
        {
            int lenCha = TimDoDaiChuoi(chuoiCha);
            int lenCon = TimDoDaiChuoi(chuoiCon);
            if (lenCon == 0) return 0;
            if (lenCha < lenCon) return -1;
            for (int i = 0; i <= lenCha - lenCon; i++)
            {
                int j;
                for (j = 0; j < lenCon; j++)
                {
                    if (chuoiCha[i + j] != chuoiCon[j])
                        break;
                }
                if (j == lenCon) return i; 
            }
            return -1;
        }
        // Câu 11
        static void KiemTraKyTu(char ch)
        {
            if (ch >= 'A' && ch <= 'Z')
                Console.WriteLine($"Ký tự '{ch}' là chữ cái viết HOA.");
            else if (ch >= 'a' && ch <= 'z')
                Console.WriteLine($"Ký tự '{ch}' là chữ cái viết THƯỜNG.");
            else
                Console.WriteLine($"Ký tự '{ch}' KHÔNG phải là chữ cái.");
        }
        // Câu 12
        static int DemSoLanXuatHien(string chuoiCha, string chuoiCon)
        {
            int lenCha = TimDoDaiChuoi(chuoiCha);
            int lenCon = TimDoDaiChuoi(chuoiCon);
            if (lenCon == 0 || lenCha < lenCon) return 0;
            int dem = 0;
            for (int i = 0; i <= lenCha - lenCon;)
            {
                int j;
                for (j = 0; j < lenCon; j++)
                {
                    if (chuoiCha[i + j] != chuoiCon[j])
                        break;
                }
                if (j == lenCon)
                {
                    dem++;
                    i += lenCon; 
                }
                else
                {
                    i++;
                }
            }
            return dem;
        }
        // Câu 13
        static string ChenChuoiCon(string chuoiGoc, string chuoiCanTim, string chuoiChen)
        {
            int viTri = TimViTriChuoiCon(chuoiGoc, chuoiCanTim);
            if (viTri == -1) return chuoiGoc; 
            string ketQua = "";
            int lenGoc = TimDoDaiChuoi(chuoiGoc);       
            for (int i = 0; i < viTri; i++)
            {
                ketQua += chuoiGoc[i];
            }
            ketQua += chuoiChen;

            for (int i = viTri; i < lenGoc; i++)
            {
                ketQua += chuoiGoc[i];
            }
            return ketQua;
        }
    }
}