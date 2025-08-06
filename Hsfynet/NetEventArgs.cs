using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace Hsfynet
{
	public class NetEventArgs : EventArgs
	{
		[CompilerGenerated]
		private byte[]? _003CData_003Ek__BackingField;

		public TcpClient? TcpClient { get; set; }

		public Exception? Exception { get; set; }

		public byte[]? Data
		{
			[CompilerGenerated]
			set
			{
				_003CData_003Ek__BackingField = value;
			}
		}

		public NetEventArgs(TcpClient P_0)
		{
			TcpClient = P_0 ?? throw new ArgumentNullException("客户端TcpClient为空");
		}

		public NetEventArgs(Exception P_0)
		{
			Exception = P_0;
		}

		public NetEventArgs(byte[] P_0)
		{
			Data = P_0;
		}
	}
}
