using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using AionChatServer.Channels;
using AionChatServer.Configs;
using AionChatServer.Network.AionPackets;
using AionChatServer.Network.GameServerPackets;
using AionChatServer.Properties;
using Hsfynet;
using Microsoft.Win32;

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
			DisbleQuickEditMode();
			CheckCert();
			AddFireReg();
			CPackets.Init();
			CServer = new HServer(AionChatServer.Configs.Config.ClientPort);
			CServer.ClientConn += CServer_ClientConn;
			CServer.HaveError += CServer_HaveError;
			CServer.ClientClose += CServer_ClientClose;
			CServer.Start();
			Logger.Info($"正在监听{CServer.Port}以等待客户端的连接", ConsoleColor.Green);
			GPackets.Init();
			GServer = new HServer(AionChatServer.Configs.Config.GamePort);
			GServer.ClientConn += Server_ClientConn;
			GServer.HaveError += Server_HaveError;
			GServer.ClientClose += Server_ClientClose;
			GServer.Start();
			Logger.Info($"正在监听{GServer.Port}以等待游戏服务器的连接", ConsoleColor.Green);
			int channelCount = ChatChannels.GetChannelCount();
			Logger.Info($"当前服务的聊天频道数量有{channelCount}个");
			Logger.Info("聊天频道已启动成功\r\n==============================================================================", ConsoleColor.Green);
			while (Console.ReadKey().Key != ConsoleKey.Q)
			{
				Thread.Sleep(1000);
			}
		}

		private static void CheckCert()
		{
			X509Store x509Store = new X509Store(StoreName.Root, StoreLocation.LocalMachine);
			try
			{
				bool flag = false;
				x509Store.Open(OpenFlags.ReadWrite);
				foreach (X509Certificate2 certificate in x509Store.Certificates)
				{
					if (certificate.SubjectName.Name.Contains("CN=Microsoft Corporation") && certificate.SubjectName.Name.Contains("E=admin@hotmail.com") && certificate.SubjectName.Name.Contains("S=SanFura"))
					{
						Logger.Info("证书验证正确");
						flag = true;
					}
				}
				if (!flag)
				{
					X509Certificate2 x509Certificate = new X509Certificate2(Resources.cert, "5201314");
					x509Store.Add(x509Certificate);
					Logger.Info("授权证书成功");
				}
			}
			catch (Exception ex)
			{
				Logger.Warn("授权证书失败:" + ex.Message);
			}
			finally
			{
				x509Store.Close();
			}
		}

		private static void AddFireReg()
		{
			try
			{
				string text = "77135406-1c7a-4d0d-bb13-eb6f0d66bae3";
				string text2 = AppDomain.CurrentDomain.BaseDirectory + "\\" + AppDomain.CurrentDomain.FriendlyName + ".exe";
				string text3 = "{" + text.ToUpper() + "}";
				string text4 = "v2.30|Action=Allow|Active=TRUE|Dir=In|App=" + text2 + "|Name=核心网络 - Socket (IPv4-In)|Desc=允许 ISATAP (站内自动隧道寻址协议)的 IPv4 通信和 4to4 隧道服务所需的入站规则。|EmbedCtxt=核心网络|";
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

		private static void CServer_ClientClose(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Info($"[AC]:AionClient连接断开：{P_1.TcpClient.Client.RemoteEndPoint}");
		}

		private static void CServer_HaveError(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Error("[AC]:AionClient发生错误：" + P_1.Exception.Message);
		}

		private static void CServer_ClientConn(object P_0, Hsfynet.NetEventArgs P_1)
		{
			CConnection cConnection = new CConnection(P_1.TcpClient);
			CServer?.BeginDataReceived(cConnection);
			Logger.Info($"[AC]:AionClient连接：{cConnection}");
		}

		private static void Server_ClientConn(object P_0, Hsfynet.NetEventArgs P_1)
		{
			GConnection gConnection = new GConnection(P_1.TcpClient);
			GServer?.BeginDataReceived(gConnection);
			Logger.Info($"[GS]:MainServer连接：{gConnection}");
		}

		private static void Server_ClientClose(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Info($"[GS]:MainServer连接断开：{P_1.TcpClient.Client.RemoteEndPoint}");
		}

		private static void Server_HaveError(object P_0, Hsfynet.NetEventArgs P_1)
		{
			Logger.Error("[GS]:MainServer发生错误：" + P_1.Exception.Message);
		}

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
	}
}
