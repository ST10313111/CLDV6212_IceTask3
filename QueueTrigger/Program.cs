using Azure.Storage.Queues;
using System.Text.Json;

namespace QueueTrigger
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // i took out azure connection string to upload my work to github, but i have proof of my application working
            var connectionString = "#";

            // Queue name must match the one your function listens to
            var queueClient = new QueueClient(
                connectionString,
                "people-trigger",
                new QueueClientOptions { MessageEncoding = QueueMessageEncoding.Base64 } // ensure Base64
            );

            // Create queue if it doesn't exist
            await queueClient.CreateIfNotExistsAsync();

            // Build test object
            var person = new { Name = "Kaeden", Email = "Kaeden@example.com" };

            // Serialize object to JSON
            string json = JsonSerializer.Serialize(person);

            // Send as plain JSON string
            await queueClient.SendMessageAsync(json);

            Console.WriteLine($"Message sent: {json}");
        }
    }
}
