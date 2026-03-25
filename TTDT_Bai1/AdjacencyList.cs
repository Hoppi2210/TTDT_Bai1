using System;
using System.Collections.Generic;
using System.IO;

namespace TTDT_Bai1
{
    public class AdjacencyList
    {
        public int n; // So dinh
        public int m; // So canh
        public LinkedList<int>[] list;
        public LinkedList<Tuple<int, int>>[] listWeighted;

        public AdjacencyList() { }

        public AdjacencyList(int n)
        {
            this.n = n;
            list = new LinkedList<int>[n + 1];
            for (int i = 1; i <= n; i++)
                list[i] = new LinkedList<int>();
        }

        // [Buổi 1 - Bài 3]: Hàm đọc file cấu trúc Danh sách kề
        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path)) return false;
            string[] listLines = File.ReadAllLines(path);
            try
            {
                n = int.Parse(listLines[0]);
                list = new LinkedList<int>[n + 1];
                for (int i = 1; i <= n; i++)
                {
                    list[i] = new LinkedList<int>();
                    if (i < listLines.Length)
                    {
                        string line = listLines[i];
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] subs = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            foreach (var sub in subs) list[i].AddLast(int.Parse(sub));
                        }
                    }
                }
            }
            catch { return false; }
            return true;
        }

        // [Buổi 2 - Bài 5]: Đọc đồ thị có trọng số (dưới dạng danh sách cạnh) để tính độ dài trung bình
        public bool ReadWeightedEdgeList(string path)
        {
            if (!File.Exists(path)) return false;
            string[] lines = File.ReadAllLines(path);
            string[] firstLine = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            n = int.Parse(firstLine[0]);
            m = int.Parse(firstLine[1]);

            listWeighted = new LinkedList<Tuple<int, int>>[n + 1];
            for (int i = 1; i <= n; i++) listWeighted[i] = new LinkedList<Tuple<int, int>>();

            for (int i = 1; i <= m; i++)
            {
                string[] edgeData = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int u = int.Parse(edgeData[0]);
                int v = int.Parse(edgeData[1]);
                int w = int.Parse(edgeData[2]);

                listWeighted[u].AddLast(new Tuple<int, int>(v, w));
                listWeighted[v].AddLast(new Tuple<int, int>(u, w));
            }
            return true;
        }

        public int OutDegree(int i) => list[i].Count;

        public int InDegree(int i)
        {
            int dem = 0;
            for (int j = 1; j <= n; j++)
                foreach (int neighbor in list[j]) if (neighbor == i) dem++;
            return dem;
        }

        // [Buổi 2 - Bài 3]: Tìm bồn chứa (Đỉnh có bậc ra = 0 và bậc vào > 0)
        public List<int> FindSinks()
        {
            List<int> sinks = new List<int>();
            for (int i = 1; i <= n; i++)
                if (OutDegree(i) == 0 && InDegree(i) > 0) sinks.Add(i);
            return sinks;
        }

        // [Buổi 2 - Bài 4]: Tìm đồ thị chuyển vị (Đảo chiều tất cả các cung u->v thành v->u)
        public AdjacencyList Transpose()
        {
            AdjacencyList g_chuyen_vi = new AdjacencyList(this.n);
            for (int u = 1; u <= n; u++)
                if (this.list[u] != null)
                    foreach (int v in this.list[u])
                        g_chuyen_vi.list[v].AddLast(u);
            return g_chuyen_vi;
        }

        // [Buổi 1 - Bài 3]: Tính bậc của đồ thị từ Danh sách kề
        public string DegreeGraph()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
                s += (list[i] != null ? list[i].Count : 0) + " ";
            return s.Trim();
        }


        public void SaveMatrix(string path, string chuoi)
        {
            File.AppendAllText(path, chuoi + Environment.NewLine);
        }

        public override string ToString()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                s += "Dinh " + i + ": ";
                if (list[i] != null) foreach (int v in list[i]) s += v + " ";
                s += "\n";
            }
            return s;
        }
    }
}