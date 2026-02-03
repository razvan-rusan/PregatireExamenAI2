using System.Security.Cryptography.Xml;

namespace PregatireExamenAI2
{
    public partial class Form1 : Form
    {
        #region GeneticAlgorithmVariables
        const Approach fitnessApproach = Approach.byNaive;
        Graph[]? population;
        const int populationSize = 10_000, epochCount = 1_000;
        Graph? mostFitSpecimen;
        #endregion

        Graph? graph;
        Graphics? graphics;
        Bitmap? bitmap;
        const float vertexRadius = 30.0f;
        static readonly Random rnd = new();
        public Form1()
        {
            InitializeComponent();
        }

        void InitPopulation()
        {
            population = graph!.GetPopulation(populationSize);
        }

        void Iterate(int topN, float amt)
        {
            population = population!.OrderBy(g => g.Fitness(fitnessApproach))  // Change back to OrderBy (minimize)
                            .Take(topN)
                            .ToArray();

            List<Graph> newPopulation = [];
            int eliteCount = Math.Max(1, topN / 10);
            for (int k = 0; k < eliteCount; k++) {
                newPopulation.Add(new Graph(population[k], pictureBox1.Width, pictureBox1.Height));
            }
            
            for (int k = eliteCount; k < populationSize; k++) {
                int i = rnd.Next(topN), j = rnd.Next(topN);
                while (i == j) j = rnd.Next(topN);
                newPopulation.Add(Mutate(Crossover(population[i], population[j]), amt));
            }
            population = newPopulation.ToArray();
        }

        Graph Mutate(Graph g, float amt) {
            Graph gCopy = new(g, pictureBox1.Width, pictureBox1.Height);
            int idx = rnd.Next(gCopy.nodes!.Length);
            gCopy.nodes![idx].X += (rnd.NextSingle() - 0.5f) * 2f * amt;
            gCopy.nodes![idx].Y += (rnd.NextSingle() - 0.5f) * 2f * amt;
            return gCopy;
        }

        Graph Crossover(Graph g1, Graph g2) {
            ArgumentNullException.ThrowIfNull(g1.nodes);
            ArgumentNullException.ThrowIfNull(g2.nodes);
            if (g1.numVertices != g2.numVertices) throw new ArgumentException("Graphs should have same number of vertices!");
            Graph g1Copy = new(g1, pictureBox1.Width, pictureBox1.Height);
            for (int i = rnd.Next(g1.nodes.Length); i < g1.nodes.Length; i++) {
                g1Copy.nodes![i] = g2.nodes[i];
            }
            return g1Copy;
        }

        private float averageFitness() 
            => population!.Select(g => g.Fitness(fitnessApproach))
                          .Aggregate((Sum: 0.0f, Count: 0),
                                     (acc, x) => (acc.Sum + x, acc.Count + 1),
                                     acc => acc.Count > 0 ? acc.Sum / acc.Count : 0);

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGraph();
            #region GeneticAlgorithm
            InitPopulation();
            for (int i = 0; i < epochCount; i++)
            {
                Iterate(topN: 100, amt: Util.Remap(i,0,epochCount,400,50));
                listBox1.Items.Add($"Average fitness: {averageFitness():N2}");
            }
            mostFitSpecimen=population!.OrderBy(g => g.Fitness(fitnessApproach)).ToArray()[0];            
            #endregion
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            graphics = Graphics.FromImage(bitmap);
            DrawGraph(mostFitSpecimen);
            pictureBox1.Image = bitmap;
        }
        private void LoadGraph() {
            Graph.proportionalityDenominator = Util.Gcd(pictureBox1.Width, pictureBox1.Height);
            TextReader reader = new StreamReader(@"../../../data2.txt");
            int n = int.Parse(reader.ReadLine()!);
            graph = new Graph(n, pictureBox1.Width, pictureBox1.Height, true);
            for (string? line = reader.ReadLine(); line != null; line = reader.ReadLine()) { 
                (int e1, int e2, float w) = line.Split(' ', StringSplitOptions.RemoveEmptyEntries) is { Length: 3 } parts
                    ? (int.Parse(parts[0]), int.Parse(parts[1]), float.Parse(parts[2]))
                    : throw new FormatException("Invalid line format");
                graph[e1, e2] = w;
            }       
        }
        private void DrawGraph(in Graph someGraph) {
            using Pen pen = new(Color.Black, 7);
            using Brush brush = new SolidBrush(Color.Red);
            ArgumentNullException.ThrowIfNull(someGraph.nodes);
            for (int i = 0; i < someGraph.numVertices; i++) {
                for (int j = i + 1 /*adjacency matrix is symmetric w.r.t first diagonal*/; j < someGraph.numVertices; j++) {
                    if (someGraph.IsEdge(i, j))
                    {
                        graphics?.DrawLine(pen, someGraph.nodes[i].X, someGraph.nodes[i].Y, someGraph.nodes[j].X, someGraph.nodes[j].Y);
                        graphics?.FillEllipse(brush, someGraph.nodes[i].X - vertexRadius/2, someGraph.nodes[i].Y - vertexRadius/2, vertexRadius, vertexRadius);
                        graphics?.FillEllipse(brush, someGraph.nodes[j].X - vertexRadius/2, someGraph.nodes[j].Y - vertexRadius/2, vertexRadius, vertexRadius);
                    } 
                }
            }
        }
    }
}
