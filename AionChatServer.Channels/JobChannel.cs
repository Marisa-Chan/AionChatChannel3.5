using System.Text;
using AionChatServer.Modles;
using AionChatServer.Services;

namespace AionChatServer.Channels
{
	public class JobChannel : RaceChannel
	{
		private PlayerClass playerClass;

		private string frenchAlias;

		public virtual byte[] FrenchAlias => Encoding.Unicode.GetBytes(frenchAlias);

		public JobChannel(PlayerClass P_0, Race P_1, string P_2)
			: base(ChannelType.JOB, P_1, P_2)
		{
			playerClass = P_0;
			frenchAlias = "@\u0001job_";
			switch (GameServerService.SERVER_COUNTRY_CODE)
			{
			case 5:
				switch (playerClass)
				{
				case PlayerClass.ASSASSIN:
					frenchAlias += "杀星";
					break;
				case PlayerClass.CHANTER:
					frenchAlias += "护法星";
					break;
				case PlayerClass.CLERIC:
					frenchAlias += "治愈星";
					break;
				case PlayerClass.GLADIATOR:
					frenchAlias += "剑星";
					break;
				case PlayerClass.RANGER:
					frenchAlias += "弓星";
					break;
				case PlayerClass.SORCERER:
					frenchAlias += "魔道星";
					break;
				case PlayerClass.SPIRIT_MASTER:
					frenchAlias += "精灵星";
					break;
				case PlayerClass.TEMPLAR:
					frenchAlias += "守护星";
					break;
				case PlayerClass.RIDER:
					frenchAlias += "机甲星";
					break;
				case PlayerClass.GUNNER:
					frenchAlias += "枪炮星";
					break;
				case PlayerClass.BARD:
					frenchAlias += "吟游星";
					break;
				}
				break;
			case 6:
				switch (playerClass)
				{
				case PlayerClass.ASSASSIN:
					frenchAlias += "殺星";
					break;
				case PlayerClass.CHANTER:
					frenchAlias += "護法星";
					break;
				case PlayerClass.CLERIC:
					frenchAlias += "治癒星";
					break;
				case PlayerClass.GLADIATOR:
					frenchAlias += "劍星";
					break;
				case PlayerClass.RANGER:
					frenchAlias += "弓星";
					break;
				case PlayerClass.SORCERER:
					frenchAlias += "魔道星";
					break;
				case PlayerClass.SPIRIT_MASTER:
					frenchAlias += "精靈星";
					break;
				case PlayerClass.TEMPLAR:
					frenchAlias += "守護星";
					break;
				case PlayerClass.RIDER:
					frenchAlias += "not find";
					break;
				case PlayerClass.GUNNER:
					frenchAlias += "not find";
					break;
				case PlayerClass.BARD:
					frenchAlias += "not find";
					break;
				}
				break;
			default:
				switch (playerClass)
				{
				case PlayerClass.ASSASSIN:
					frenchAlias += "Assassin";
					break;
				case PlayerClass.CHANTER:
					frenchAlias += "Chanter";
					break;
				case PlayerClass.CLERIC:
					frenchAlias += "Clerc";
					break;
				case PlayerClass.GLADIATOR:
					frenchAlias += "Gladiator";
					break;
				case PlayerClass.RANGER:
					frenchAlias += "Ranger";
					break;
				case PlayerClass.SORCERER:
					frenchAlias += "Sorcerer";
					break;
				case PlayerClass.SPIRIT_MASTER:
					frenchAlias += "Spiritmaster";
					break;
				case PlayerClass.TEMPLAR:
					frenchAlias += "Templar";
					break;
				case PlayerClass.RIDER:
					frenchAlias += "Rider";
					break;
				case PlayerClass.GUNNER:
					frenchAlias += "Gunner";
					break;
				case PlayerClass.BARD:
					frenchAlias += "Bard";
					break;
				}
				break;
			}
			frenchAlias += "\u0001";
			frenchAlias += GameServerService.GAMESERVER_ID;
			frenchAlias += ".";
			if (P_1 == Race.ASMODIANS)
			{
				frenchAlias += "1";
			}
			else
			{
				frenchAlias += "0";
			}
			frenchAlias += ".AION.KOR";
		}
	}
}
