using AionChatServer.Modles;

namespace AionChatServer.Channels
{
	public class TradeChannel : RaceChannel
	{
		public TradeChannel(Race P_0, string P_1)
			: base(ChannelType.TRADE, P_0, P_1)
		{
		}
	}
}
