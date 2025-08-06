using System.Collections.Concurrent;
using System.Text;
using AionChatServer.Modles;
using AionChatServer.Network.AionPackets;
using AionChatServer.Network.AionPackets.Server;

namespace AionChatServer.Services
{
	internal class BroadcastService
	{
		private static ConcurrentDictionary<int, ChatClient> clients = new ConcurrentDictionary<int, ChatClient>();

		public static void AddClient(ChatClient P_0)
		{
			ChatClient client = P_0;
			clients.AddOrUpdate(client.ClientId, client, delegate(int P_0, ChatClient P_1)
			{
				P_1 = client;
				return P_1;
			});
		}

		public static void RemoveClient(ChatClient P_0)
		{
			clients.TryRemove(P_0.ClientId, out P_0);
		}

		public static void BroadcastMessage(Message P_0)
		{
			Logger.Msg($"[ChannelID:{P_0.Channel.ChannelId}][CharID:{P_0.SenderClient.ClientId}]{P_0.SenderClient.CharName}:{Encoding.Unicode.GetString(P_0.Text)}");
			foreach (ChatClient value in clients.Values)
			{
				if (value.IsInChannel(P_0.Channel))
				{
					SendMessage(value, P_0);
				}
			}
		}

		public static void SendMessage(ChatClient P_0, Message P_1)
		{
			CConnection connection = P_0.Connection;
			P_1.TargetClient = P_0;
			connection.SendPacket(new SM_CHANNEL_MESSAGE(P_1));
		}
	}
}
