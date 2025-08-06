using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace Hsfynet
{
	public class HServer
	{
		[CompilerGenerated]
		private NetEvent? RecvData;

		public TcpListener Listener { get; private set; }

		public int Port { get; set; }

		public bool IsRunning { get; set; }

		public ConcurrentDictionary<int, Connection> ConnectionMap { get; set; }

		public virtual event NetEvent? ClientConn;

		public virtual event NetEvent? ClientClose;

		public virtual event NetEvent? HaveError;

		public HServer(int P_0)
		{
			Port = P_0;
			ConnectionMap = new ConcurrentDictionary<int, Connection>();
			Listener = new TcpListener(IPAddress.Any, Port);
		}

		public void Start()
		{
			if (IsRunning)
			{
				return;
			}
			IsRunning = true;
			try
			{
				Listener.Start();
				Listener.BeginAcceptTcpClient(HandleTcpAccepted, null);
			}
			catch (Exception ex)
			{
				this.HaveError?.Invoke(this, new NetEventArgs(ex));
			}
		}

		private void HandleTcpAccepted(IAsyncResult P_0)
		{
			if (!IsRunning)
			{
				return;
			}
			try
			{
				TcpClient tcpClient = Listener.EndAcceptTcpClient(P_0);
				this.ClientConn?.Invoke(this, new NetEventArgs(tcpClient));
			}
			catch (Exception ex)
			{
				this.HaveError?.Invoke(this, new NetEventArgs(ex));
			}
			finally
			{
				Listener.BeginAcceptTcpClient(HandleTcpAccepted, null);
			}
		}

		public void BeginDataReceived(Connection P_0)
		{
			Connection con = P_0;
			try
			{
				ConnectionMap.AddOrUpdate(con.GetHashCode(), con, delegate(int P_0, Connection P_1)
				{
					P_1 = con;
					return P_1;
				});
				con.Client.GetStream().BeginRead(con.Data, 0, con.Data.Length, HandleDataReceived, con);
			}
			catch (Exception ex)
			{
				this.HaveError?.Invoke(this, new NetEventArgs(ex));
			}
		}

		private void HandleDataReceived(IAsyncResult P_0)
		{
			if (!IsRunning)
			{
				return;
			}
			Connection connection = (Connection)P_0.AsyncState;
			try
			{
				int num = connection.Client.GetStream().EndRead(P_0);
				if (num <= 0)
				{
					if (ConnectionMap.TryRemove(connection.GetHashCode(), out Connection connection2))
					{
						connection2.Close();
					}
					return;
				}
				if (RecvData != null)
				{
					byte[] array = new byte[num];
					Buffer.BlockCopy(connection.Data, 0, array, 0, num);
					RecvData(this, new NetEventArgs(array));
				}
				connection.ParseData(num);
			}
			catch
			{
			}
			finally
			{
				try
				{
					if (connection != null && connection.Client != null)
					{
						connection.Client.GetStream().BeginRead(connection.Data, 0, connection.Data.Length, HandleDataReceived, connection);
					}
				}
				catch
				{
				}
			}
		}
	}
}
