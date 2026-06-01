using System;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Sockets
{
	// Token: 0x020007BA RID: 1978
	public class TcpClient : IDisposable
	{
		// Token: 0x06003ED5 RID: 16085 RVA: 0x000D6BB4 File Offset: 0x000D4DB4
		public TcpClient(IPEndPoint localEP)
		{
			bool on = Logging.On;
			if (localEP == null)
			{
				throw new ArgumentNullException("localEP");
			}
			this.m_Family = localEP.AddressFamily;
			this.initialize();
			this.Client.Bind(localEP);
			bool on2 = Logging.On;
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x000D6C06 File Offset: 0x000D4E06
		public TcpClient()
			: this(AddressFamily.InterNetwork)
		{
			bool on = Logging.On;
			bool on2 = Logging.On;
		}

		// Token: 0x06003ED7 RID: 16087 RVA: 0x000D6C1C File Offset: 0x000D4E1C
		public TcpClient(AddressFamily family)
		{
			bool on = Logging.On;
			if (family != AddressFamily.InterNetwork && family != AddressFamily.InterNetworkV6)
			{
				throw new ArgumentException(SR.GetString("'{0}' Client can only accept InterNetwork or InterNetworkV6 addresses.", new object[] { "TCP" }), "family");
			}
			this.m_Family = family;
			this.initialize();
			bool on2 = Logging.On;
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x000D6C7C File Offset: 0x000D4E7C
		public TcpClient(string hostname, int port)
		{
			bool on = Logging.On;
			if (hostname == null)
			{
				throw new ArgumentNullException("hostname");
			}
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			try
			{
				this.Connect(hostname, port);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (this.m_ClientSocket != null)
				{
					this.m_ClientSocket.Close();
				}
				throw ex;
			}
			bool on2 = Logging.On;
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x000D6D10 File Offset: 0x000D4F10
		internal TcpClient(Socket acceptedSocket)
		{
			bool on = Logging.On;
			this.Client = acceptedSocket;
			this.m_Active = true;
			bool on2 = Logging.On;
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003EDA RID: 16090 RVA: 0x000D6D39 File Offset: 0x000D4F39
		// (set) Token: 0x06003EDB RID: 16091 RVA: 0x000D6D41 File Offset: 0x000D4F41
		public Socket Client
		{
			get
			{
				return this.m_ClientSocket;
			}
			set
			{
				this.m_ClientSocket = value;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x000D6D4A File Offset: 0x000D4F4A
		// (set) Token: 0x06003EDD RID: 16093 RVA: 0x000D6D52 File Offset: 0x000D4F52
		protected bool Active
		{
			get
			{
				return this.m_Active;
			}
			set
			{
				this.m_Active = value;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x000D6D5B File Offset: 0x000D4F5B
		public int Available
		{
			get
			{
				return this.m_ClientSocket.Available;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06003EDF RID: 16095 RVA: 0x000D6D68 File Offset: 0x000D4F68
		public bool Connected
		{
			get
			{
				return this.m_ClientSocket.Connected;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x000D6D75 File Offset: 0x000D4F75
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x000D6D82 File Offset: 0x000D4F82
		public bool ExclusiveAddressUse
		{
			get
			{
				return this.m_ClientSocket.ExclusiveAddressUse;
			}
			set
			{
				this.m_ClientSocket.ExclusiveAddressUse = value;
			}
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x000D6D90 File Offset: 0x000D4F90
		public void Connect(string hostname, int port)
		{
			bool on = Logging.On;
			if (this.m_CleanedUp)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (hostname == null)
			{
				throw new ArgumentNullException("hostname");
			}
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			if (this.m_Active)
			{
				throw new SocketException(SocketError.IsConnected);
			}
			IPAddress[] hostAddresses = Dns.GetHostAddresses(hostname);
			Exception ex = null;
			Socket socket = null;
			Socket socket2 = null;
			try
			{
				if (this.m_ClientSocket == null)
				{
					if (Socket.OSSupportsIPv4)
					{
						socket2 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
					}
					if (Socket.OSSupportsIPv6)
					{
						socket = new Socket(AddressFamily.InterNetworkV6, SocketType.Stream, ProtocolType.Tcp);
					}
				}
				foreach (IPAddress ipaddress in hostAddresses)
				{
					try
					{
						if (this.m_ClientSocket == null)
						{
							if (ipaddress.AddressFamily == AddressFamily.InterNetwork && socket2 != null)
							{
								socket2.Connect(ipaddress, port);
								this.m_ClientSocket = socket2;
								if (socket != null)
								{
									socket.Close();
								}
							}
							else if (socket != null)
							{
								socket.Connect(ipaddress, port);
								this.m_ClientSocket = socket;
								if (socket2 != null)
								{
									socket2.Close();
								}
							}
							this.m_Family = ipaddress.AddressFamily;
							this.m_Active = true;
							break;
						}
						if (ipaddress.AddressFamily == this.m_Family)
						{
							this.Connect(new IPEndPoint(ipaddress, port));
							this.m_Active = true;
							break;
						}
					}
					catch (Exception ex2)
					{
						if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
						{
							throw;
						}
						ex = ex2;
					}
				}
			}
			catch (Exception ex3)
			{
				if (ex3 is ThreadAbortException || ex3 is StackOverflowException || ex3 is OutOfMemoryException)
				{
					throw;
				}
				ex = ex3;
			}
			finally
			{
				if (!this.m_Active)
				{
					if (socket != null)
					{
						socket.Close();
					}
					if (socket2 != null)
					{
						socket2.Close();
					}
					if (ex != null)
					{
						throw ex;
					}
					throw new SocketException(SocketError.NotConnected);
				}
			}
			bool on2 = Logging.On;
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x000D6F9C File Offset: 0x000D519C
		public void Connect(IPAddress address, int port)
		{
			bool on = Logging.On;
			if (this.m_CleanedUp)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			IPEndPoint ipendPoint = new IPEndPoint(address, port);
			this.Connect(ipendPoint);
			bool on2 = Logging.On;
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x000D7000 File Offset: 0x000D5200
		public void Connect(IPEndPoint remoteEP)
		{
			bool on = Logging.On;
			if (this.m_CleanedUp)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (remoteEP == null)
			{
				throw new ArgumentNullException("remoteEP");
			}
			this.Client.Connect(remoteEP);
			this.m_Active = true;
			bool on2 = Logging.On;
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x000D7053 File Offset: 0x000D5253
		public void Connect(IPAddress[] ipAddresses, int port)
		{
			bool on = Logging.On;
			this.Client.Connect(ipAddresses, port);
			this.m_Active = true;
			bool on2 = Logging.On;
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x000D7075 File Offset: 0x000D5275
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public IAsyncResult BeginConnect(string host, int port, AsyncCallback requestCallback, object state)
		{
			bool on = Logging.On;
			IAsyncResult asyncResult = this.Client.BeginConnect(host, port, requestCallback, state);
			bool on2 = Logging.On;
			return asyncResult;
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x000D7093 File Offset: 0x000D5293
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public IAsyncResult BeginConnect(IPAddress address, int port, AsyncCallback requestCallback, object state)
		{
			bool on = Logging.On;
			IAsyncResult asyncResult = this.Client.BeginConnect(address, port, requestCallback, state);
			bool on2 = Logging.On;
			return asyncResult;
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x000D70B1 File Offset: 0x000D52B1
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public IAsyncResult BeginConnect(IPAddress[] addresses, int port, AsyncCallback requestCallback, object state)
		{
			bool on = Logging.On;
			IAsyncResult asyncResult = this.Client.BeginConnect(addresses, port, requestCallback, state);
			bool on2 = Logging.On;
			return asyncResult;
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x000D70CF File Offset: 0x000D52CF
		public void EndConnect(IAsyncResult asyncResult)
		{
			bool on = Logging.On;
			this.Client.EndConnect(asyncResult);
			this.m_Active = true;
			bool on2 = Logging.On;
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x000D70F0 File Offset: 0x000D52F0
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task ConnectAsync(IPAddress address, int port)
		{
			return Task.Factory.FromAsync<IPAddress, int>(new Func<IPAddress, int, AsyncCallback, object, IAsyncResult>(this.BeginConnect), new Action<IAsyncResult>(this.EndConnect), address, port, null);
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x000D7117 File Offset: 0x000D5317
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task ConnectAsync(string host, int port)
		{
			return Task.Factory.FromAsync<string, int>(new Func<string, int, AsyncCallback, object, IAsyncResult>(this.BeginConnect), new Action<IAsyncResult>(this.EndConnect), host, port, null);
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x000D713E File Offset: 0x000D533E
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task ConnectAsync(IPAddress[] addresses, int port)
		{
			return Task.Factory.FromAsync<IPAddress[], int>(new Func<IPAddress[], int, AsyncCallback, object, IAsyncResult>(this.BeginConnect), new Action<IAsyncResult>(this.EndConnect), addresses, port, null);
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x000D7168 File Offset: 0x000D5368
		public NetworkStream GetStream()
		{
			bool on = Logging.On;
			if (this.m_CleanedUp)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (!this.Client.Connected)
			{
				throw new InvalidOperationException(SR.GetString("The operation is not allowed on non-connected sockets."));
			}
			if (this.m_DataStream == null)
			{
				this.m_DataStream = new NetworkStream(this.Client, true);
			}
			bool on2 = Logging.On;
			return this.m_DataStream;
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x000D71D7 File Offset: 0x000D53D7
		public void Close()
		{
			bool on = Logging.On;
			((IDisposable)this).Dispose();
			bool on2 = Logging.On;
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x000D71EC File Offset: 0x000D53EC
		protected virtual void Dispose(bool disposing)
		{
			bool on = Logging.On;
			if (this.m_CleanedUp)
			{
				bool on2 = Logging.On;
				return;
			}
			if (disposing)
			{
				IDisposable dataStream = this.m_DataStream;
				if (dataStream != null)
				{
					dataStream.Dispose();
				}
				else
				{
					Socket client = this.Client;
					if (client != null)
					{
						try
						{
							client.InternalShutdown(SocketShutdown.Both);
						}
						finally
						{
							client.Close();
							this.Client = null;
						}
					}
				}
				GC.SuppressFinalize(this);
			}
			this.m_CleanedUp = true;
			bool on3 = Logging.On;
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x000D7268 File Offset: 0x000D5468
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x000D7274 File Offset: 0x000D5474
		~TcpClient()
		{
			this.Dispose(false);
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x000D72A4 File Offset: 0x000D54A4
		// (set) Token: 0x06003EF3 RID: 16115 RVA: 0x000D72B6 File Offset: 0x000D54B6
		public int ReceiveBufferSize
		{
			get
			{
				return this.numericOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer);
			}
			set
			{
				this.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, value);
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x000D72CE File Offset: 0x000D54CE
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x000D72E0 File Offset: 0x000D54E0
		public int SendBufferSize
		{
			get
			{
				return this.numericOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer);
			}
			set
			{
				this.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, value);
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x000D72F8 File Offset: 0x000D54F8
		// (set) Token: 0x06003EF7 RID: 16119 RVA: 0x000D730A File Offset: 0x000D550A
		public int ReceiveTimeout
		{
			get
			{
				return this.numericOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout);
			}
			set
			{
				this.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, value);
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x000D7322 File Offset: 0x000D5522
		// (set) Token: 0x06003EF9 RID: 16121 RVA: 0x000D7334 File Offset: 0x000D5534
		public int SendTimeout
		{
			get
			{
				return this.numericOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout);
			}
			set
			{
				this.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, value);
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x000D734C File Offset: 0x000D554C
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x000D7368 File Offset: 0x000D5568
		public LingerOption LingerState
		{
			get
			{
				return (LingerOption)this.Client.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger);
			}
			set
			{
				this.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger, value);
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x000D7380 File Offset: 0x000D5580
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x000D738F File Offset: 0x000D558F
		public bool NoDelay
		{
			get
			{
				return this.numericOption(SocketOptionLevel.Tcp, SocketOptionName.Debug) != 0;
			}
			set
			{
				this.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, value ? 1 : 0);
			}
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x000D73A5 File Offset: 0x000D55A5
		private void initialize()
		{
			this.Client = new Socket(this.m_Family, SocketType.Stream, ProtocolType.Tcp);
			this.m_Active = false;
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x000D73C1 File Offset: 0x000D55C1
		private int numericOption(SocketOptionLevel optionLevel, SocketOptionName optionName)
		{
			return (int)this.Client.GetSocketOption(optionLevel, optionName);
		}

		// Token: 0x040025B6 RID: 9654
		private Socket m_ClientSocket;

		// Token: 0x040025B7 RID: 9655
		private bool m_Active;

		// Token: 0x040025B8 RID: 9656
		private NetworkStream m_DataStream;

		// Token: 0x040025B9 RID: 9657
		private AddressFamily m_Family = AddressFamily.InterNetwork;

		// Token: 0x040025BA RID: 9658
		private bool m_CleanedUp;
	}
}
