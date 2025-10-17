using System;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;


namespace Client
{
    class Program
    {
        static void Main()
        {
            var client = new TcpClient("127.0.0.1", 31000);
            var stream = client.GetStream();
            var reader = new StreamReader(stream);
            var writer = new StreamWriter(stream) { AutoFlush = true };

            while (true)
            {
                Console.WriteLine("Command List:proclist,run (application name),kill Aplication name");
                Console.Write("> ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                var parts = input.Split(' ', 2);
                var cmd = new Command
                {
                    Text = parts[0],
                    Param = parts.Length > 1 ? parts[1] : null
                };

                var json = JsonSerializer.Serialize(cmd);
                writer.WriteLine(json);

                var responseJson = reader.ReadLine();
                var response = JsonSerializer.Deserialize<string>(responseJson);
                Console.WriteLine(response);
            }
        }
    }
}
