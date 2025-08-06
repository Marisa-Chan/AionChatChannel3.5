using AionChatServer.Modles;
using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets.Server
{
	internal class SM_CHANNEL_MESSAGE : AbstractServerPacket
	{
		private Message message;

		public SM_CHANNEL_MESSAGE(Message P_0)
		{
			message = P_0;
		}

		protected override void WriteImpl(Connection P_0)
		{
			WriteC(0);
			WriteD(message.Channel.ChannelId);
			WriteD(message.SenderClient.ClientId);
			WriteD(0);
			WriteH(message.SenderClient.Identifier.Length / 2);
			WriteB(message.SenderClient.Identifier);
			WriteH(message.size() / 2);
			WriteB(message.Text);
		}
	}
}
