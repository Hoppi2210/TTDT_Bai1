using System;
using System.Collections.Generic;
using System.Text;

namespace NguyenDinhLuan_3309
{
    internal class Tuan7
    {
        public int n; //so luonh dinh
        public int e; //so canh

        LinkedList<Tuple<int, int>>[] graph;

        public int u; //dinh u
        public int v; //dinh v
        public int x; //dinh x

        public int[,] distMatrix; //khoang cach ma tran

        public bool ReadMatrix4(string path)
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
            string[] firstLinesSub = listLines[0]
                .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (firstLinesSub.Length < 2)
            {
                Console.WriteLine("Sai dinh dang dong dau!");
                return false;
            }
            n = int.Parse(firstLinesSub[0]);
            e = int.Parse(firstLinesSub[1]);
            u = int.Parse(firstLinesSub[2]);
            v = int.Parse(firstLinesSub[3]);

            graph = new LinkedList<Tuple<int, int>>[n + 1];
            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<Tuple<int, int>>();
            }
            for (int i = 1; i <= e; i++)
            {
                string[] subs = listLines[i]
                    .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                AddEdge(int.Parse(subs[0]), int.Parse(subs[1]), int.Parse(subs[2]));
            }
            return true;
        }
        public bool ReadMatrix5(string path)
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
            string[] firstLinesSub = listLines[0]
                .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (firstLinesSub.Length < 2)
            {
                Console.WriteLine("Sai dinh dang dong dau!");
                return false;
            }
            n = int.Parse(firstLinesSub[0]);
            e = int.Parse(firstLinesSub[1]);
            u = int.Parse(firstLinesSub[2]);
            v = int.Parse(firstLinesSub[3]);
            x = int.Parse(firstLinesSub[4]);

            graph = new LinkedList<Tuple<int, int>>[n + 1];
            for (int i = 1; i <= n; i++)
            {
                graph[i] = new LinkedList<Tuple<int, int>>();
            }
            for (int i = 1; i <= e; i++)
            {
                string[] subs = listLines[i]
                    .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                AddEdge(int.Parse(subs[0]), int.Parse(subs[1]), int.Parse(subs[2]));
            }
            return true;
        }

        public void AddEdge(int u, int v, int w)
        {
            graph[u].AddLast(new Tuple<int, int>(v, w));
            graph[v].AddLast(new Tuple<int, int>(u, w));
        }

        public override string ToString()
        {
            string s = " ";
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

        // [Buổi 7 - Bài 1]: Tìm đường đi ngắn nhất Dijkstra (In trực tiếp)
        public void Dijkstra(int u, int v)
        {
            int[] dist = new int[n + 1];
            int[] prev = new int[n + 1];
            bool[] visited = new bool[n + 1];

            // 1. Khởi tạo
            for (int i = 1; i <= n; i++)
            {
                dist[i] = int.MaxValue;
                prev[i] = -1;
                visited[i] = false;
            }
            dist[u] = 0; // Đỉnh xuất phát khoảng cách = 0

            for (int k = 1; k <= n; k++)
            {
                // 2. Tìm đỉnh chưa xét có dist nhỏ nhất
                int a = -1;
                int min = int.MaxValue;
                for (int i = 1; i <= n; i++)
                {
                    if (!visited[i] && dist[i] < min)
                    {
                        min = dist[i];
                        a = i;
                    }
                }
                if (a == -1)

                    break;
                visited[a] = true;

                // 3. Relaxation (Cập nhật khoảng cách các đỉnh kề)
                foreach (var neighbor in graph[a])
                {
                    int b = neighbor.Item1;
                    int weight = neighbor.Item2;

                    if (!visited[b] && dist[a] != int.MaxValue && dist[a] + weight < dist[b])
                    {
                        dist[b] = dist[a] + weight;
                        prev[b] = a; // Lưu vết
                    }
                }
            }
            Console.WriteLine(dist[v]);
            LinkedList<int> path = new LinkedList<int>();

            for (int i = v; i != -1; i = prev[i])

                path.AddFirst(i);

            Console.WriteLine(string.Join("-> ", path));


        }

        // [HÀM BỔ TRỢ]: Dijkstra trả về mảng kết quả (Dùng cho Bài 2)
        public (int[] dis, int[] prev) Dijkstra(int u)
        {
            int[] dist = new int[n + 1];
            int[] prev = new int[n + 1];
            bool[] visited = new bool[n + 1];

            for (int i = 1; i <= n; i++)
            {
                dist[i] = int.MaxValue;
                prev[i] = -1;
                visited[i] = false;
            }
            dist[u] = 0;

            for (int k = 1; k <= n; k++)
            {
                int a = -1;
                int min = int.MaxValue;
                for (int i = 1; i <= n; i++)
                {
                    if (!visited[i] && dist[i] < min)
                    {
                        min = dist[i];
                        a = i;
                    }
                }
                if (a == -1)

                    break;
                visited[a] = true;


                foreach (var neighbor in graph[a])
                {
                    int b = neighbor.Item1;
                    int weight = neighbor.Item2;

                    if (!visited[b] && dist[a] != int.MaxValue && dist[a] + weight < dist[b])
                    {
                        dist[b] = dist[a] + weight;
                        prev[b] = a;
                    }
                }
            }
            return (dist, prev);


        }
        //ham truy vet
        public List<int> GetPath(int[] prev, int target)
        {
            List<int> path = new List<int>();
            for (int i = target; i != -1; i = prev[i])
            {
                path.Add(i);
            }
            path.Reverse();
            return path;
        }


        // [Buổi 7 - Bài 2]: Đường đi ngắn nhất từ u đến v đi qua x
        public void Lab02(int u, int v, int x)
        {
            // Bước 1: Gọi Dijkstra để tính đường đi (u->x) và (x->v)
            var pathUx = Dijkstra(u);
            var pathXv = Dijkstra(x);
            // Tong khoang cach tu u den x va tu x den v    
            int c = pathUx.dis[x] + pathXv.dis[v];

            //lay dg di
            List<int> path1 = GetPath(pathUx.prev, x);
            List<int> path2 = GetPath(pathXv.prev, v);


            //Loai 1 x (Tránh in đỉnh x hai lần khi nối path1 và path2)
            if (path2.Count > 0)
            {
                path2.RemoveAt(0);
            }
            //ket hop 2 duong di
            List<int> fullPath = new List<int>(path1);
            fullPath.AddRange(path2);


            //in tong Kc
            Console.WriteLine(c);

            //in dg di
            Console.WriteLine(string.Join("-> ", fullPath));


        }




        public bool ReadMatrixFloyd(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File khong ton tai!");
                return false;
            }
            string[] listLines = File.ReadAllLines(path);
            if (listLines.Length == 0) return false;

            // Đọc n từ dòng đầu tiên
            n = int.Parse(listLines[0].Trim());
            distMatrix = new int[n + 1, n + 1];
            int INF = 1000000; // Giá trị giả định cho vô cực

            for (int i = 1; i <= n; i++)
            {
                string[] subs = listLines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 1; j <= n; j++)
                {
                    int val = int.Parse(subs[j - 1]);
                    // Nếu không phải đường chéo chính mà bằng 0 thì coi là vô cực
                    if (i != j && val == 0)
                        distMatrix[i, j] = INF;
                    else
                        distMatrix[i, j] = val;
                }
            }
            return true;
        }

        // [Buổi 7 - Bài 3]: Đường đi ngắn nhất giữa mọi cặp đỉnh bằng Floyd-Warshall
        public void FloydWarshallConsole()
        {
            // Thuật toán Floyd-Warshall (Quy tắc 3 vòng lặp: k nằm NGOÀI CÙNG)
            for (int k = 1; k <= n; k++)
            {
                for (int i = 1; i <= n; i++)
                {
                    for (int j = 1; j <= n; j++)
                    {
                        if (distMatrix[i, k] + distMatrix[k, j] < distMatrix[i, j])
                        {
                            distMatrix[i, j] = distMatrix[i, k] + distMatrix[k, j];
                        }
                    }
                }
            }

            // In kết quả 
            Console.WriteLine(n);
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    // Nếu vẫn là INF (không có đường đi) thì in 0, ngược lại in giá trị dist
                    int val = (distMatrix[i, j] >= 1000000) ? 0 : distMatrix[i, j];
                    Console.Write(val + " ");
                }
                Console.WriteLine();
            }
        }
    }
}