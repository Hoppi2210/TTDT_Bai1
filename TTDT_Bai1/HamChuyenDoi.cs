using System;
using System.Collections.Generic;

namespace TTDT_Bai1
{
    internal class HamChuyenDoi
    {

        // [Buổi 2 - Bài 1]: Chuyển danh sách cạnh sang danh sách kề
        public static AdjacencyList ConvertEdgListToAdjList(EdgeList edgeList)
        {

            AdjacencyList adjList = new AdjacencyList(edgeList.n);

            foreach (var edge in edgeList.edges)
            {
                int u = edge.Item1;
                int v = edge.Item2;


                adjList.list[u].AddLast(v);


            }
            return adjList;
        }

        // [Buổi 2 - Bài 2]: Chuyển danh sách kề sang danh sách cạnh
        public static EdgeList ConvertAdjListToEdgList(AdjacencyList adjList)
        {
            EdgeList edgeList = new EdgeList(adjList.n);

            for (int i = 1; i <= adjList.n; i++)
            {
                if (adjList.list[i] != null)
                {
                    foreach (var neighbor in adjList.list[i])
                    {

                        edgeList.edges.Add(new Tuple<int, int>(i, neighbor));
                    }
                }
            }

            edgeList.m = edgeList.edges.Count;
            return edgeList;
        }
    }
}