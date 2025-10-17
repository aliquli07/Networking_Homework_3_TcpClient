using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Text.Json;
using System.Linq;


namespace Networking_Homework_3
{
    class Program
    {
        static void Main()
        {
            var listener = new TcpListener(IPAddress.Loopback, 31000);
            listener.Start();

            var client = listener.AcceptTcpClient();
            var stream = client.GetStream();
            var reader = new StreamReader(stream);
            var writer = new StreamWriter(stream) { AutoFlush = true };

            while (true)
            {
                var json = reader.ReadLine();
                if (string.IsNullOrEmpty(json)) continue;

                var cmd = JsonSerializer.Deserialize<Command>(json);
                string result = "";

                if (cmd.Text == Command.PROCLIST)
                {
                    var procs = Process.GetProcesses().Select(p => p.ProcessName);
                    result = string.Join(", ", procs);
                }
                else if (cmd.Text == Command.KILL)
                {
                    try
                    {
                        foreach (var p in Process.GetProcessesByName(cmd.Param))
                            p.Kill();
                        result = "Process " + cmd.Param + " killed.";
                    }
                    catch
                    {
                        result = "Failed to kill " + cmd.Param;
                    }
                }
                else if (cmd.Text == Command.RUN)
                {
                    try
                    {
                        Process.Start(cmd.Param);
                        result = "Process " + cmd.Param + " started.";
                    }
                    catch
                    {
                        result = "Failed to start " + cmd.Param;
                    }
                }
                else
                {
                    result = "Unknown command.";
                }

                var responseJson = JsonSerializer.Serialize(result);
                writer.WriteLine(responseJson);
            }
        }
    }
}
