using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_StudentID
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            Console.WriteLine("=================================");
            Console.WriteLine("      SALES SUMMARY PROGRAM      ");
            Console.WriteLine("=================================");

            Console.Write("Enter sales: ");
            string? input = Console.ReadLine();

            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;

            if (!string.IsNullOrWhiteSpace(input))
            {
                string[] parts = input.Split(',');

                foreach (string rawPart in parts)
                {
                    string trimmed = rawPart.Trim();

                    if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) && amount > 0m)
                    {
                        validSales.Add(amount);
                    }
                    else
                    {
                        Console.WriteLine($"Invalid data: {trimmed}");
                        invalidCount++;
                    }
                }
            }

            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                return;
            }

            // คำนวณยอดรวม ค่าเฉลี่ย ค่าสูงสุด และค่าต่ำสุด
            decimal totalSales = 0m;
            decimal maxSales = validSales[0];
            decimal minSales = validSales[0];

            for (int i = 0; i < validSales.Count; i++)
            {
                decimal current = validSales[i];
                totalSales += current;

                if (current > maxSales)
                {
                    maxSales = current;
                }

                if (current < minSales)
                {
                    minSales = current;
                }
            }

            decimal averageSales = totalSales / validSales.Count;

            // แปลง List เป็น Array และเรียงลำดับจากมากไปน้อยโดยไม่เปลี่ยนข้อมูลต้นฉบับ
            decimal[] sortedSales = validSales.ToArray();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            // แสดงผลสรุป
            Console.WriteLine("=================================");
            Console.WriteLine("          SALES SUMMARY          ");
            Console.WriteLine("=================================");
            Console.WriteLine($"Valid records  : {validSales.Count}");
            Console.WriteLine($"Invalid records: {invalidCount}");
            Console.WriteLine($"Total sales    : {totalSales:F2}");
            Console.WriteLine($"Average sales  : {averageSales:F2}");
            Console.WriteLine($"Maximum sales  : {maxSales:F2}");
            Console.WriteLine($"Minimum sales  : {minSales:F2}");
            Console.WriteLine();

            Console.WriteLine("Original sales:");
            for (int i = 0; i < validSales.Count; i++)
            {
                Console.Write($"{validSales[i]:F2}");
                if (i < validSales.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Sorted sales (Descending):");
            for (int i = 0; i < sortedSales.Length; i++)
            {
                Console.Write($"{sortedSales[i]:F2}");
                if (i < sortedSales.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
            Console.WriteLine();

            // ค้นหาจำนวนเงิน
            Console.Write("Enter amount to search: ");
            string? searchInput = Console.ReadLine();

            if (decimal.TryParse(searchInput?.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal searchAmount))
            {
                int foundCount = 0;
                foreach (decimal sale in validSales)
                {
                    if (sale == searchAmount)
                    {
                        foundCount++;
                    }
                }

                Console.WriteLine($"Found: {foundCount} record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
            }
        }
    }
}