using System;

namespace TEMA1_RC
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- SIMULARE TOKEN RING ---");

            int numNodes = 10;
            Node[] nodes = new Node[numNodes];

            for (int i = 0; i < numNodes; i++)
            {
                nodes[i] = new Node(i + 1);
            }

            for (int i = 0; i < numNodes; i++)
            {
                nodes[i].NextNode = nodes[(i + 1) % numNodes];
                nodes[i].StartProcessing();
            }

            nodes[0].HasDataToSend = true;
            nodes[0].TargetDestination = 6;
            nodes[0].MessageData = "11010110";

            Frame initialToken = new Frame { IsToken = true, IsBusy = false };
            nodes[0].ReceiveFrame(initialToken);

            Console.ReadLine();
        }
    }
}