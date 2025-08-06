using AionChatServer.Services;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets.Client
{
	internal class C_CONNECT : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadC();
			ReadD();
			GameServerService.RegisterGameServer(ReadD(), base.Connection);
		}
	}
}
