using System;
using System.Collections.Generic;
using System.Text;

namespace NguyenDinhLuan_3309
{
    internal class Tuan8
    {
        public int n, m;
        public const int INF = 99;
        public int[,] graph;
        public int x, y;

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
            m = int.Parse(listLinesSub[1]);
            x = int.Parse(listLinesSub[2]);
            y = int.Parse(listLinesSub[3]);

            graph = new int[n, m];
            for (int i = 0; i < n; i++)
            {
                string[] subs = listLines[i + 1].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < m; j++)
                {
                    graph[i, j] = int.Parse(subs[j]);
                }
            }
            return true;

        }
        public override string ToString()
        {
            string s = " ";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    s += String.Format("{0:00}", graph[i, j]) + "  ";
                }
                s += "\n";
            }
            return s;
        }

        // [Buổi 8 - Bài 1]: Đi ra biên (Áp dụng Dijkstra trên ma trận Grid 2D)
        public int Dijkstra(int startX, int startY)
        {
            int[,] dist = new int[n, m];
            bool[,] visited = new bool[n, m];

            // 1. Khởi tạo Ma trận Grid
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    dist[i, j] = int.MaxValue;

            dist[startX, startY] = graph[startX, startY];
            for (int count = 0; count < n * m - 1; count++)
            {
                int min = int.MaxValue, minX = -1, minY = -1;

                // 2. Tìm ô chưa xét có dist nhỏ nhất
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (!visited[i, j] && dist[i, j] <= min)
                        {
                            min = dist[i, j];
                            minX = i;
                            minY = j;
                        }
                    }

                }

                visited[minX, minY] = true;

                // 3. Quét qua 4 ô kề xung quanh (trên, dưới, trái, phải)
                for (int k = -1; k <= 1; k++)
                {
                    for (int l = -1; l <= 1; l++)
                    {
                        if (Math.Abs(k) != Math.Abs(l)) // Điều kiện này đảm bảo không quét chéo
                        {
                            int i = minX + k, j = minY + l;
                            if (i >= 0 && i < n && j >= 0 && j < m) // Kiểm tra nằm trong phạm vi mảng
                            {
                                if (!visited[i, j] && dist[minX, minY] != int.MaxValue && dist[minX, minY] + graph[i, j] < dist[i, j])
                                {
                                    dist[i, j] = dist[minX, minY] + graph[i, j];
                                }
                            }
                        }
                    }

                }

            }

            int minPathToBorder = int.MaxValue;

            // 4. Lấy khoảng cách nhỏ nhất ở các cạnh biên (Dòng đầu/cuối, Cột đầu/cuối)
            for (int i = 0; i < n; i++)
                if (i == 0 || i == n - 1)
                {
                    for (int j = 0; j < m; j++)
                    {
                        minPathToBorder = Math.Min(minPathToBorder, dist[i, j]);
                    }
                }
                else
                {
                    minPathToBorder = Math.Min(minPathToBorder, Math.Min(dist[i, 0], dist[i, m - 1]));
                }
            return minPathToBorder;
        }
    }
}