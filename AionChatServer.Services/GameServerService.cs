using AionChatServer.Network.GameServerPackets;
using AionChatServer.Network.GameServerPackets.Server;
using Hsfynet;

namespace AionChatServer.Services
{
	internal class GameServerService
	{
		public static int SERVER_COUNTRY_CODE = 5;

		public static int GAMESERVER_ID = 1;

		public static GConnection? Connection;

		internal static void RegisterGameServer(int P_0, Connection? P_1)
		{
			GAMESERVER_ID = P_0;
			Connection = (GConnection)P_1;
			Connection.SendPacket(new S_CONNECTED());
		}
	}
}
