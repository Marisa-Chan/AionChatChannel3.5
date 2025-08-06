using System;

namespace Hsfynet.Packet
{
	public abstract class AbstractServerPacket : BasePacket
	{
		public bool CloseAfterSend { get; }

		public AbstractServerPacket()
			: base(PacketType.SERVER)
		{
		}

		protected void WriteC(int P_0)
		{
			WriteByte((byte)P_0);
		}

		protected void WriteB(byte[] P_0)
		{
			Write(P_0, 0, P_0.Length);
		}

		protected void WriteD(int P_0)
		{
			WriteB(BitConverter.GetBytes(P_0));
		}

		protected void WriteH(int P_0)
		{
			WriteB(BitConverter.GetBytes((short)P_0));
		}

		public int ProcessData(Connection P_0)
		{
			base.Connection = P_0;
			Position = 0L;
			return WriteData(P_0);
		}

		public int WriteData(Connection P_0)
		{
			WriteH(0);
			WriteC(base.Opcode);
			WriteImpl(P_0);
			int num = (int)Position;
			Position = 0L;
			WriteH(num);
			Write(ToArray(), 2, num - 2);
			return num;
		}

		protected abstract void WriteImpl(Connection P_0);
	}
}
