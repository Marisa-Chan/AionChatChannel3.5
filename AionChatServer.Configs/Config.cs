using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace AionChatServer.Configs
{
	internal class Config
	{
		public static ushort ClientPort;

		public static ushort GamePort;

		public static bool ShowMsgInConsole;

		public static bool ShowMsgLog;

		public static bool ShowPacketName;

		static Config()
		{
			ClientPort = 10241;
			GamePort = 10254;
			ShowMsgInConsole = true;
			ShowMsgLog = true;
			ShowPacketName = false;
			try
			{
				if (!File.Exists("Config.xml"))
				{
					Logger.Error("Can not find the file:worldid.xml");
					return;
				}
				Logger.Info("Loading config: Config.xml", ConsoleColor.Yellow);
				XElement xElement = XDocument.Load("Config.xml").Elements("hsfy").ElementAt(0);
				XElement xElement2 = xElement.Element("cs_port");
				if (xElement2 != null)
				{
					ClientPort = ushort.Parse(xElement2.Value);
				}
				xElement2 = xElement.Element("gs_port");
				if (xElement2 != null)
				{
					GamePort = ushort.Parse(xElement2.Value);
				}
				xElement2 = xElement.Element("console_message");
				if (xElement2 != null)
				{
					ShowMsgInConsole = bool.Parse(xElement2.Value);
				}
				xElement2 = xElement.Element("log_message");
				if (xElement2 != null)
				{
					ShowMsgLog = bool.Parse(xElement2.Value);
				}
				xElement2 = xElement.Element("show_packet");
				if (xElement2 != null)
				{
					ShowPacketName = bool.Parse(xElement2.Value);
				}
				Logger.Info($"Show chat messages in console: {ShowMsgInConsole}");
				Logger.Info($"Log chat messages to log file: {ShowMsgLog}");
				Logger.Info($"Display data packet name: {ShowPacketName}");
			}
			catch (Exception ex)
			{
				Logger.Error(ex.Message);
			}
		}
	}
}
