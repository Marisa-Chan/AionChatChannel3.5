using AionChatServer.Modles;

namespace AionChatServer.Channels
{
	public abstract class RaceChannel : Channel
	{
		protected internal Race race;

		public RaceChannel(ChannelType P_0, Race P_1, string P_2)
			: base(P_0, P_2)
		{
			race = P_1;
		}
	}
}
