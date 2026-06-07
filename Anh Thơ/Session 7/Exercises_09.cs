using System;
using System.Collections.Generic;
using System.Text;

namespace Anh_Thơ.Session_7
{
    public class Exercises_09
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //Câu 1
            Console.WriteLine("CÂU 1");
            CreateBlankFile("blank.txt");
            //Câu 2
            Console.WriteLine("CÂU 2");
            RemoveFile("blank.txt");
            //Câu 3
            Console.WriteLine("CÂU 3");
            CreateFileWithText("textfile.txt", "Xin chào, đây là nội dung!");
            //Cau 4
            Console.WriteLine("CÂU 4");
            Console.WriteLine(ReadFile("textfile.txt"));
            //Câu 5
            Console.WriteLine("CÂU 5");
            string[] arr = { "Dòng 1", "Dòng 2", "Dòng 3" };
            WriteArrayToFile("arrayfile.txt", arr);
            //Câu 6
            Console.WriteLine("CÂU 6");
            AppendText("arrayfile.txt", "Dòng bổ sung");
            //Câu 7
            Console.WriteLine("CÂU 7");
            Console.WriteLine(CopyFile("arrayfile.txt", "copyfile.txt"));
            //Câu 8
            Console.WriteLine("CÂU 8");
            MoveFile("copyfile.txt", "movedfile.txt");
            //Câu 9
            Console.WriteLine("CÂU 9");
            Console.WriteLine(ReadFirstLine("arrayfile.txt"));
            //Câu 10
            Console.WriteLine("CÂU 10");
            Console.WriteLine(ReadLastLine("arrayfile.txt"));
            //Câu 11
            Console.WriteLine("CÂU 11");
            Console.WriteLine(ReadLastNLines("arrayfile.txt", 2));
            //Câu 12
            Console.WriteLine("CÂU 12");
            Console.WriteLine(ReadSpecificLine("arrayfile.txt", 2));
            //Câu 13
            Console.WriteLine("CÂU 13");
            Console.WriteLine("Số dòng: " + CountLines("arrayfile.txt"));
            //Câu 14
            Console.WriteLine("CÂU 14");
            Console.WriteLine(PrintFolderStructure("."));
            //câu 15
            Console.WriteLine("CÂU 15");
            Console.WriteLine(StatisticCharacters("arrayfile.txt"));
            }
        static void CreateBlankFile(string path)
        {
            File.Create(path).Close();
        }
        static void RemoveFile(string path) 
        { 
            if (File.Exists(path)) File.Delete(path); 
        }
        static void CreateFileWithText(string path, string text)
        {
            File.WriteAllText(path, text);
        }
        static string ReadFile(string path)
        {
            return File.ReadAllText(path);
        }
        static void WriteArrayToFile(string path, string[] lines)
        {
            File.WriteAllLines(path, lines);
        }
        static void AppendText(string path, string text)
        {
            File.AppendAllText(path, text + Environment.NewLine);
        }
        static string CopyFile(string src, string dest) 
        { 
            File.Copy(src, dest, true); 
            return File.ReadAllText(dest); 
        }
        static void MoveFile(string src, string dest) 
        { 
            if (File.Exists(src)) File.Move(src, dest, true); 
        }
        static string ReadFirstLine(string path)
        {
            return File.ReadLines(path).First();
        }
        static string ReadLastLine(string path)
        {
            return File.ReadLines(path).Last();
        }
        static string ReadLastNLines(string path, int n)
        {
            return string.Join("\n", File.ReadLines(path).Reverse().Take(n).Reverse());
        }
        static string ReadSpecificLine(string path, int lineNumber)
        {
            return File.ReadLines(path).Skip(lineNumber - 1).First();
        }
        static int CountLines(string path)
        {
            return File.ReadLines(path).Count();
        }
        static string PrintFolderStructure(string folder)
        {
            string result = "Thư mục: " + folder + Environment.NewLine;
            foreach (string f in Directory.GetFiles(folder)) result += "File: " + f + Environment.NewLine;
            foreach (string d in Directory.GetDirectories(folder)) result += "Folder: " + d + Environment.NewLine;
            return result;
        }
        static string StatisticCharacters(string path)
        {
            string content = File.ReadAllText(path);
            int letters = content.Count(char.IsLetter);
            int digits = content.Count(char.IsDigit);
            return $"Chữ cái: {letters}, Chữ số: {digits}";
        }
        }
    }

