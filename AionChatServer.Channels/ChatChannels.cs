using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.Linq;
using AionChatServer.Modles;
using AionChatServer.Services;

namespace AionChatServer.Channels
{
	public class ChatChannels
	{
		private static readonly IList<Channel> channels;

		static ChatChannels()
		{
			channels = new List<Channel>();
			try
			{
				if (!File.Exists("worldid.xml"))
				{
					Logger.Error("Not found worldid.xml, channel data incomplete!");
					return;
				}
				Logger.Info("Load worldid.xml first time and init chat channel data", ConsoleColor.Yellow);
				foreach (XElement item in XDocument.Load("worldid.xml").Elements("world_id").Descendants("data"))
				{
					if (item.Attribute("id") != null)
					{
						string value = item.Attribute("id").Value;
						string value2 = item.Value;
						AddTradeChannel("trade_" + value2);
						AddRegionChannel(int.Parse(value), "public_" + value2);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error(ex.Message);
			}
			AddGroupChannel("partyFind_PF");
			AddJobChannel(PlayerClass.GLADIATOR, "job_Gladiator");
			AddJobChannel(PlayerClass.TEMPLAR, "job_Templar");
			AddJobChannel(PlayerClass.SORCERER, "job_Sorcerer");
			AddJobChannel(PlayerClass.SPIRIT_MASTER, "job_Spiritmaster");
			AddJobChannel(PlayerClass.CHANTER, "job_Chanter");
			AddJobChannel(PlayerClass.RANGER, "job_Ranger");
			AddJobChannel(PlayerClass.ASSASSIN, "job_Assassin");
			AddJobChannel(PlayerClass.CLERIC, "job_Cleric");
			AddJobChannel(PlayerClass.ASSASSIN, "job_Engineer");
			AddJobChannel(PlayerClass.CLERIC, "job_Gunner");
			AddJobChannel(PlayerClass.ENGINEER, "job_Engineer");
			AddJobChannel(PlayerClass.RIDER, "job_Rider");
			AddJobChannel(PlayerClass.GUNNER, "job_Gunner");
			AddJobChannel(PlayerClass.ARTIST, "job_Artist");
			AddJobChannel(PlayerClass.BARD, "job_Bard");
		}

		public static int GetChannelCount()
		{
			return channels.Count;
		}

		private static void AddChannel(Channel P_0)
		{
			channels.Add(P_0);
		}

		public static Channel GetChannelById(int P_0)
		{
			foreach (Channel channel in channels)
			{
				if (channel.ChannelId == P_0)
				{
					return channel;
				}
			}
			throw new ArgumentException("no channel provided for id " + P_0);
		}

		public static Channel GetChannelByIdentifier(byte[] P_0)
		{
			foreach (Channel channel in channels)
			{
				if (ArrayEqals(channel.IdentifierBytes, P_0))
				{
					return channel;
				}
				if (channel is JobChannel)
				{
					JobChannel jobChannel = (JobChannel)channel;
					if (ArrayEqals(jobChannel.FrenchAlias, P_0))
					{
						return jobChannel;
					}
				}
			}
			return null;
		}

		private static void AddGroupChannel(string P_0)
		{
			AddChannel(new LfgChannel(Race.ELYOS, "@\u0001" + P_0 + "\u0001" + GameServerService.GAMESERVER_ID + ".0.AION.KOR"));
			AddChannel(new LfgChannel(Race.ASMODIANS, "@\u0001" + P_0 + "\u0001" + GameServerService.GAMESERVER_ID + ".1.AION.KOR"));
		}

		private static void AddTradeChannel(string P_0)
		{
			AddChannel(new TradeChannel(Race.ELYOS, "@\u0001" + P_0 + "\u0001" + GameServerService.GAMESERVER_ID + ".0.AION.KOR"));
			AddChannel(new TradeChannel(Race.ASMODIANS, "@\u0001" + P_0 + "\u0001" + GameServerService.GAMESERVER_ID + ".1.AION.KOR"));
		}

		private static void AddRegionChannel(int P_0, string P_1)
		{
			AddChannel(new RegionChannel(P_0, Race.ELYOS, "@\u0001" + P_1 + "\u0001" + GameServerService.GAMESERVER_ID + ".0.AION.KOR"));
			AddChannel(new RegionChannel(P_0, Race.ASMODIANS, "@\u0001" + P_1 + "\u0001" + GameServerService.GAMESERVER_ID + ".1.AION.KOR"));
		}

		private static void AddJobChannel(PlayerClass P_0, string P_1)
		{
			AddChannel(new JobChannel(P_0, Race.ELYOS, "@\u0001" + P_1 + "\u0001" + GameServerService.GAMESERVER_ID + ".0.AION.KOR"));
			AddChannel(new JobChannel(P_0, Race.ASMODIANS, "@\u0001" + P_1 + "\u0001" + GameServerService.GAMESERVER_ID + ".1.AION.KOR"));
		}

		public static bool ArrayEqals<T>(T[] P_0, T[] P_1)
		{
			if (P_0 == P_1)
			{
				return true;
			}
			if (P_0 == null || P_1 == null)
			{
				return false;
			}
			if (P_0.Length != P_0.Length)
			{
				return false;
			}
			Type @interface = typeof(T).GetInterface("IEquatable`1");
			if (@interface != null)
			{
				MethodInfo method = @interface.GetMethod("Equals", BindingFlags.Instance | BindingFlags.Public);
				for (int i = 0; i < P_0.Length; i++)
				{
					if (!(bool)method.Invoke(P_0[i], new object[1] { P_1[i] }))
					{
						return false;
					}
				}
				return true;
			}
			Type interface2 = typeof(T).GetInterface("IComparable`1");
			if (interface2 != null)
			{
				MethodInfo method2 = interface2.GetMethod("CompareTo", BindingFlags.Instance | BindingFlags.Public);
				for (int j = 0; j < P_0.Length; j++)
				{
					if (!(bool)method2.Invoke(P_0[j], new object[1] { P_1[j] }))
					{
						return false;
					}
				}
				return true;
			}
			for (int k = 0; k < P_0.Length; k++)
			{
				if (!P_0[k].Equals(P_1[k]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
