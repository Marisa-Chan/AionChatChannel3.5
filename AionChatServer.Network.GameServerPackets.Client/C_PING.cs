using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets.Client
{
	internal class C_PING : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadC();
		}
	}
}
