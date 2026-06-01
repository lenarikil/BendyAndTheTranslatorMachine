using System;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Net.Sockets
{
	// Token: 0x020007BB RID: 1979
	public class TcpListener
	{
		// Token: 0x06003F00 RID: 16128 RVA: 0x000D73D8 File Offset: 0x000D55D8
		public TcpListener(IPEndPoint localEP)
		{
			bool on = Logging.On;
			if (localEP == null)
			{
				throw new ArgumentNullException("localEP");
			}
			this.m_ServerSocketEP = localEP;
			this.m_ServerSocket = new Socket(this.m_ServerSocketEP.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			bool on2 = Logging.On;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x000D7424 File Offset: 0x000D5624
		public TcpListener(IPAddress localaddr, int port)
		{
			bool on = Logging.On;
			if (localaddr == null)
			{
				throw new ArgumentNullException("localaddr");
			}
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			this.m_ServerSocketEP = new IPEndPoint(localaddr, port);
			this.m_ServerSocket = new Socket(this.m_ServerSocketEP.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			bool on2 = Logging.On;
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x000D748C File Offset: 0x000D568C
		[Obsolete("This method has been deprecated. Please use TcpListener(IPAddress localaddr, int port) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public TcpListener(int port)
		{
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			this.m_ServerSocketEP = new IPEndPoint(IPAddress.Any, port);
			this.m_ServerSocket = new Socket(this.m_ServerSocketEP.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x000D74DB File Offset: 0x000D56DB
		public static TcpListener Create(int port)
		{
			bool on = Logging.On;
			if (!ValidationHelper.ValidateTcpPort(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			TcpListener tcpListener = new TcpListener(IPAddress.IPv6Any, port);
			tcpListener.Server.DualMode = true;
			bool on2 = Logging.On;
			return tcpListener;
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06003F04 RID: 16132 RVA: 0x000D7513 File Offset: 0x000D5713
		public Socket Server
		{
			get
			{
				return this.m_ServerSocket;
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x000D751B File Offset: 0x000D571B
		protected bool Active
		{
			get
			{
				return this.m_Active;
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x000D7523 File Offset: 0x000D5723
		public EndPoint LocalEndpoint
		{
			get
			{
				if (!this.m_Active)
				{
					return this.m_ServerSocketEP;
				}
				return this.m_ServerSocket.LocalEndPoint;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06003F07 RID: 16135 RVA: 0x000D753F File Offset: 0x000D573F
		// (set) Token: 0x06003F08 RID: 16136 RVA: 0x000D754C File Offset: 0x000D574C
		public bool ExclusiveAddressUse
		{
			get
			{
				return this.m_ServerSocket.ExclusiveAddressUse;
			}
			set
			{
				if (this.m_Active)
				{
					throw new InvalidOperationException(SR.GetString("The TcpListener must not be listening before performing this operation."));
				}
				this.m_ServerSocket.ExclusiveAddressUse = value;
				this.m_ExclusiveAddressUse = value;
			}
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x000D7579 File Offset: 0x000D5779
		public void AllowNatTraversal(bool allowed)
		{
			if (this.m_Active)
			{
				throw new InvalidOperationException(SR.GetString("The TcpListener must not be listening before performing this operation."));
			}
			if (allowed)
			{
				this.m_ServerSocket.SetIPProtectionLevel(IPProtectionLevel.Unrestricted);
				return;
			}
			this.m_ServerSocket.SetIPProtectionLevel(IPProtectionLevel.EdgeRestricted);
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x000D75B1 File Offset: 0x000D57B1
		public void Start()
		{
			this.Start(int.MaxValue);
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x000D75C0 File Offset: 0x000D57C0
		public void Start(int backlog)
		{
			if (backlog > 2147483647 || backlog < 0)
			{
				throw new ArgumentOutOfRangeException("backlog");
			}
			bool on = Logging.On;
			if (this.m_ServerSocket == null)
			{
				throw new InvalidOperationException(SR.GetString("The socket handle is not valid."));
			}
			if (this.m_Active)
			{
				bool on2 = Logging.On;
				return;
			}
			this.m_ServerSocket.Bind(this.m_ServerSocketEP);
			try
			{
				this.m_ServerSocket.Listen(backlog);
			}
			catch (SocketException)
			{
				this.Stop();
				throw;
			}
			this.m_Active = true;
			bool on3 = Logging.On;
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x000D7658 File Offset: 0x000D5858
		public void Stop()
		{
			bool on = Logging.On;
			if (this.m_ServerSocket != null)
			{
				this.m_ServerSocket.Close();
				this.m_ServerSocket = null;
			}
			this.m_Active = false;
			this.m_ServerSocket = new Socket(this.m_ServerSocketEP.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			if (this.m_ExclusiveAddressUse)
			{
				this.m_ServerSocket.ExclusiveAddressUse = true;
			}
			bool on2 = Logging.On;
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x000D76BE File Offset: 0x000D58BE
		public bool Pending()
		{
			if (!this.m_Active)
			{
				throw new InvalidOperationException(SR.GetString("Not listening. You must call the Start() method before calling this method."));
			}
			return this.m_ServerSocket.Poll(0, SelectMode.SelectRead);
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x000D76E5 File Offset: 0x000D58E5
		public Socket AcceptSocket()
		{
			bool on = Logging.On;
			if (!this.m_Active)
			{
				throw new InvalidOperationException(SR.GetString("Not listening. You must call the Start() method before calling this method."));
			}
			Socket socket = this.m_ServerSocket.Accept();
			bool on2 = Logging.On;
			return socket;
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x000D7716 File Offset: 0x000D5916
		public TcpClient AcceptTcpClient()
		{
			bool on = Logging.On;
			if (!this.m_Active)
			{
				throw new InvalidOperationException(SR.GetString("Not listening. You must call the Start() method before calling this method."));
			}
			TcpClient tcpClient = new TcpClient(this.m_ServerSocket.Accept());
			bool on2 = Logging.On;
			return tcpClient;
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x000D774C File Offset: 0x000D594C
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public IAsyncResult BeginAcceptSocket(AsyncCallback callback, object state)
		{
			bool on = Logging.On;
			if (!this.m_Active)
			{
				throw new InvalidOperationException(SR.GetString("Not listening. You must call the Start() method before calling this method."));
			}
			IAsyncResult asyncResult = this.m_ServerSocket.BeginAccept(callback, state);
			bool on2 = Logging.On;
			return asyncResult;
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x000D7780 File Offset: 0x000D5980
		public Socket EndAcceptSocket(IAsyncResult asyncResult)
		{
			bool on = Logging.On;
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			SocketAsyncResult socketAsyncResult = asyncResult as SocketAsyncResult;
			object obj = ((socketAsyncResult == null) ? null : socketAsyncResult.socket);
			if (obj == null)
			{
				throw new ArgumentException(SR.GetString("The IAsyncResult object was not returned from the corresponding asynchronous method on this class."), "asyncResult");
			}
			Socket socket = obj.EndAccept(asyncResult);
			bool on2 = Logging.On;
			return socket;
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x000D774C File Offset: 0x000D594C
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public IAsyncResult BeginAcceptTcpClient(AsyncCallback callback, object state)
		{
			bool on = Logging.On;
			if (!this.m_Active)
			{
				throw new InvalidOperationException(SR.GetString("Not listening. You must call the Start() method before calling this method."));
			}
			IAsyncResult asyncResult = this.m_ServerSocket.BeginAccept(callback, state);
			bool on2 = Logging.On;
			return asyncResult;
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x000D77D8 File Offset: 0x000D59D8
		public TcpClient EndAcceptTcpClient(IAsyncResult asyncResult)
		{
			bool on = Logging.On;
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			SocketAsyncResult socketAsyncResult = asyncResult as SocketAsyncResult;
			object obj = ((socketAsyncResult == null) ? null : socketAsyncResult.socket);
			if (obj == null)
			{
				throw new ArgumentException(SR.GetString("The IAsyncResult object was not returned from the corresponding asynchronous method on this class."), "asyncResult");
			}
			Socket socket = obj.EndAccept(asyncResult);
			bool on2 = Logging.On;
			return new TcpClient(socket);
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x000D7835 File Offset: 0x000D5A35
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task<Socket> AcceptSocketAsync()
		{
			return Task<Socket>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginAcceptSocket), new Func<IAsyncResult, Socket>(this.EndAcceptSocket), null);
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x000D785A File Offset: 0x000D5A5A
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task<TcpClient> AcceptTcpClientAsync()
		{
			return Task<TcpClient>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginAcceptTcpClient), new Func<IAsyncResult, TcpClient>(this.EndAcceptTcpClient), null);
		}

		// Token: 0x040025BB RID: 9659
		private IPEndPoint m_ServerSocketEP;

		// Token: 0x040025BC RID: 9660
		private Socket m_ServerSocket;

		// Token: 0x040025BD RID: 9661
		private bool m_Active;

		// Token: 0x040025BE RID: 9662
		private bool m_ExclusiveAddressUse;
	}
}
