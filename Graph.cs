using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace PregatireExamenAI2
{
    public enum Approach
    {
        byNaive,
        byProportional
    }

    public class Node {
        private static readonly Random rnd = new();
        private PointF position;
        public float X { 
            get => position.X;
            set => position.X = value;
        }
        public float Y {
            get => position.Y;
            set => position.Y = value;
        }
        public static Node GetRandom(float w, float h) { 
            return new Node
            {
                position = new PointF
                {
                    X = (float)rnd.NextDouble() * w,
                    Y = (float)rnd.NextDouble() * h
                }
            };
        } 
        public static implicit operator PointF(Node n) => n.position;
    }

    public class Graph(int numVertices, float w, float h, bool init=false)
    {
        public static float proportionalityDenominator;
        public int numVertices = numVertices;
        private float[,] weights = new float[numVertices, numVertices];
        public Node[]? nodes = init ? [.. Enumerable.Range(0, numVertices).Select(i => Node.GetRandom(w, h))] : null;

        public Graph(Graph other, float w, float h) : this(other.numVertices, w, h)
        {
            weights = other.weights;
            nodes = other.nodes;
        }

        public bool IsEdge(int e1, int e2) => weights[e1, e2] != 0;

        public float this[int e1, int e2] { 
            set { weights[e1, e2] = value; weights[e2, e1] = value; }
            get => weights[e1, e2];
        }

        public Graph[] GetPopulation(int popSize) => [.. Enumerable.Range(0, popSize).Select(i => new Graph(numVertices, w, h, true) { weights = this.weights })];

        public float Fitness(Approach a) {
            switch (a)
            {
                case Approach.byNaive:
                    {
                        float sum = 0;
                        for (int i = 0; i < numVertices; i++)
                        {
                            for (int j = i + 1; j < numVertices; j++)
                            {
                                if (IsEdge(i, j))
                                {
                                    sum += MathF.Pow(Util.Dist(nodes![i], nodes[j]) - weights[i, j], 2);
                                }
                            }
                        }
                        return sum;
                    }
                case Approach.byProportional:
                    {
                        float k = 0, sumOfDifferences = 0;
                        bool firstTime = true;
                        for (int i = 0; i < numVertices; i++)
                        {
                            for (int j = i + 1; j < numVertices; j++)
                            {
                                if (IsEdge(i, j))
                                {
                                    if (firstTime) { k = MathF.Pow((Util.Dist(nodes![i], nodes[j]) - weights[i, j]), 2f) / proportionalityDenominator; firstTime = false; }
                                    else
                                    {
                                        sumOfDifferences += MathF.Pow((Util.Dist(nodes![i], nodes[j]) - weights[i, j]), 2f) % k;
                                    }
                                }
                            }
                        }
                        return sumOfDifferences;
                    }
                default: throw new ArgumentException("Unknown approach!");
            }
        }
    }
}
