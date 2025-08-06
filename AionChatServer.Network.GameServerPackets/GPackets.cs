using System;
using System.Collections.Concurrent;
using AionChatServer.Network.GameServerPackets.Client;
using AionChatServer.Network.GameServerPackets.Server;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets
{
	internal class GPackets
	{
		private static ConcurrentDictionary<int, BasePacket> ClientPacketsOpcs = new ConcurrentDictionary<int, BasePacket>();

		private static ConcurrentDictionary<Type, int> ServerPacketsOpcs = new ConcurrentDictionary<Type, int>();

		public static void Init()
		{
			ClientPacketsOpcs.Clear();
			ServerPacketsOpcs.Clear();
			AddClientPacket(1, new C_CONNECT());
			AddClientPacket(2, new C_PING());
			AddClientPacket(4, new C_PLAYER_ENTER());
			AddClientPacket(5, new C_PLAYER_LOGOUT());
			AddServerPacket(7, typeof(S_CONNECTED));
			AddServerPacket(3, typeof(S_PLAYER_ENTER));
			Logger.Info("GameServer packets initialized");
		}

		public static void AddClientPacket(int id, BasePacket type)
		{
			BasePacket packet = type;
			ClientPacketsOpcs.AddOrUpdate(id, packet, (key, oldvalue) => packet);
		}

		public static void AddServerPacket(int id, Type type)
		{
			ServerPacketsOpcs.AddOrUpdate(type, id, (key, oldvalue) => id);
		}

		public static AbstractClientPacket? GetClientPacket(int P_0)
		{
			if (ClientPacketsOpcs.TryGetValue(P_0, out BasePacket basePacket))
			{
				AbstractClientPacket obj = (AbstractClientPacket)basePacket.Clone();
				obj.Opcode = P_0;
				return obj;
			}
			return null;
		}

		public static int GetServerPacketOpcode(Type P_0)
		{
			if (ServerPacketsOpcs.TryGetValue(P_0, out var result))
			{
				return result;
			}
			return 16777215;
		}
	}
}
