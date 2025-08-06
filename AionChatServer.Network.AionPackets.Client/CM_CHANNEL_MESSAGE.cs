using AionChatServer.Channels;
using AionChatServer.Modles;
using AionChatServer.Services;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets.Client
{
	internal class CM_CHANNEL_MESSAGE : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadC();
			ReadH();
			ReadD();
			ReadD();
			int num = ReadD();
			int num2 = ReadH() * 2;
			byte[] array = ReadB(num2);
			if (base.Connection != null)
			{
				ChatClient chatPlayer = ((CConnection)base.Connection).ChatPlayer;
				BroadcastService.BroadcastMessage(new Message(ChatChannels.GetChannelById(num), array, chatPlayer));
			}
		}
	}
}
