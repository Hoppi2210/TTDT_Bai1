using System;
using System.Collections.Generic;
using System.IO;

namespace TTDT_Bai1
{
    public class Graph
    {
        const int MAX = 1001;
        public int n;
        public int[,] matrix;

        public Graph() { matrix = new int[MAX, MAX]; }

        // [Buổi 1 - Bài 1 & 2]: Đọc đồ thị dạng Ma trận kề
        public void ReadMatrix(string path)
        {
            try
            {
                string[] lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                {
                    n = int.Parse(lines[0].Trim());
                    for (int i = 0; i < n; i++)
                    {
                        string[] values = lines[i + 1].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int j = 0; j < n; j++)
                            matrix[i, j] = int.Parse(values[j]);
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Loi: " + ex.Message); }
        }

        // [Buổi 1 - Bài 1]: Bậc của đồ thị vô hướng
        public string DegreeGraph()
        { // Bai 1
            string s = "";
            for (int i = 0; i < n; i++)
            {
                int sum = 0;
                for (int j = 0; j < n; j++) if (matrix[i, j] == 1) sum++;
                s += sum + " ";
            }
            return s;
        }

        // [Buổi 1 - Bài 2]: Bậc vào, bậc ra của đồ thị có hướng
        public string DegreeDiGraph()
        { // Bai 2
            string s = "";
            for (int i = 0; i < n; i++)
            {
                int outDeg = 0;
                for (int j = 0; j < n; j++) if (matrix[i, j] == 1) outDeg++; // Quét hàng ngang
                int inDeg = 0;
                for (int row = 0; row < n; row++) if (matrix[row, i] == 1) inDeg++; // Quét cột dọc
                s += inDeg + " " + outDeg + "\n";
            }
            return s;
        }

        public void SaveMatrix(string path, string content)
        {
            File.AppendAllText(path, content + Environment.NewLine);
        }
    }
}