using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Hsfynet.Packet;

namespace Hsfynet
{
	public abstract class Connection
	{
		private ConcurrentQueue<AbstractServerPacket> SendMsgQueue { get; set; }

		public TcpClient Client { get; set; }

		public byte[] Data { get; set; }

		public MemoryStream Memory { get; set; }

		public int HeaderLength { get; } = 3;


		private bool InSendingPacket { get; set; }

		private string IP { get; set; }

		private int Port { get; set; }

		public Connection(TcpClient P_0)
		{
			Client = P_0;
			Data = new byte[8192];
			Memory = new MemoryStream();
			SendMsgQueue = new ConcurrentQueue<AbstractServerPacket>();
			IPEndPoint iPEndPoint = (IPEndPoint)P_0.Client.RemoteEndPoint;
			IP = iPEndPoint.Address.ToString();
			Port = iPEndPoint.Port;
		}

		internal void ParseData(int P_0)
		{
			long position = Memory.Position;
			Memory.Seek(0L, SeekOrigin.End);
			Memory.Write(Data, 0, P_0);
			Memory.Position = position;
			ParsePacket();
		}

		public virtual void ParsePacket()
		{
			if (LeftSize() < HeaderLength)
			{
				return;
			}
			lock (Memory)
			{
				int num = ReadH();
				Memory.Position -= 2L;
				while (num > 0 && num <= LeftSize())
				{
					Memory.Position += 2L;
					int num2 = ReadC();
					byte[] array = ReadBytes(num - 3);
					AbstractClientPacket packet = GetPacket(num2);
					if (packet == null)
					{
						Log($"Unknown data packet received [{IP}:{Port}]>> Opcode:{num2}, Data:{BitConverter.ToString(array).Replace("-", " ")}", LoggerType.PACKET);
					}
					else
					{
						Log($"Receive [{IP}:{Port}]>>{packet.GetType().Name}, Opcode:{num2}, Data:{BitConverter.ToString(array).Replace("-", " ")}", LoggerType.PACKET);
						packet.Write(array);
						packet.Position = 0L;
						packet.Connection = this;
						try
						{
							packet.ProcessData();
						}
						catch (Exception ex)
						{
							Log(ex.Message, LoggerType.ERROR);
						}
						packet.Close();
					}
					if (LeftSize() >= 2)
					{
						num = ReadH();
						Memory.Position -= 2L;
					}
					else
					{
						num = 0;
					}
				}
				int num3 = LeftSize();
				if (num3 > 0)
				{
					byte[] array2 = ReadBytes(num3);
					Memory.Seek(0L, SeekOrigin.Begin);
					Memory.Write(array2, 0, num3);
					Memory.SetLength(num3);
				}
				else
				{
					Memory.SetLength(0L);
				}
				Memory.Position = 0L;
			}
		}

		public void SendPacket(AbstractServerPacket P_0)
		{
			SendMsgQueue.Enqueue(P_0);
			if (!InSendingPacket)
			{
				StartSendPacket();
			}
		}

		private void StartSendPacket()
		{
			InSendingPacket = true;
			while (!SendMsgQueue.IsEmpty)
			{
				if (SendMsgQueue.TryDequeue(out AbstractServerPacket abstractServerPacket))
				{
					BeginWrite(abstractServerPacket);
				}
			}
			InSendingPacket = false;
		}

		public void BeginWrite(AbstractServerPacket P_0)
		{
			if (P_0 == null)
			{
				return;
			}
			int serverPacketOpcode = GetServerPacketOpcode(P_0.GetType());
			if (serverPacketOpcode == 16777215)
			{
				Log("Packet id not defined " + P_0.GetType().Name, LoggerType.PACKET);
				return;
			}
			P_0.Opcode = serverPacketOpcode;
			try
			{
				int num = P_0.ProcessData(this);
				Client.GetStream().BeginWrite(P_0.ToArray(), 0, num, EndWrite, P_0);
			}
			catch (Exception ex)
			{
				Log("Failed to send SM packet:" + ex.Message, LoggerType.ERROR);
			}
		}

		private void EndWrite(IAsyncResult P_0)
		{
			if (Client == null || !Client.Connected)
			{
				return;
			}
			Client.GetStream().EndWrite(P_0);
			using AbstractServerPacket abstractServerPacket = (AbstractServerPacket)P_0.AsyncState;
			Log($"发送[{IP}:{Port}]>>{abstractServerPacket.GetType().Name}, Opcode:{abstractServerPacket.Opcode}, Data:{BitConverter.ToString(abstractServerPacket.ToArray()).Replace("-", " ")}", LoggerType.PACKET);
			if (abstractServerPacket.CloseAfterSend)
			{
				Close();
			}
		}

		public abstract AbstractClientPacket? GetPacket(int P_0);

		public abstract int GetServerPacketOpcode(Type P_0);

		public abstract void Log(string P_0, LoggerType P_1);

		protected byte[] ReadBytes(int P_0)
		{
			byte[] array = new byte[P_0];
			Memory.Read(array, 0, P_0);
			return array;
		}

		protected int ReadC()
		{
			return Memory.ReadByte();
		}

		protected short ReadH()
		{
			return BitConverter.ToInt16(ReadBytes(2), 0);
		}

		protected int LeftSize()
		{
			return (int)(Memory.Length - Memory.Position);
		}

		public void Close()
		{
			try
			{
				Client?.Close();
				Memory.Close();
				SendMsgQueue.Clear();
			}
			catch
			{
			}
		}

		public override string? ToString()
		{
			return Client?.Client?.RemoteEndPoint?.ToString();
		}
	}
}
