using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using TEMA1_RC;

public class Node
{
    public int Id { get; set; }
    public Node NextNode { get; set; }
    private BlockingCollection<Frame> _receiveQueue = new BlockingCollection<Frame>();

    public bool HasDataToSend { get; set; }
    public int TargetDestination { get; set; }
    public string MessageData { get; set; }

    public Node(int id)
    {
        Id = id;
    }

    public void ReceiveFrame(Frame frame)
    {
        _receiveQueue.Add(frame);
    }

    public void StartProcessing()
    {
        Task.Run(() =>
        {
            foreach (var frame in _receiveQueue.GetConsumingEnumerable())
            {
                Thread.Sleep(500);

                if (frame.IsToken && !frame.IsBusy)
                {
                    if (HasDataToSend)
                    {
                        Console.WriteLine($"[Nod {Id}] Jeton capturat. Transmite spre Nod {TargetDestination}.");
                        frame.IsBusy = true;
                        frame.SourceId = Id;
                        frame.DestinationId = TargetDestination;
                        frame.Payload = MessageData;

                        frame.FCS = CrcAlgorithm.CalculateFCS(frame.Payload, logSteps: true);
                        frame.Acknowledged = false;
                        HasDataToSend = false;

                        PassToNextNode(frame);
                    }
                    else
                    {
                        Console.WriteLine($"[Nod {Id}] Jeton liber. Paseaza mai departe.");
                        PassToNextNode(frame);
                    }
                }
                else if (frame.IsBusy)
                {
                    if (frame.DestinationId == Id)
                    {
                        Console.WriteLine($"[Nod {Id}] Cadru primit (Destinatie). Incepere verificare...");

                        bool isDataValid = CrcAlgorithm.VerifyData(frame.Payload, frame.FCS, logSteps: true);

                        if (isDataValid)
                        {
                            Console.WriteLine($"[Nod {Id}] Date valide (Rest 0). ACK setat.");
                            frame.Acknowledged = true;
                        }
                        else
                        {
                            Console.WriteLine($"[Nod {Id}] Eroare date (Rest != 0). NACK.");
                        }

                        PassToNextNode(frame);
                    }
                    else if (frame.SourceId == Id)
                    {
                        Console.WriteLine($"[Nod {Id}] Cadru intors la Sursa.");
                        if (frame.Acknowledged)
                        {
                            Console.WriteLine($"[Nod {Id}] Succes (ACK primit). Jeton eliberat.");
                        }
                        else
                        {
                            Console.WriteLine($"[Nod {Id}] Esec (Fara ACK). Jeton eliberat.");
                        }

                        frame.IsBusy = false;
                        frame.SourceId = 0;
                        frame.DestinationId = 0;
                        frame.Payload = null;
                        frame.FCS = null;
                        frame.Acknowledged = false;

                        PassToNextNode(frame);
                    }
                    else
                    {
                        Console.WriteLine($"[Nod {Id}] Tranzit spre Nod {frame.DestinationId}.");
                        PassToNextNode(frame);
                    }
                }
            }
        });
    }

    private void PassToNextNode(Frame frame)
    {
        if (this.Id == 3 && NextNode.Id == 4 && frame.IsBusy && frame.Payload != null)
        {
            Random rnd = new Random();
            int chance = rnd.Next(1, 101);

            if (chance <= 10)
            {
                Console.WriteLine($"\n[ZGOMOT] Bit corupt intre Nod 3 si Nod 4!");

                char[] payloadChars = frame.Payload.ToCharArray();
                int bitToFlip = rnd.Next(0, payloadChars.Length);
                payloadChars[bitToFlip] = payloadChars[bitToFlip] == '0' ? '1' : '0';

                frame.Payload = new string(payloadChars);
                Console.WriteLine($"[ZGOMOT] Payload nou: {frame.Payload}\n");
            }
        }

        NextNode.ReceiveFrame(frame);
    }
}