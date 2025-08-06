using AionChatServer.Channels;
using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets.Server
{
	internal class SM_CHANNEL_RESPONSE : AbstractServerPacket
	{
		private Channel channel;

		private int channelIndex;

		public SM_CHANNEL_RESPONSE(Channel P_0, int P_1)
		{
			channel = P_0;
			channelIndex = P_1;
		}

		protected override void WriteImpl(Connection P_0)
		{
			WriteC(64);
			WriteH(channelIndex);
			WriteH(0);
			WriteD(channel.ChannelId);
		}
	}
}
