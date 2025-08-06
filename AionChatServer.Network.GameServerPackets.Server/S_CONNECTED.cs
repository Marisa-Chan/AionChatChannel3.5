using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets.Server
{
	internal class S_CONNECTED : AbstractServerPacket
	{
		protected override void WriteImpl(Connection P_0)
		{
			WriteH(0);
			WriteH(0);
		}
	}
}
