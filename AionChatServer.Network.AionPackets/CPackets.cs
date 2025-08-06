using System;
using System.Collections.Concurrent;
using AionChatServer.Network.AionPackets.Client;
using AionChatServer.Network.AionPackets.Server;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets
{
	internal class CPackets
	{
		private static ConcurrentDictionary<int, BasePacket> ClientPacketsOpcs = new ConcurrentDictionary<int, BasePacket>();

		private static ConcurrentDictionary<Type, int> ServerPacketsOpcs = new ConcurrentDictionary<Type, int>();

		public static void Init()
		{
			ClientPacketsOpcs.Clear();
			ServerPacketsOpcs.Clear();
			AddClientPacket(5, new CM_PLAYER_AUTH());
			AddClientPacket(16, new CM_CHANNEL_REQUEST());
			AddClientPacket(24, new CM_CHANNEL_MESSAGE());
			AddClientPacket(255, new CM_PING());
			AddServerPacket(2, typeof(SM_PLAYER_AUTH_RESPONSE));
			AddServerPacket(17, typeof(SM_CHANNEL_RESPONSE));
			AddServerPacket(26, typeof(SM_CHANNEL_MESSAGE));
			Logger.Info("Client packets initialized");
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
