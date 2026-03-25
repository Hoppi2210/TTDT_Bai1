using System;
using System.Collections.Generic;
using System.IO;

namespace NguyenDinhLuan_3309
{
    internal class Tuan3
    {
        public int n;
        public int u;
        public int v;
        public LinkedList<int>[] graph;

        public Tuan3() { }


        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path)) return false;
            string[] listLines = File.ReadAllLines(path);
            try
            {
                string[] firstLine = listLines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                n = int.Parse(firstLine[0]);

                u = firstLine.Length > 1 ? int.Parse(firstLine[1]) : 1;
                v = firstLine.Length > 2 ? int.Parse(firstLine[2]) : -1;


                graph = new LinkedList<int>[n + 1];
                for (int i = 1; i <= n; i++)
                {
                    graph[i] = new LinkedList<int>();
                    if (i < listLines.Length)
                    {
                        string line = listLines[i];
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] subs = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            foreach (var sub in subs)
                                graph[i].AddLast(int.Parse(sub));
                        }
                    }
                }
            }
            catch { return false; }
            return true;
        }

        // [CỐT LÕI - Buổi 3]: Thuật toán duyệt BFS dùng Queue
        public void BFS_Visit(int startNode, bool[] visited, List<int> result = null)
        {
            Queue<int> q = new Queue<int>();
            visited[startNode] = true;
            q.Enqueue(startNode);

            while (q.Count > 0)
            {
                int node = q.Dequeue();
                if (result != null) result.Add(node);

                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        q.Enqueue(neighbor);
                    }
                }
            }
        }

        // [Buổi 3 - Bài 1]: Liệt kê đỉnh liên thông với s (Dùng BFS)
        public void BFS_LienThong()
        {
            bool[] visited = new bool[n + 1];
            List<int> ketQua = new List<int>();
            BFS_Visit(u, visited, ketQua);

            Console.WriteLine("So dinh lien thong voi dinh {0} la: {1}", u, ketQua.Count);
            Console.WriteLine("Cac dinh do la: " + string.Join(" ", ketQua));
        }

        // [Buổi 3 - Bài 2]: Tìm đường đi bằng thuật toán BFS (Truy vết bằng parent)
        public void BFS_TimDuongDi()
        {
            if (v == -1)
            {
                Console.WriteLine("Loi: File khong co dinh ket thuc v!");
                return;
            }

            bool[] visited = new bool[n + 1];
            int[] parent = new int[n + 1];
            Queue<int> q = new Queue<int>();
            bool timThayV = false;

            visited[u] = true;
            parent[u] = -1;
            q.Enqueue(u);

            while (q.Count > 0)
            {
                int node = q.Dequeue();
                if (node == v) { timThayV = true; break; }

                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        parent[neighbor] = node;
                        q.Enqueue(neighbor);
                    }
                }
            }

            if (!timThayV)
            {
                Console.WriteLine("Khong ton tai duong di tu {0} den {1}", u, v);
            }
            else
            {
                List<int> path = new List<int>();
                for (int i = v; i != -1; i = parent[i])
                {
                    path.Add(i);
                }
                path.Reverse();
                Console.WriteLine("Duong di tu {0} den {1}: {2}", u, v, string.Join(" -> ", path));
            }
        }

        // [Buổi 3 - Bài 3]: Kiểm tra đồ thị liên thông
        public void KiemTraLienThong()
        {
            bool[] visited = new bool[n + 1];
            BFS_Visit(1, visited);

            bool lienThong = true;
            for (int i = 1; i <= n; i++)
            {
                if (!visited[i]) { lienThong = false; break; }
            }
            Console.WriteLine("Ket luan: Do thi " + (lienThong ? "LIEN THONG" : "KHONG LIEN THONG"));
        }

        // [Buổi 3 - Bài 4]: Đếm số miền liên thông
        public void DemSoMienLienThong()
        {
            bool[] visited = new bool[n + 1];
            int count = 0;

            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    count++;
                    BFS_Visit(i, visited);
                }
            }
            Console.WriteLine("So mien lien thong cua do thi la: " + count);
        }

        // Hàm bổ trợ BFS trả về danh sách path 
        public List<int> CheckBFS(int startNode, bool[] visited, List<int> result = null)
        {
            Queue<int> q = new Queue<int>();

            List<int> path = new List<int>();

            visited[startNode] = true;
            q.Enqueue(startNode);

            while (q.Count > 0)
            {
                int node = q.Dequeue();
                path.Add(node);
                if (result != null) result.Add(node);

                foreach (int neighbor in graph[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        q.Enqueue(neighbor);
                    }
                }
            }
            return path;
        }

        // [Buổi 4 - Bài 1]: Liệt kê miền liên thông
        public void FindConnectedComponents()
        {
            bool[] visited = new bool[n + 1];


            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    Console.WriteLine("Mien Lien Thong: \n");
                    Console.WriteLine(string.Join(" ", CheckBFS(i, visited)));
                    Console.WriteLine();
                }
            }

        }

        // [Buổi 4 - Bài 2]: Kiểm tra Cạnh Cầu (Cố tình bỏ qua cạnh u-v để xem v có được thăm không)
        public bool IsBridge(int u, int v)
        {


            bool[] visited = new bool[n + 1];

            Queue<int> q = new Queue<int>();
            bool timThayV = false;

            visited[u] = true;

            q.Enqueue(u);

            while (q.Count > 0)
            {
                int node = q.Dequeue();


                foreach (int neighbor in graph[node])
                {
                    // Lệnh cốt lõi: Chạy BFS nhưng không đi qua cạnh u-v
                    if (!visited[neighbor] && (node != u || neighbor != v))
                    {
                        visited[neighbor] = true;

                        q.Enqueue(neighbor);
                    }
                }
            }
            return !visited[v];


        }

        // Hàm bổ trợ đếm miền liên thông
        public int DemSoMienLienThong(bool[] visited)
        {

            int count = 0;

            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    count++;
                    BFS_Visit(i, visited);
                }
            }
            return count;
        }

        // [Buổi 4 - Bài 3]: Đỉnh khớp 
        // LƯU Ý BUG KHI THI: Biến visited bị cấp phát lại ở dòng "visited = new bool[n+1]" làm mất cờ visited[u]=true. Nhớ bỏ dòng đó đi, hoặc reset visited hợp lý nhé!
        public bool CheckCutVertice(int u)
        {
            bool[] visited = new bool[n + 1];
            visited[u] = true;
            visited = new bool[n + 1];

            int count1 = 0;
            int count2 = 0;

            count1 = DemSoMienLienThong(visited);
            count2 = DemSoMienLienThong(visited);

            if (count2 > count1)
            {
                return true;
            }
            return false;


        }
    }
}