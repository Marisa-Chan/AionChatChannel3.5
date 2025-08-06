using System.Text;
using AionChatServer.Services;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets.Client
{
	internal class C_PLAYER_LOGOUT : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadC();
			int num = ReadH() * 2;
			byte[] array = ReadB(num);
			ChatService.PlayerLogout(Encoding.Unicode.GetString(array));
		}
	}
}
