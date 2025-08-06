using System;
using System.Collections.Concurrent;
using AionChatServer.Channels;
using AionChatServer.Modles;
using AionChatServer.Network.AionPackets.Server;
using AionChatServer.Network.GameServerPackets.Server;

namespace AionChatServer.Services
{
	internal class ChatService
	{
		private static ConcurrentDictionary<int, ChatClient> Players = new ConcurrentDictionary<int, ChatClient>();

		public static Channel? RegisterPlayerWithChannel(ChatClient P_0, int P_1, byte[] P_2)
		{
			Channel channelByIdentifier = ChatChannels.GetChannelByIdentifier(P_2);
			if (channelByIdentifier != null)
			{
				P_0.AddChannel(channelByIdentifier);
			}
			return channelByIdentifier;
		}

		public static void PlayerLogout(string P_0)
		{
			ChatClient chatClient = null;
			lock (Players)
			{
				foreach (ChatClient value in Players.Values)
				{
					if (value.CharName == P_0)
					{
						chatClient = value;
						break;
					}
				}
			}
			if (chatClient != null && Players.TryRemove(chatClient.ClientId, out ChatClient chatClient2))
			{
				BroadcastService.RemoveClient(chatClient2);
				if (chatClient2.Connection != null)
				{
					Logger.Info($"Player exit channel: account [{chatClient2.AccountName}] charname [{chatClient2.CharName}]", ConsoleColor.Yellow);
					chatClient2.Connection.Close();
				}
				else
				{
					Logger.Warn($"Not verified player [ID:{chatClient2.ClientId}][{P_0}] reques to exit channel.");
				}
			}
		}

		internal static void RegisterPlayerConnection(ChatClient P_0)
		{
			ChatClient chatplayer = P_0;
			ChatClient chatClient = Players.AddOrUpdate(chatplayer.ClientId, chatplayer, delegate(int P_0, ChatClient P_1)
			{
				P_1 = chatplayer;
				return P_1;
			});
			if (chatClient != null)
			{
				if (GameServerService.Connection != null)
				{
					GameServerService.Connection.SendPacket(new S_PLAYER_ENTER(chatplayer.CharName, chatplayer.ClientId));
					chatplayer.Connection.SendPacket(new SM_PLAYER_AUTH_RESPONSE());
					chatplayer.Connection.ChatPlayer = chatClient;
					BroadcastService.AddClient(chatClient);
				}
				else
				{
					Logger.Warn("GameServer is not connected, player enter channel failed.");
				}
			}
		}
	}
}
