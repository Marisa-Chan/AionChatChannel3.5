using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using AionChatServer.Channels;
using AionChatServer.Network.AionPackets;

namespace AionChatServer.Modles
{
	internal class ChatClient
	{
		[CompilerGenerated]
		private byte[] _003CToken_003Ek__BackingField;

		private readonly ConcurrentDictionary<ChannelType, Channel> ChannelsList = new ConcurrentDictionary<ChannelType, Channel>();

		internal string AccountName { get; set; }

		internal string CharName { get; set; }

		internal int ClientId { get; set; }

		internal byte[] Identifier { get; set; }

		internal byte[] Token
		{
			[CompilerGenerated]
			set
			{
				_003CToken_003Ek__BackingField = value;
			}
		}

		internal CConnection Connection { get; set; }

		public ChatClient(int P_0, string P_1, string P_2, byte[] P_3, byte[] P_4, CConnection P_5)
		{
			ClientId = P_0;
			CharName = P_1;
			AccountName = P_2;
			Token = P_3;
			Identifier = P_4;
			Connection = P_5;
		}

		public virtual void AddChannel(Channel P_0)
		{
			ChannelsList[P_0.ChannelType] = P_0;
		}

		public virtual bool IsInChannel(Channel P_0)
		{
			return ChannelsList.ContainsKey(P_0.ChannelType);
		}
	}
}
