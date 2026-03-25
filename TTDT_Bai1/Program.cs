using NguyenDinhLuan_3309;
using System;
using System.Collections.Generic;
using System.IO;

namespace TTDT_Bai1
{
    class Program
    {

        static string pathOut = "../../Data/Out.txt";

        static void Main(string[] args)
        {


            Console.WriteLine("=== BAT DAU CHUONG TRINH ===");
            Console.WriteLine("----------------------------------");

            Tuan8Bai1();


        }

        // [Buổi 8 - Bài 1]: Chạy thuật toán ra biên
        static void Tuan8Bai1()
        {
            Tuan8 tuan8 = new Tuan8();
            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan8Bai1.txt";

            tuan8.ReadMatrix(path);
            Console.WriteLine(tuan8.ToString());

            Console.WriteLine(tuan8.Dijkstra(tuan8.x - 1, tuan8.y - 1));
        }

        // [Buổi 7 - Bài 3]: Chạy thuật toán Floyd-Warshall
        static void Tuan7Bai3()
        {
            Tuan7 tuan7 = new Tuan7();

            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan7Bai3.txt";
            tuan7.ReadMatrixFloyd(path);

            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine("Ket qua Floyd-Warshall:");
            tuan7.FloydWarshallConsole();

        }

        // [Buổi 7 - Bài 2]: Chạy Dijkstra tìm đường đi qua trạm x
        static void Tuan7Bai2()
        {
            Tuan7 tuan7 = new Tuan7();
            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan7Bai2.txt";

            tuan7.ReadMatrix5(path);
            Console.WriteLine(tuan7);
            Console.WriteLine("in ket qua:");

            tuan7.Lab02(tuan7.u, tuan7.v, tuan7.x);
        }

        // [Buổi 7 - Bài 1]: Chạy Dijkstra tìm đường đi ngắn nhất u -> v
        static void Tuan7Bai1()
        {
            Tuan7 tuan7 = new Tuan7();
            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan7Bai1.txt";

            tuan7.ReadMatrix4(path);
            Console.WriteLine(tuan7);
            Console.WriteLine("in ket qua:");
            Console.WriteLine(tuan7.u + " " + tuan7.v);
            tuan7.Dijkstra(tuan7.u, tuan7.v);
        }

        // [Buổi 6 - Bài 3]: Chạy Sắp xếp Topo
        static void Tuan6Bai3()
        {


            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan6Bai3.txt";
            Tuan6 tuan6 = new Tuan6();
            tuan6.ReadMatrix(path);

            Console.WriteLine(tuan6.ToString());
            tuan6.TopologicalSort();

        }

        // [Buổi 6 - Bài 2]: Chạy Kiểm tra đồ thị có chu trình
        static void Tuan6Bai2()
        {


            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan6Bai2.txt";
            Tuan6 tuan6 = new Tuan6();
            tuan6.ReadMatrix(path);
            Console.WriteLine(tuan6.ToString());
            if (tuan6.IsCyclic())
                Console.WriteLine("YES");
            else
                Console.WriteLine("NO");

        }

        // [Buổi 6 - Bài 1]: Chạy kiểm tra đồ thị phân đôi (Tô màu)
        static void Tuan6Bai1()
        {


            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan6Bai1.txt";
            Tuan6 tuan6 = new Tuan6();
            tuan6.ReadMatrix(path);
            Console.WriteLine(tuan6);
            if (tuan6.IsBipartite())
                Console.WriteLine("YES");
            else
                Console.WriteLine("NO");

        }

        // [Buổi 5 - Bài 2]: Chạy tìm đường bằng thuật toán DFS
        static void Tuan5Bai2()
        {
            Tuan5 tuan5 = new Tuan5();

            tuan5.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan5Bai2.txt");

            Console.WriteLine("Do thi:");
            Console.WriteLine(tuan5.ToString());

            List<int> path = tuan5.TimDuongDFS(tuan5.u, tuan5.v);


            if (path.Count == 0)
            {
                Console.WriteLine("Khong ton tai duong di!");
            }
            else
            {
                Console.WriteLine("So dinh tren duong di: " + path.Count);
                Console.WriteLine(string.Join(" ", path));
            }
        }

        // [Buổi 5 - Bài 1]: Chạy duyệt DFS
        static void Tuan5Bai1()
        {
            Tuan5 tuan5 = new Tuan5();

            tuan5.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan5Bai1.txt");
            Console.WriteLine("Do thi:");
            Console.WriteLine(tuan5.ToString());

            // DFS từ đỉnh u
            List<int> p = tuan5.DFS(tuan5.u);

            Console.WriteLine("So dinh: {0}", p.Count);
            Console.WriteLine(string.Join(" ", p));
        }

        // [Buổi 4 - Bài 3]: Chạy kiểm tra Đỉnh Khớp
        static void Tuan4Bai3()
        {
            Tuan3 tuan4 = new Tuan3();

            tuan4.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan4Bai3.txt");
            Console.WriteLine(tuan4.ToString());
            Console.WriteLine(tuan4.CheckCutVertice(tuan4.u));


        }

