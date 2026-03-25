using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace NguyenDinhLuan_3309
{
    internal class Tuan5
    {
        public int n;
        public LinkedList<int>[] graph;
        public int u;
        public int v;

        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File khong ton tai!");
                return false;
            }

            string[] listLines = File.ReadAllLines(path);

            if (listLines.Length == 0)
            {
                Console.WriteLine("File rong!");
                return false;
            }

            string[] firstLine = listLines[0]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (firstLine.Length < 2)
            {
                Console.WriteLine("Sai dinh dang dong dau!");
                return false;
            }

            n = int.Parse(firstLine[0]);
            u = int.Parse(firstLine[1]);
            v = firstLine.Length > 2 ? int.Parse(firstLine[2]) : -1;


            graph = new LinkedList<int>[n + 1];

            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<int>();
            }

            for (int i = 1; i <= n && i < listLines.Length; i++)
            {
                string line = listLines[i];

                if (!string.IsNullOrWhiteSpace(line))
                {
                    string[] subs = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    foreach (var sub in subs)
                    {
                        graph[i].AddLast(int.Parse(sub));
                    }
                }
            }

            return true;
        }

        public override string ToString()
        {
            string s = "";
            for (int i = 1; i <= n; i++)
            {
                foreach (var neighbor in graph[i])
                {
                    s += neighbor + " ";
                }
                s += "\n";
            }
            return s;
        }


        // BÀI 2 – TÌM ĐƯỜNG DFS
        // [Buổi 5 - Bài 2]: Tìm đường đi bằng DFS (Dùng Stack & parent)
        public List<int> TimDuongDFS(int x, int y)
        {
            bool[] visited = new bool[n + 1];
            int[] parent = new int[n + 1];
            Stack<int> stack = new Stack<int>();
            List<int> path = new List<int>();

            for (int i = 1; i <= n; i++)
                parent[i] = -1;

            stack.Push(x);
            visited[x] = true;

            while (stack.Count > 0)
            {
                int node = stack.Pop();

                if (node == y) break;


                var neighbors = graph[node].OrderBy(t => t);

                foreach (var neighbor in neighbors)
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        parent[neighbor] = node;
                        stack.Push(neighbor);
                    }
                }
            }

            if (!visited[y]) return path;

            for (int at = y; at != -1; at = parent[at])
            {
                path.Add(at);
            }

            path.Reverse();
            return path;
        }

        // [Buổi 5 - Bài 1]: Liệt kê đỉnh liên thông bằng thuật toán DFS
        public List<int> DFS(int start)
        {
            bool[] visited = new bool[n + 1];
            Stack<int> stack = new Stack<int>();
            List<int> result = new List<int>();

            stack.Push(start);

            while (stack.Count > 0)
            {
                int node = stack.Pop();

                if (!visited[node])
                {
                    visited[node] = true;
                    result.Add(node);

                    // duyệt từ lớn xuống nhỏ để khi pop ra sẽ đúng thứ tự tăng dần
                    var neighbors = graph[node].OrderByDescending(x => x);

                    foreach (var neighbor in neighbors)
                    {
                        if (!visited[neighbor])
                            stack.Push(neighbor);
                    }
                }
            }

            return result;
        }
    }
}