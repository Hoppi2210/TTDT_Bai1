using System;
using System.Collections.Generic;
using System.IO;

namespace TTDT_Bai1
{
    internal class EdgeList
    {
        public int n, m;


        public List<Tuple<int, int>> edges;

        public EdgeList() { }
        public EdgeList(int n)
        {
            this.n = n;
            edges = new List<Tuple<int, int>>();
        }

        // [Buổi 1 - Bài 4]: Đọc đồ thị dạng Danh sách cạnh
        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File khong ton tai!");
                return false;

            }
            string[] lines = File.ReadAllLines(path);
            string[] firstLine = lines[0].Split(' ');
            n = int.Parse(firstLine[0]);
            m = int.Parse(firstLine[1]);
            edges = new List<Tuple<int, int>>();
            for (int i = 1; i <= m; ++i)
            {
                string[] parts = lines[i].Split(' ');
                int u = int.Parse(parts[0]);
                int v = int.Parse(parts[1]);
                edges.Add(new Tuple<int, int>(u, v));
            }
            return true;
        }

        // [Buổi 1 - Bài 4]: Tính bậc của đồ thị từ Danh sách cạnh
        public string PrintDegrees()
        {
            int[] degrees = new int[n + 1];
            foreach (var edge in edges)
            {
                degrees[edge.Item1]++;
                degrees[edge.Item2]++;
            }
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                s += degrees[i] + " ";
            }
            return s;
        }

        public void SaveMatrix(string path, string chuoi)
        {
            File.AppendAllText(path, chuoi + Environment.NewLine);
        }
    }
}