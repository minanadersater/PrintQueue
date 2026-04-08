namespace PrintQueue
{
    internal class Program
    {
        static void Main()
        {
            // Create and enqueue 5 documents
            var queue = new Queue<string>();
            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");

            // Step 1: Print queue contents and count
            Console.WriteLine("Queue: " + string.Join(" → ", queue));
            Console.WriteLine($"Count: {queue.Count}");

            // Step 2: Peek — view next document WITHOUT removing it
            Console.WriteLine($"\nNext to print (Peek): {queue.Peek()}");
            Console.WriteLine($"Count after Peek: {queue.Count}"); // still 5

            // Step 3: Process the queue — Dequeue removes and returns front
            Console.WriteLine("\n--- Processing queue ---");
            while (queue.Count > 0)
            {
                string doc = queue.Dequeue();
                Console.WriteLine($"Printing: {doc}");
            }

            // Step 4: TryDequeue on empty queue — safe, returns false
            bool success = queue.TryDequeue(out string result);
            Console.WriteLine($"\nTryDequeue on empty → success: {success}");
            Console.WriteLine($"Result value: '{result ?? "null"}'");
            // TryDequeue never throws — it returns false + default(T)
            // Compare: Dequeue() on empty queue THROWS InvalidOperationException
        }
    }
}
