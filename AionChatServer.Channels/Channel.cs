using System.Text;
using AionChatServer.Modles;

namespace AionChatServer.Channels
{
	public abstract class Channel
	{
		private readonly ChannelType channelType;

		private readonly byte[] identifierBytes;

		private readonly string identifier;

		private readonly int channelId;

		public virtual int ChannelId => channelId;

		public virtual ChannelType ChannelType => channelType;

		public virtual byte[] IdentifierBytes => identifierBytes;

		public Channel(ChannelType P_0, string P_1)
		{
			channelType = P_0;
			identifier = P_1;
			channelId = IdFactory.NextId();
			identifierBytes = Encoding.Unicode.GetBytes(identifier);
		}
	}
}
