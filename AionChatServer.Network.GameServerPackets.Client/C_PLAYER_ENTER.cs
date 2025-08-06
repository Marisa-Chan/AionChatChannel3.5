using System;
using System.Text;
using Hsfynet.Packet;

namespace AionChatServer.Network.GameServerPackets.Client
{
	internal class C_PLAYER_ENTER : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadC();
			int num = ReadH() * 2;
			byte[] array = ReadB(num);
			string @string = Encoding.Unicode.GetString(array);
			int num2 = ReadD();
			ReadD();
			int num3 = ReadH();
			ReadC();
			ReadD();
			ReadC();
			int num4 = ReadH();
			ReadD();
			ReadQ();
			ReadC();
			ReadD();
			ReadD();
			ReadD();
			ReadD();
			ReadD();
			ReadD();
			Logger.Info($"[GS]: [{num2}] complete sync data [{@string}][{num3}:{num4}]", ConsoleColor.Green);
		}
	}
}
