using AionChatServer.Modles;

namespace AionChatServer.Channels
{
	public class RegionChannel : RaceChannel
	{
		protected internal int mapId;

		public RegionChannel(int P_0, Race P_1, string P_2)
			: base(ChannelType.PUBLIC, P_1, P_2)
		{
			mapId = P_0;
		}
	}
}
