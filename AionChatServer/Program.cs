using System;
using System.Threading;
using System.IO;
using AionChatServer.Channels;
using AionChatServer.Configs;
using AionChatServer.Network.AionPackets;
using AionChatServer.Network.GameServerPackets;
using Hsfynet;

#if OS_WINDOWS
using System.Runtime.InteropServices;
using Microsoft.Win32;
#endif

namespace AionChatServer
{
	internal class Program
	{
		private static HServer? GServer;

		private static HServer? CServer;

		private static string TitleText = "Aion Chat Server v3512.1004 | Press Q to Exit";

		private static void Main(string[] P_0)
		{
			Console.Title = TitleText;
#if OS_WINDOWS
			DisbleQuickEditMode();
			AddFireReg();
#endif
			CPackets.Init();
			CServer = new HServer(AionChatServer.Configs.Config.ClientPort);
			CServer.ClientConn += CServer_ClientConn;
			CServer.HaveError += CServer_HaveError;
			CServer.ClientClose += CServer_ClientClose;
			CServer.Start();
			Logger.Info($"Listen {CServer.Port} for client connection", ConsoleColor.Green);
			GPackets.Init();
			GServer = new HServer(AionChatServer.Configs.Config.GamePort);
			GServer.ClientConn += Server_ClientConn;
			GServer.HaveError += Server_HaveError;
			GServer.ClientClose += Server_ClientClose;
			GServer.Start();
			Logger.Info($"Listen {GServer.Port} for gameserver connection", ConsoleColor.Green);
			int channelCount = ChatChannels.GetChannelCount();
			Logger.Info($"Number of channels: {channelCount}");
			Logger.Info("Chat channel successfully started\r\n==============================================================================", ConsoleColor.Green);
			while (Console.ReadKey().Key != ConsoleKey.Q)
			{
				Thread.Sleep(1000);
			}
		}

#if OS_WINDOWS
		private static void AddFireReg()
		{
			try
			{
				string text = "77135406-1c7a-4d0d-bb13-eb6f0d66bae3";
				string text2 = AppDomain.CurrentDomain.BaseDirectory + Path.DirectorySeparatorChar + AppDomain.CurrentDomain.FriendlyName + ".exe";
				string text3 = "{" + text.ToUpper() + "}";
				string text4 = "v2.30|Action=Allow|Active=TRUE|Dir=In|App=" + text2 + "|Name=Core network - Socket (IPv4-In)|Desc=Inbound rule required to allow IPv4 communication for ISATAP (Intra-Site Automatic Tunnel Addressing Protocol) and 4to4 tunneling services。|EmbedCtxt=Core network|";
				string[] array = new string[3] { "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\FirewallRules", "SYSTEM\\ControlSet001\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\FirewallRules", "SYSTEM\\ControlSet002\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\FirewallRules" };
				foreach (string text5 in array)
				{
					if (!RegistryHelp.IsExist(Registry.LocalMachine, text5, text3))
					{
						RegistryHelp.CreateRegistryKey(Registry.LocalMachine, text5, text3, text4);
					}
					else
					{
						RegistryHelp.SetRegistryValue(Registry.LocalMachine, text5, text3, text4);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Warn(ex.Message);
			}
		}
#endif

		private static void CServer_ClientClose(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Info($"[AC]:AionClient disconnect: {P_1.TcpClient.Client.RemoteEndPoint}");
		}

		private static void CServer_HaveError(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Error("[AC]:AionClient error: " + P_1.Exception.Message);
		}

		private static void CServer_ClientConn(object P_0, Hsfynet.NetEventArgs P_1)
		{
			CConnection cConnection = new CConnection(P_1.TcpClient);
			CServer?.BeginDataReceived(cConnection);
			Logger.Info($"[AC]:AionClient connect: {cConnection}");
		}

		private static void Server_ClientConn(object P_0, Hsfynet.NetEventArgs P_1)
		{
			GConnection gConnection = new GConnection(P_1.TcpClient);
			GServer?.BeginDataReceived(gConnection);
			Logger.Info($"[GS]:MainServer connect: {gConnection}");
		}

		private static void Server_ClientClose(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Info($"[GS]:MainServer disconnect: {P_1.TcpClient.Client.RemoteEndPoint}");
		}

		private static void Server_HaveError(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Error("[GS]:MainServer error: " + P_1.Exception.Message);
		}

#if OS_WINDOWS
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern IntPtr GetStdHandle(int P_0);

		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool GetConsoleMode(IntPtr P_0, out uint P_1);

		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool SetConsoleMode(IntPtr P_0, uint P_1);

		public static void DisbleQuickEditMode()
		{
			IntPtr stdHandle = GetStdHandle(-10);
			GetConsoleMode(stdHandle, out var num);
			num &= 0xFFFFFFBFu;
			num &= 0xFFFFFFDFu;
			SetConsoleMode(stdHandle, num);
		}
#endif

	}
}
