using System;
using System.Collections.Generic;
using System.Text;

namespace NguyenDinhLuan_3309
{
    internal class Tuan6
    {
        LinkedList<int>[] graph;
        int n;
        public int v, w;
        #region Xu ly do thi
        public bool ReadMatrix(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File not found.");
                return false;
            }

            string[] listLines = File.ReadAllLines(path);
            string[] listLinesSub = listLines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            n = int.Parse(listLinesSub[0]);

            graph = new LinkedList<int>[n + 1];

            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<int>();

                if (i < listLines.Length)
                {
                    string[] subs = listLines[i].Split(
                        new char[] { ' ' },
                        StringSplitOptions.RemoveEmptyEntries);

                    foreach (string item in subs)
                    {
                        AddEdge(i, int.Parse(item));
                    }
                }
            }

            return true;
        }
        public void AddEdge(int v, int w)
        {

            graph[v].AddLast(w);


        }
        public override string ToString()
        {
            string s = " ";
            for (int i = 1; i <= n; i++)
            {
                foreach (int e in graph[i])
                {
                    s += e.ToString() + " ";
                }
                s += "\n";
            }
            return s;
        }
        #endregion

        // [Buổi 6 - Bài 1]: Đồ thị phân đôi (Sử dụng kỹ thuật Tô màu đồ thị)
        public bool IsBipartite()
        {
            int[] color = new int[n + 1];
            Array.Fill(color, -1);
            for (int i = 1; i <= n; i++)
            {
                if (color[i] == -1)
                {
                    if (!DFS(i, color, 0))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // [Buổi 6 - Bài 1]: Hàm đệ quy DFS phục vụ tô màu đồ thị phân đôi
        private bool DFS(int v, int[] color, int currentColor)
        {
            color[v] = currentColor;

            foreach (int neighbor in graph[v])
            {
                if (color[neighbor] == -1)
                {
                    // Ép các đỉnh kề tô màu đối ngược (0 thì thành 1, 1 thì thành 0)
                    if (!DFS(neighbor, color, 1 - currentColor))
                    {
                        return false;
                    }
                }
                // Nếu 2 đỉnh kề nhau mà cùng màu -> KHÔNG phải đồ thị phân đôi
                else if (color[neighbor] == color[v])
                {
                    return false;
                }
            }
            return true;
        }

        // [Buổi 6 - Bài 2]: Kiểm tra đồ thị có hướng CÓ CHU TRÌNH hay không
        public bool IsCyclic()
        {
            bool[] visited = new bool[n + 1];
            bool[] reVisited = new bool[n + 1];
            for (int i = 1; i <= n; i++)
            {
                if (IsCyclicRecal(i, visited, reVisited))
                {
                    return true;
                }
            }
            return false;

        }

        // [Buổi 6 - Bài 2]: Hàm đệ quy DFS hỗ trợ kiểm tra chu trình
        private bool IsCyclicRecal(int v, bool[] visited, bool[] reVisited)
        {
            // Nếu đi lại vào 1 đỉnh ĐANG NẰM trong nhánh duyệt hiện tại -> CÓ chu trình
            if (reVisited[v])
            {
                return true;
            }

            if (visited[v])
            {
                return false;
            }

            visited[v] = true;
            reVisited[v] = true;

            foreach (int u in graph[v])
            {
                if (IsCyclicRecal(u, visited, reVisited))
                {
                    return true;
                }
            }

            // Thoát khỏi nhánh DFS -> xóa dấu vết nhánh hiện tại
            reVisited[v] = false;
            return false;
        }

        // [Buổi 6 - Bài 3]: Sắp xếp Topo (Topological Sort)
        public void TopologicalSort()
        {
            Stack<int> stack = new Stack<int>();
            if (IsCyclic()) // Bắt buộc phải là đồ thị không có chu trình (DAG)
            {
                Console.WriteLine(" Do thi co chu trinh thi khong sap xep topo duoc");
                return;
            }
            bool[] visited = new bool[n + 1];
            for (int i = 1; i <= n; i++)
            {
                if (!visited[i])
                {
                    TopoSortRecal(i, visited, stack);
                }
            }
            while (stack.Count > 0)
            {
                Console.Write(stack.Pop() + " ");
            }
        }

        // [Buổi 6 - Bài 3]: Hàm đệ quy DFS Sắp xếp Topo
        private void TopoSortRecal(int v, bool[] visited, Stack<int> stack)
        {
            visited[v] = true;

            foreach (int neighbor in graph[v])
            {
                if (!visited[neighbor])
                {
                    TopoSortRecal(neighbor, visited, stack);
                }
            }

            // Đi đến tận cùng (không còn kề nào chưa thăm) mới đẩy đỉnh vào Stack
            stack.Push(v);
        }
    }
}