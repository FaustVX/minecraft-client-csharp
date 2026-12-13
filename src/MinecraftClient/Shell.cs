using System;
using System.Collections.Generic;

namespace MinecraftClient
{
	class Shell
	{
		private const string DefaultHost = "127.0.0.1";
		private const int DefaultPort = 25575;
		private const string DefaultPassword = "minecraft";

		static void Main(string[] args)
		{
			string host = DefaultHost;
			int port = DefaultPort;
			string password = DefaultPassword;

			// Parse arguments.
			Loop: for (int i = 0; i < args.Length; i++)
			{
				switch (args[i])
				{
					case "--host":
						host = args[i + 1];
						i++;
						break;
					case "--port":
						port = int.Parse(args[i + 1]);
						i++;
						break;
					case "--password":
						password = args[i + 1];
						i++;
						break;
					case "--":
						args = args[i..];
						break Loop;
					default:
						Console.WriteLine($"Unknown argument: {args[i]}");
						Environment.Exit(1);
						break;
				}
			}
			if (args[0] == "--")
				args = args[1..];
			else
				args = Array.Empty<string>();

			// Connect and authenticate.
			using (MinecraftClient client = new MinecraftClient(host, port))
			{
				if (!client.Authenticate(password))
				{
					Console.WriteLine("authentication failure");
					Environment.Exit(2);
					return;
				}

				// Start RCON shell.
				List<String> quitCommands = new List<String> { "exit", "quit" };
				if (args.Length == 0)
					Console.WriteLine("Starting RCON shell. Use 'exit', 'quit', or Ctrl-C to exit.");
				foreach (var command in GetArgs(args))
				{
					if (quitCommands.Contains(command)) { break; }

					if (client.SendCommand(command, out var resp))
					{
						Console.WriteLine(resp.Body);
					}
					else
					{
						Console.WriteLine("Error sending command.");
						break;
					}
				}

				static IEnumerable<string> GetArgs(string[] args)
				{
					if (args.Length != 0)
						return args;
					return ReadLine();

					static IEnumerable<string> ReadLine()
					{
						while (true)
						{
							Console.Write("> ");
							var line = Console.ReadLine();
							if (line == null)
								yield break;
							yield return line;
						}
					}
				}
			}
		}
	}
}
