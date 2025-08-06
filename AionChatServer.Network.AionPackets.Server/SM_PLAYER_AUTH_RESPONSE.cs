using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets.Server
{
	internal class SM_PLAYER_AUTH_RESPONSE : AbstractServerPacket
	{
		protected override void WriteImpl(Connection P_0)
		{
			WriteC(64);
			WriteD(1);
			WriteH(3037);
		}
	}
}
