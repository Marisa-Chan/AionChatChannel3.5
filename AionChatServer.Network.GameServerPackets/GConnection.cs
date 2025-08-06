using System;
using System.Net.Sockets;
using AionChatServer.Configs;
using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets
{
	internal class GConnection : Connection
	{
		public GConnection(TcpClient P_0)
			: base(P_0)
		{
		}

		public override AbstractClientPacket? GetPacket(int P_0)
		{
			return GPackets.GetClientPacket(P_0);
		}

		public override int GetServerPacketOpcode(Type P_0)
		{
			return GPackets.GetServerPacketOpcode(P_0);
		}

		public override void Log(string P_0, LoggerType P_1)
		{
			switch (P_1)
			{
			case LoggerType.INFO:
				Logger.Info("[GS]:" + P_0);
				break;
			case LoggerType.WARN:
				Logger.Warn("[GS]:" + P_0);
				break;
			case LoggerType.ERROR:
				Logger.Error("[GS]:" + P_0);
				break;
			case LoggerType.PACKET:
				if (Config.ShowPacketName)
				{
					Logger.Info("[GS]:" + P_0);
				}
				break;
			}
		}
	}
}
