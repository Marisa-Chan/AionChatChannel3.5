using System.Text;
using AionChatServer.Channels;
using AionChatServer.Network.AionPackets.Server;
using AionChatServer.Services;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets.Client
{
	internal class CM_CHANNEL_REQUEST : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadC();
			ReadH();
			int num = ReadH();
			int num2 = ReadH() * 2;
			byte[] array = ReadB(num2);
			if (array.Length >= 1 && base.Connection != null && ((CConnection)base.Connection).ChatPlayer != null)
			{
				Channel channel = ChatService.RegisterPlayerWithChannel(((CConnection)base.Connection).ChatPlayer, num, array);
				if (channel != null)
				{
					base.Connection.SendPacket(new SM_CHANNEL_RESPONSE(channel, num));
					return;
				}
				Logger.Warn($"Unable to find channel: channelIndex={num},Identifier={Encoding.Unicode.GetString(array)}");
			}
		}
	}
}
