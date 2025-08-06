using System;
using System.Text;
using AionChatServer.Modles;
using AionChatServer.Services;
using Hsfynet.Packet;

namespace AionChatServer.Network.AionPackets.Client
{
	internal class CM_PLAYER_AUTH : AbstractClientPacket
	{
		protected override void ReadImpl()
		{
			ReadB(23);
			int num = ReadH();
			ReadH();
			ReadD();
			ReadD();
			int num2 = ReadH() * 2;
			byte[] array = ReadB(num2);
			num2 = ReadH() * 2;
			byte[] array2 = ReadB(num2);
			num2 = ReadH();
			byte[] array3 = ReadB(num2);
			try
			{
				string text = Encoding.Unicode.GetString(array).Split('@')[0];
				string @string = Encoding.Unicode.GetString(array2);
				Logger.Info($"Player apply join [{@string}] char name [{text}]", ConsoleColor.Yellow);
				ChatService.RegisterPlayerConnection(new ChatClient(num, text, @string, array3, array, (CConnection)base.Connection));
			}
			catch (Exception ex)
			{
				Logger.Error(ex.Message);
			}
		}
	}
}
