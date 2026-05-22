using System;
using System.Collections.Generic;
using System.Text;

namespace Anh_Thơ.Session_5
{
    public class Exercises_06
    {
            public static void Main(string[] args)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                //Tạo mảng số nguyên ngẫu nhiên
                Random rd = new Random();
                int[] arr = new int[10];
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = rd.Next(1, 50); 
                }
                Console.WriteLine("MẢNG NGẪU NHIÊN:");
                foreach (int so in arr) Console.Write(so + " ");
                Console.WriteLine();
                //Câu 1
                Console.WriteLine("Câu 1: Tính giá trị trung bình");
                Console.WriteLine("Giá trị trung bình: " + TinhTrungBinh(arr));
                //Câu 2
                Console.WriteLine("Câu 2: Kiểm tra mảng có chứa giá trị");
                Console.Write("Nhập giá trị cần kiểm tra: ");
                int val = int.Parse(Console.ReadLine());
                Console.WriteLine("Mảng có chứa giá trị này? " + KiemTraTonTai(arr, val));
                //Câu 3
                Console.WriteLine("Câu 3: Tìm chỉ số phần tử");
                Console.Write("Nhập giá trị cần tìm chỉ số: ");
                int find = int.Parse(Console.ReadLine());
                Console.WriteLine("Chỉ số của phần tử: " + TimChiSo(arr, find));
                //Câu 4
                Console.WriteLine("Câu 4: Xóa phần tử khỏi mảng");
                Console.Write("Nhập giá trị cần xóa: ");
                int remove = int.Parse(Console.ReadLine());
                int[] arrRemoved = XoaPhanTu(arr, remove);
                Console.WriteLine("Mảng sau khi xóa:");
                foreach (int so in arrRemoved) Console.Write(so + " ");
                Console.WriteLine();
                //Câu 5
                Console.WriteLine("Câu 5: Tìm giá trị lớn nhất và nhỏ nhất");
                Console.WriteLine("Giá trị lớn nhất: " + TimMax(arr));
                Console.WriteLine("Giá trị nhỏ nhất: " + TimMin(arr));
                //Câu 6
                Console.WriteLine("Câu 6: Đảo ngược mảng");
                int[] reversed = DaoNguocMang(arr);
                foreach (int so in reversed) Console.Write(so + " ");
                Console.WriteLine();
                //Câu 7
                Console.WriteLine("Câu 7: Tìm giá trị trùng lặp");
                TimTrungLap(arr);
                //Câu 8
                Console.WriteLine("Câu 8: Xóa phần tử trùng lặp");
                int[] uniqueArr = XoaTrungLap(arr);
                foreach (int so in uniqueArr) Console.Write(so + " ");
                Console.WriteLine();
                //PHẦN 2
                Console.WriteLine("PHẦN 2");
                //Câu 9: Bubble Sort
                Console.WriteLine("Câu 9: Sắp xếp 10 số nguyên bằng Bubble Sort");
                int[] arrUser = new int[10];
                for (int i = 0; i < 10; i++)
                {
                    Console.Write($"Số thứ {i + 1}: ");
                    arrUser[i] = int.Parse(Console.ReadLine());
                }
                BubbleSort(arrUser);
                Console.WriteLine("Mảng sau khi sắp xếp:");
                foreach (int so in arrUser) Console.Write(so + " ");
                Console.WriteLine();
                //Câu 10: Linear Search
                Console.WriteLine("Câu 10: Tìm từ trong câu bằng Linear Search");
                Console.Write("Nhập câu: ");
                string sentence = Console.ReadLine();
                Console.Write("Nhập từ cần tìm: ");
                string word = Console.ReadLine();
                bool found = LinearSearch(sentence, word);
                Console.WriteLine("Từ có xuất hiện trong câu? " + found);
            }
            //Câu 1
            static double TinhTrungBinh(int[] arr)
            {
                int tong = 0;
                foreach (int so in arr) tong += so;
                return (double)tong / arr.Length;
            }
            //Câu 2
            static bool KiemTraTonTai(int[] arr, int value)
            {
                foreach (int so in arr)
                    if (so == value) return true;
                return false;
            }
            //Câu 3
            static int TimChiSo(int[] arr, int value)
            {
                for (int i = 0; i < arr.Length; i++)
                    if (arr[i] == value) return i;
                return -1; 
            }
            //Câu 4
            static int[] XoaPhanTu(int[] arr, int value)
            {
                List<int> list = new List<int>(arr);
                list.Remove(value);
                return list.ToArray();
            }
            //Câu 5
            static int TimMax(int[] arr)
            {
                int max = arr[0];
                foreach (int so in arr) if (so > max) max = so;
                return max;
            }
            static int TimMin(int[] arr)
            {
                int min = arr[0];
                foreach (int so in arr) if (so < min) min = so;
                return min;
            }
            //Câu 6
            static int[] DaoNguocMang(int[] arr)
            {
                int[] reversed = new int[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                    reversed[i] = arr[arr.Length - 1 - i];
                return reversed;
            }
            //Câu 7
            static void TimTrungLap(int[] arr)
            {
                HashSet<int> seen = new HashSet<int>();
                HashSet<int> duplicates = new HashSet<int>();
                foreach (int so in arr)
                {
                    if (!seen.Add(so)) duplicates.Add(so);
                }
                if (duplicates.Count == 0) Console.WriteLine("Không có giá trị trùng lặp.");
                else
                {
                    Console.WriteLine("Các giá trị trùng lặp:");
                    foreach (int dup in duplicates) Console.Write(dup + " ");
                    Console.WriteLine();
                }
            }
            //Câu 8
            static int[] XoaTrungLap(int[] arr)
            {
                HashSet<int> set = new HashSet<int>(arr);
                int[] result = new int[set.Count];
                set.CopyTo(result);
                return result;
            }
            //Câu 9
            static void BubbleSort(int[] arr)
            {
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    for (int j = 0; j < arr.Length - i - 1; j++)
                    {
                        if (arr[j] > arr[j + 1])
                        {
                            int temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                        }
                    }
                }
            }
            //Câu 10
            static bool LinearSearch(string sentence, string word)
            {
                string[] words = sentence.Split(' ');
                foreach (string w in words)
                    if (w.Equals(word, StringComparison.OrdinalIgnoreCase)) return true;
                return false;
            }
        }
    }