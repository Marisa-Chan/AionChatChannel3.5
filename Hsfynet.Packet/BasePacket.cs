using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Hsfynet.Packet
{
	public class BasePacket : MemoryStream, ICloneable
	{
		[CompilerGenerated]
		private PacketType _003CType_003Ek__BackingField = PacketType.SERVER;

		public Connection? Connection { get; set; }

		public int Opcode { get; set; }

		public PacketType Type
		{
			[CompilerGenerated]
			set
			{
				_003CType_003Ek__BackingField = value;
			}
		}

		public BasePacket(PacketType P_0)
		{
			Type = P_0;
		}

		public object Clone()
		{
			return MemberwiseClone();
		}
	}
}
