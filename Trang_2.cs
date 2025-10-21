using System;
using System.Collections.Generic;

internal class Program
{
    private static void Main(string[] args)
    {
        List<string> lstStrings = new List<string>() { "apple", "banana", "orange", "kiwi", "mango", "pineapple", "grape", "melon" };
        Console.WriteLine($@"Danh sách: {string.Join(", ", lstStrings)}");

        // Tính độ dài của mảng
        Func<int> count = () =>
        {
            return lstStrings.Count();
        };

        // In ra các chuỗi dài hơn 5 ký tự
        Func<List<string>> longerThan5 = () =>
        {
            List<string> lstStrings2 = new List<string>();
            foreach (string str in lstStrings) if (str.Count() > 5) lstStrings2 += str;
            return lstStrings2;
        };

        // Tìm chuỗi dài nhất trong mảng
        Func<string> longest = () =>
        {
            int max = 0;
            string longest = "";
            foreach (string str in lstStrings2) if (str.Count() > max)
                {
                    longest = str;
                    max = str.Count();
                }
            return longest;
        };

        // In ra các chuỗi có chứa chữ 'a'
        Func<List<string>> containsA = () =>
        {
            List<string> lstStrings3 = new List<string>();
            foreach (string str in lstStrings) if (str.ToLower().Contains("a")) lstStrings3 += str;
            return lstStrings3;
        };

        // Tìm chuỗi bắt đầu bằng chữ 'm'
        Func<List<string>> startM = () =>
        {
            List<string> lstStrings4 = new List<string>();
            foreach (string str in lstStrings) if (str.ToLower()[0] == 'm') lstStrings4 += str;
            return lstStrings4;
        };

        // Đếm số chuỗi có độ dài nhỏ hơn 6 ký tự
        Func<int> countLess6 = () =>
        {
            int count = 0;
            foreach (string str in lstStrings) if (str.Count() < 6) count++;
            return count;
        };

        // In ra chuỗi dài thứ hai trong mảng
        Func<string> print2ndLongest = () =>
        {
            int max = 0;
            string longest = "";
            string longest2 = "";
            foreach (string str in lstStrings) if (str.Count() >= max)
                {
                    max = str.Count();
                    longest2 = longest;
                    longest = str;
                }
        };


        // Sắp xếp mảng theo thứ tự bảng chữ cái
        
    }
}