        // [Buổi 4 - Bài 2]: Chạy kiểm tra Cạnh Cầu
        static void Tuan4Bai2()
        {
            Tuan3 tuan4 = new Tuan3();

            tuan4.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan4Bai2.txt");
            Console.WriteLine(tuan4.ToString());
            Console.WriteLine(tuan4.IsBridge(tuan4.u, tuan4.v));



        }

        // Hàm Tuan4Bai1 (Bị lặp logic của Bài 2, bạn chú ý nhe)
        static void Tuan4Bai1()
        {
            Tuan3 tuan4 = new Tuan3();

            tuan4.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan4Bai2.txt");
            Console.WriteLine(tuan4.ToString());
            Console.WriteLine(tuan4.IsBridge(tuan4.u, tuan4.v));



        }

        // [Buổi 3 - Bài 3]: Chạy kiểm tra liên thông
        static void Tuan3Bai3()
        {
            Tuan3 t3 = new Tuan3();

            t3.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan3Bai3.txt");

            t3.KiemTraLienThong();
        }

        // [Buổi 3 - Bài 4]: Chạy đếm số miền liên thông
        static void Tuan3Bai4()
        {
            Tuan3 t4 = new Tuan3();

            t4.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan3Bai4.txt");

            t4.DemSoMienLienThong();
        }

        // [Buổi 3 - Bài 2]: Chạy tìm đường BFS
        static void Tuan3Bai2()
        {
            Tuan3 tuan3 = new Tuan3();

            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan3Bai2.txt";

            if (tuan3.ReadMatrix(path))
            {
                Console.WriteLine("\n--- BAI 2: TIM DUONG DI BFS ---");
                tuan3.BFS_TimDuongDi();
            }
            else
            {
                Console.WriteLine("Loi: Khong the doc file tai " + path);
            }
        }

        // [Buổi 3 - Bài 1]: Chạy liệt kê các đỉnh bằng BFS
        static void Tuan3Bai1()
        {
            Tuan3 tuan3 = new Tuan3();

            string path = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan3Bai1.txt";

            if (tuan3.ReadMatrix(path))
            {
                Console.WriteLine("--- Danh sach ke ---");
                Console.WriteLine(tuan3.ToString());

                Console.WriteLine("--- Ket qua BFS ---");
                tuan3.BFS_LienThong();
            }
            else
            {
                Console.WriteLine("Khong tim thay file!");
            }
        }

        // [Buổi 2 - Bài 5]: Tính độ dài trung bình của đồ thị có trọng số
        static void Tuan2Bai5()
        {
            AdjacencyList adj = new AdjacencyList();

            string pathIn = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan2Bai5.txt";
            string pathOut = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\TrungBinhCanh.OUT";

            if (adj.ReadWeightedEdgeList(pathIn))
            {
                double tongW = 0;
                int maxW = -1;

                //  Tinh tong va tim max (u < v de khong trung canh)
                for (int u = 1; u <= adj.n; u++)
                {
                    foreach (var canh in adj.listWeighted[u])
                    {
                        if (u < canh.Item1)
                        {
                            tongW += canh.Item2;
                            if (canh.Item2 > maxW) maxW = canh.Item2;
                        }
                    }
                }

                double trungBinh = tongW / adj.m;

                // Tim danh sach cac canh dai nhat
                List<string> dsCanhMax = new List<string>();
                for (int u = 1; u <= adj.n; u++)
                    foreach (var canh in adj.listWeighted[u])
                        if (canh.Item2 == maxW && u < canh.Item1)
                            dsCanhMax.Add($"{u} {canh.Item1} {canh.Item2}");



                Console.WriteLine(trungBinh.ToString("0.00"));
                Console.WriteLine(dsCanhMax.Count);
                foreach (var c in dsCanhMax) Console.WriteLine(c); // In tung canh max


                using (StreamWriter sw = new StreamWriter(pathOut))
                {
                    sw.WriteLine(trungBinh.ToString("0.00"));
                    sw.WriteLine(dsCanhMax.Count);
                    foreach (var c in dsCanhMax) sw.WriteLine(c);
                }
            }
        }

        // [Buổi 2 - Bài 4]: Chạy đồ thị chuyển vị (Đảo chiều có hướng)
        static void Tuan2Bai4()
        {

            AdjacencyList list = new AdjacencyList();


            list.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan2Bai4.txt");

            Console.WriteLine("Danh sach ke goc:");
            Console.WriteLine(list.ToString());

            AdjacencyList chuyenVi = list.Transpose();

            Console.WriteLine("Danh sach ke sau khi chuyen vi (Dao chieu canh):");
            Console.WriteLine(chuyenVi.ToString());
        }

