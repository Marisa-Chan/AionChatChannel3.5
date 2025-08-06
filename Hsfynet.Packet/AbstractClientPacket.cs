using System;

namespace Hsfynet.Packet
{
	public abstract class AbstractClientPacket : BasePacket
	{
		protected AbstractClientPacket()
			: base(PacketType.CLIENT)
		{
		}

		protected byte[] ReadB(int P_0)
		{
			byte[] array = new byte[P_0];
			Read(array, 0, P_0);
			return array;
		}

		protected byte ReadC()
		{
			return ReadB(1)[0];
		}

		protected int ReadD()
		{
			return BitConverter.ToInt32(ReadB(4), 0);
		}

		protected short ReadH()
		{
			return BitConverter.ToInt16(ReadB(2), 0);
		}

		protected long ReadQ()
		{
			return BitConverter.ToInt64(ReadB(8), 0);
		}

		protected abstract void ReadImpl();

		public void ProcessData()
		{
			ReadImpl();
		}
	}
}
