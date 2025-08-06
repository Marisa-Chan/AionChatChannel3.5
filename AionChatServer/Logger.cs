using System;
using System.IO;

namespace AionChatServer
{
	internal class Logger
	{
		static Logger()
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		}

		internal static void Info(string P_0, ConsoleColor P_1)
		{
			string obj = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [INFO] >> {P_0}";
			WriteLog(obj);
			Console.ForegroundColor = P_1;
			Console.WriteLine(obj);
			Console.ResetColor();
		}

		internal static void Info(string P_0)
		{
			string obj = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [INFO] >> {P_0}";
			WriteLog(obj);
			Console.WriteLine(obj);
		}

		internal static void Error(string P_0)
		{
			string obj = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [ERROR] >> {P_0}";
			WriteLog(obj);
			Console.BackgroundColor = ConsoleColor.Red;
			Console.WriteLine(obj);
			Console.ResetColor();
		}

		internal static void Warn(string P_0)
		{
			string obj = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [WARN] >> {P_0}";
			WriteLog(obj);
			Console.BackgroundColor = ConsoleColor.Yellow;
			Console.WriteLine(obj);
			Console.ResetColor();
		}

		internal static void Msg(string P_0)
		{
			WriteMessage($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} >> {P_0}");
		}

		private static void WriteLog(string P_0)
		{
			using FileStream fileStream = new FileStream("logs" + Path.DirectorySeparatorChar + "log-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
			using StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.WriteLine(P_0);
			streamWriter.Flush();
			streamWriter.Close();
			fileStream.Close();
		}

		private static void WriteMessage(string P_0)
		{
			Console.WriteLine(P_0);
			using FileStream fileStream = new FileStream("logs" + Path.DirectorySeparatorChar + "message-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
			using StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.WriteLine(P_0);
			streamWriter.Flush();
			streamWriter.Close();
			fileStream.Close();
		}
	}
}
