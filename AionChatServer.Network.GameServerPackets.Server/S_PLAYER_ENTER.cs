using System.Text;
using AionChatServer.Services;
using Hsfynet;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets.Server
{
	internal class S_PLAYER_ENTER : AbstractServerPacket
	{
		private string CharName { get; set; }

		private int CharId { get; set; }

		public S_PLAYER_ENTER(string P_0, int P_1)
		{
			CharName = P_0;
			CharId = P_1;
		}

		protected override void WriteImpl(Connection P_0)
		{
			WriteC(64);
			byte[] bytes = Encoding.Unicode.GetBytes(CharName);
			int num = bytes.Length / 2;
			WriteH(num);
			WriteB(bytes);
			WriteD(GameServerService.GAMESERVER_ID);
			WriteD(0);
			WriteH(CharId);
			WriteC(0);
			WriteD(2);
			WriteC(0);
			WriteD(1);
		}
	}
}
