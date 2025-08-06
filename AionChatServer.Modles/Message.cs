using AionChatServer.Channels;

namespace AionChatServer.Modles
{
	internal class Message
	{
		private Channel channel;

		private byte[] text;

		private ChatClient sender;

		private ChatClient target;

		public virtual Channel Channel => channel;

		public virtual byte[] Text => text;

		public virtual ChatClient SenderClient => sender;

		public virtual ChatClient? TargetClient
		{
			set
			{
				target = value;
			}
		}

		public Message(Channel P_0, byte[] P_1, ChatClient P_2)
		{
			channel = P_0;
			text = P_1;
			sender = P_2;
		}

		public virtual int size()
		{
			return text.Length;
		}
	}
}
