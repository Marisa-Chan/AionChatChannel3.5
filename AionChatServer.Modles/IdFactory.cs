namespace AionChatServer.Modles
{
	internal class IdFactory
	{
		public static int id;

		public static int NextId()
		{
			id++;
			return id;
		}
	}
}
