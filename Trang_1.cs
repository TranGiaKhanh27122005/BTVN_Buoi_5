using System;
using System.Collections.Generic;

internal class Program
{
    private static void Main(string[] args)
    {
        List<int> num = new List<int>() { 20, 81, 97, 63, 72, 11, 20, 15, 33, 15, 41, 20 };
        Console.WriteLine($"Danh sách: {string.Join(", ", num)}");

        // Tính tổng các số lớn hơn 50
        Func<int> sum50 = () =>
        {
            int sum = 0;
            foreach (int i in num) if (i > 50) sum += i;
            return sum;
        };

        // Đếm các số lớn hơn 30
        Func<int> count30 = () =>
        {
            int count = 0;
            foreach (int i in num) if (i > 30) count++;
            return count;
        };

        // Tìm số lớn nhất
        Func<int> max = () =>
        {
            int m = int.MinValue;
            foreach (int i in num) if (i > m) m = i;
            return m;
        };

        // Trung bình số lẻ
        Func<double> avgOdd = () =>
        {
            int sum = 0, count = 0;
            foreach (int i in num) if (i % 2 == 1)
            {
                sum += i;
                count++;
            }
            return count == 0 ? 0 : (double)sum / count;
        };

        // In số chẵn
        Func<string> printEven = () =>
        {
            string result = "";
            foreach (int i in num) if (i % 2 == 0) result += i + " ";
            return result.Trim();
        };

        // Vị trí đầu tiên của số 20
        Func<int> findFirst20 = () =>
        {
            for (int i = 0; i < num.Count; i++)
                if (num[i] == 20) return i;
            return -1;
        };

        // Đếm số 15
        Func<int> count15 = () =>
        {
            int count = 0;
            foreach (int i in num) if (i == 15) count++;
            return count;
        };

        // Tổng số nhỏ hơn 40
        Func<int> total40 = () =>
        {
            int total = 0;
            foreach (int i in num) if (i < 40) total += i;
            return total;
        };

        // Đếm số chia hết cho 5
        Func<int> countDiv5 = () =>
        {
            int count = 0;
            foreach (int i in num) if (i % 5 == 0) count++;
            return count;
        };

        // Danh sách < 50
        Func<List<int>> under50 = () =>
        {
            List<int> list = new List<int>();
            foreach (int i in num) if (i < 50) list.Add(i);
            return list;
        };
    }
}