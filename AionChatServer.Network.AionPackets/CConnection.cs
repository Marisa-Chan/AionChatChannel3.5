using System;
using System.Net.Sockets;
using AionChatServer.Configs;
using AionChatServer.Modles;
using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets
{
	internal class CConnection : Connection
	{
		public ChatClient? ChatPlayer { get; set; }

		public CConnection(TcpClient P_0)
			: base(P_0)
		{
		}

		public override AbstractClientPacket? GetPacket(int P_0)
		{
			return CPackets.GetClientPacket(P_0);
		}

		public override int GetServerPacketOpcode(Type P_0)
		{
			return CPackets.GetServerPacketOpcode(P_0);
		}

		public override void Log(string P_0, LoggerType P_1)
		{
			switch (P_1)
			{
			case LoggerType.INFO:
				Logger.Info("[CS]:" + P_0);
				break;
			case LoggerType.WARN:
				Logger.Warn("[CS]:" + P_0);
				break;
			case LoggerType.ERROR:
				Logger.Error("[CS]:" + P_0);
				break;
			case LoggerType.PACKET:
				if (Config.ShowPacketName)
				{
					Logger.Info("[CS]:" + P_0);
				}
				break;
			}
		}
	}
}