        // [Buổi 2 - Bài 3]: Chạy tìm bồn chứa
        static void Tuan2Bai3()
        {
            AdjacencyList list = new AdjacencyList();
            list.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan2Bai3.txt");
            Console.WriteLine("AdjacencyMatrix: \n" + list.ToString());

            List<int> sinks = list.FindSinks();

            Console.WriteLine("Cac dinh sink la: ");
            foreach (var sink in sinks)
            {
                Console.Write(sink);
            }
        }

        // [Buổi 2 - Bài 2]: Chạy chuyển danh sách kề sang danh sách cạnh
        static void Tuan2Bai2()
        {
            AdjacencyList list = new AdjacencyList();
            list.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan2Bai2.txt");
            Console.WriteLine("AdjacencyMatrix: \n" + list.ToString());

            EdgeList edgeList = HamChuyenDoi.ConvertAdjListToEdgList(list);
            Console.WriteLine(edgeList);


        }

        // [Buổi 2 - Bài 1]: Chạy chuyển danh sách cạnh sang danh sách kề
        static void Tuan2Bai1()
        {

            EdgeList list = new EdgeList();
            list.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan2Bai1.txt");
            Console.WriteLine(list);

            AdjacencyList adjacencyList = HamChuyenDoi.ConvertEdgListToAdjList(list);
            Console.WriteLine(adjacencyList);

        }

        // [Buổi 1 - Bài 1]: Đọc đồ thị dạng ma trận kề
        static void Tuan1Bai1()
        {
            Console.WriteLine("--- KET QUA BAI 1 (Ma tran ke) ---");
            Graph g = new Graph();
            g.ReadMatrix(@"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan1Bai1.txt");

            Console.WriteLine("Ma tran du lieu:");
            Console.WriteLine(g.ToString());


            Console.WriteLine("Bac cua cac dinh:");
            string degrees = g.DegreeGraph();
            Console.WriteLine(degrees);


            g.SaveMatrix(@"D:\Output.txt", "BAI 1");
            g.SaveMatrix(@"D:\Output.txt", g.n.ToString());
            g.SaveMatrix(@"D:\Output.txt", degrees);
        }

        // [Buổi 1 - Bài 2]: Tính bậc vào/bậc ra đồ thị có hướng
        static void Tuan1Bai2()
        {
            Console.WriteLine("--- KET QUA BAI 2 (Do thi co huong) ---");
            Graph g = new Graph();
            string pathIn = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan1Bai2.txt";

            if (File.Exists(pathIn))
            {
                g.ReadMatrix(pathIn);


                Console.WriteLine("Ma tran du lieu:");
                Console.WriteLine(g.ToString());

                Console.WriteLine("Bac (Vao/Ra) cua cac dinh:");
                string degrees = g.DegreeDiGraph();
                Console.WriteLine(degrees);


                g.SaveMatrix(@"D:\Output.txt", "BAI 2");
                g.SaveMatrix(@"D:\Output.txt", g.n.ToString());
                g.SaveMatrix(@"D:\Output.txt", degrees);
            }
            else
            {
                Console.WriteLine("Loi: Khong tim thay file Bai 2!");
            }
        }

        // [Buổi 1 - Bài 3]: Đọc danh sách kề
        static void Tuan1Bai3()
        {
            Console.WriteLine("--- KET QUA BAI 3 (Danh sach ke) ---");
            AdjacencyList list = new AdjacencyList();
            string pathIn = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan1Bai3.txt";

            if (File.Exists(pathIn))
            {
                list.ReadMatrix(pathIn);


                Console.WriteLine("Danh sach ke:");
                Console.WriteLine(list.ToString());


                Console.WriteLine("Bac cua cac dinh:");
                string degrees = list.DegreeGraph();
                Console.WriteLine(degrees);


                list.SaveMatrix(@"D:\Output.txt", "BAI 3");
                list.SaveMatrix(@"D:\Output.txt", list.n.ToString());
                list.SaveMatrix(@"D:\Output.txt", degrees);
            }
            else
            {
                Console.WriteLine("Loi: Khong tim thay file Bai 3!");
            }
        }

        // [Buổi 1 - Bài 4]: Đọc danh sách cạnh
        static void Tuan1Bai4()
        {
            Console.WriteLine("--- KET QUA BAI 4 (Danh sach canh) ---");
            EdgeList elist = new EdgeList();
            string pathIn = @"D:\Code\TTDT\TTDT_Bai1\TTDT_Bai1\Data\Tuan1Bai4.txt";

            if (File.Exists(pathIn))
            {
                elist.ReadMatrix(pathIn);


                Console.WriteLine("Danh sach canh:");
                Console.WriteLine(elist.ToString());


                elist.SaveMatrix(@"D:\Output.txt", "BAI 4");
                elist.SaveMatrix(@"D:\Output.txt", elist.n + " " + elist.m);
                elist.SaveMatrix(@"D:\Output.txt", elist.ToString());
            }
            else
            {
                Console.WriteLine("Loi: Khong tim thay file Bai 4!");
            }
        }
    }
}