using System;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using Unity;

namespace System.Net
{
	// Token: 0x020006AD RID: 1709
	public class ServicePoint
	{
		// Token: 0x060036B1 RID: 14001 RVA: 0x000BFFA4 File Offset: 0x000BE1A4
		internal ServicePoint(ServicePointManager.SPKey key, Uri uri, int connectionLimit, int maxIdleTime)
		{
			this.sendContinue = true;
			this.hostE = new object();
			this.connectionLeaseTimeout = -1;
			this.receiveBufferSize = -1;
			base..ctor();
			this.Key = key;
			this.uri = uri;
			this.connectionLimit = connectionLimit;
			this.maxIdleTime = maxIdleTime;
			this.Scheduler = new ServicePointScheduler(this, connectionLimit, maxIdleTime);
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060036B2 RID: 14002 RVA: 0x000C0003 File Offset: 0x000BE203
		internal ServicePointManager.SPKey Key { get; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060036B3 RID: 14003 RVA: 0x000C000B File Offset: 0x000BE20B
		// (set) Token: 0x060036B4 RID: 14004 RVA: 0x000C0013 File Offset: 0x000BE213
		private ServicePointScheduler Scheduler { get; set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x000C001C File Offset: 0x000BE21C
		public Uri Address
		{
			get
			{
				return this.uri;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060036B6 RID: 14006 RVA: 0x000C0024 File Offset: 0x000BE224
		// (set) Token: 0x060036B7 RID: 14007 RVA: 0x000C002C File Offset: 0x000BE22C
		public BindIPEndPoint BindIPEndPointDelegate
		{
			get
			{
				return this.endPointCallback;
			}
			set
			{
				this.endPointCallback = value;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060036B8 RID: 14008 RVA: 0x000C0035 File Offset: 0x000BE235
		// (set) Token: 0x060036B9 RID: 14009 RVA: 0x000C003D File Offset: 0x000BE23D
		public int ConnectionLeaseTimeout
		{
			get
			{
				return this.connectionLeaseTimeout;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.connectionLeaseTimeout = value;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060036BA RID: 14010 RVA: 0x000C0055 File Offset: 0x000BE255
		// (set) Token: 0x060036BB RID: 14011 RVA: 0x000C005D File Offset: 0x000BE25D
		public int ConnectionLimit
		{
			get
			{
				return this.connectionLimit;
			}
			set
			{
				this.connectionLimit = value;
				if (!this.disposed)
				{
					this.Scheduler.ConnectionLimit = value;
				}
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060036BC RID: 14012 RVA: 0x000C007A File Offset: 0x000BE27A
		public string ConnectionName
		{
			get
			{
				return this.uri.Scheme;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060036BD RID: 14013 RVA: 0x000C0087 File Offset: 0x000BE287
		public int CurrentConnections
		{
			get
			{
				if (!this.disposed)
				{
					return this.Scheduler.CurrentConnections;
				}
				return 0;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060036BE RID: 14014 RVA: 0x000C00A0 File Offset: 0x000BE2A0
		public DateTime IdleSince
		{
			get
			{
				if (this.disposed)
				{
					return DateTime.MinValue;
				}
				return this.Scheduler.IdleSince.ToLocalTime();
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060036BF RID: 14015 RVA: 0x000C00CE File Offset: 0x000BE2CE
		// (set) Token: 0x060036C0 RID: 14016 RVA: 0x000C00D6 File Offset: 0x000BE2D6
		public int MaxIdleTime
		{
			get
			{
				return this.maxIdleTime;
			}
			set
			{
				this.maxIdleTime = value;
				if (!this.disposed)
				{
					this.Scheduler.MaxIdleTime = value;
				}
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060036C1 RID: 14017 RVA: 0x000C00F3 File Offset: 0x000BE2F3
		public virtual Version ProtocolVersion
		{
			get
			{
				return this.protocolVersion;
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060036C2 RID: 14018 RVA: 0x000C00FB File Offset: 0x000BE2FB
		// (set) Token: 0x060036C3 RID: 14019 RVA: 0x000C0103 File Offset: 0x000BE303
		public int ReceiveBufferSize
		{
			get
			{
				return this.receiveBufferSize;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.receiveBufferSize = value;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060036C4 RID: 14020 RVA: 0x000C011B File Offset: 0x000BE31B
		public bool SupportsPipelining
		{
			get
			{
				return HttpVersion.Version11.Equals(this.protocolVersion);
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060036C5 RID: 14021 RVA: 0x000C012D File Offset: 0x000BE32D
		// (set) Token: 0x060036C6 RID: 14022 RVA: 0x000C0135 File Offset: 0x000BE335
		public bool Expect100Continue
		{
			get
			{
				return this.SendContinue;
			}
			set
			{
				this.SendContinue = value;
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060036C7 RID: 14023 RVA: 0x000C013E File Offset: 0x000BE33E
		// (set) Token: 0x060036C8 RID: 14024 RVA: 0x000C0146 File Offset: 0x000BE346
		public bool UseNagleAlgorithm
		{
			get
			{
				return this.useNagle;
			}
			set
			{
				this.useNagle = value;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060036C9 RID: 14025 RVA: 0x000C014F File Offset: 0x000BE34F
		// (set) Token: 0x060036CA RID: 14026 RVA: 0x000C017B File Offset: 0x000BE37B
		internal bool SendContinue
		{
			get
			{
				return this.sendContinue && (this.protocolVersion == null || this.protocolVersion == HttpVersion.Version11);
			}
			set
			{
				this.sendContinue = value;
			}
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000C0184 File Offset: 0x000BE384
		public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
		{
			if (enabled)
			{
				if (keepAliveTime <= 0)
				{
					throw new ArgumentOutOfRangeException("keepAliveTime", "Must be greater than 0");
				}
				if (keepAliveInterval <= 0)
				{
					throw new ArgumentOutOfRangeException("keepAliveInterval", "Must be greater than 0");
				}
			}
			this.tcp_keepalive = enabled;
			this.tcp_keepalive_time = keepAliveTime;
			this.tcp_keepalive_interval = keepAliveInterval;
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000C01D4 File Offset: 0x000BE3D4
		internal void KeepAliveSetup(Socket socket)
		{
			if (!this.tcp_keepalive)
			{
				return;
			}
			byte[] array = new byte[12];
			ServicePoint.PutBytes(array, this.tcp_keepalive ? 1U : 0U, 0);
			ServicePoint.PutBytes(array, (uint)this.tcp_keepalive_time, 4);
			ServicePoint.PutBytes(array, (uint)this.tcp_keepalive_interval, 8);
			socket.IOControl((IOControlCode)((ulong)(-1744830460)), array, null);
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000C0230 File Offset: 0x000BE430
		private static void PutBytes(byte[] bytes, uint v, int offset)
		{
			if (BitConverter.IsLittleEndian)
			{
				bytes[offset] = (byte)(v & 255U);
				bytes[offset + 1] = (byte)((v & 65280U) >> 8);
				bytes[offset + 2] = (byte)((v & 16711680U) >> 16);
				bytes[offset + 3] = (byte)((v & 4278190080U) >> 24);
				return;
			}
			bytes[offset + 3] = (byte)(v & 255U);
			bytes[offset + 2] = (byte)((v & 65280U) >> 8);
			bytes[offset + 1] = (byte)((v & 16711680U) >> 16);
			bytes[offset] = (byte)((v & 4278190080U) >> 24);
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060036CE RID: 14030 RVA: 0x000C02B9 File Offset: 0x000BE4B9
		// (set) Token: 0x060036CF RID: 14031 RVA: 0x000C02C1 File Offset: 0x000BE4C1
		internal bool UsesProxy
		{
			get
			{
				return this.usesProxy;
			}
			set
			{
				this.usesProxy = value;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x000C02CA File Offset: 0x000BE4CA
		// (set) Token: 0x060036D1 RID: 14033 RVA: 0x000C02D2 File Offset: 0x000BE4D2
		internal bool UseConnect
		{
			get
			{
				return this.useConnect;
			}
			set
			{
				this.useConnect = value;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060036D2 RID: 14034 RVA: 0x000C02DC File Offset: 0x000BE4DC
		private bool HasTimedOut
		{
			get
			{
				int dnsRefreshTimeout = ServicePointManager.DnsRefreshTimeout;
				return dnsRefreshTimeout != -1 && this.lastDnsResolve + TimeSpan.FromMilliseconds((double)dnsRefreshTimeout) < DateTime.UtcNow;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060036D3 RID: 14035 RVA: 0x000C0314 File Offset: 0x000BE514
		internal IPHostEntry HostEntry
		{
			get
			{
				object obj = this.hostE;
				lock (obj)
				{
					string text = this.uri.Host;
					if (this.uri.HostNameType == UriHostNameType.IPv6 || this.uri.HostNameType == UriHostNameType.IPv4)
					{
						if (this.host != null)
						{
							return this.host;
						}
						if (this.uri.HostNameType == UriHostNameType.IPv6)
						{
							text = text.Substring(1, text.Length - 2);
						}
						this.host = new IPHostEntry();
						this.host.AddressList = new IPAddress[] { IPAddress.Parse(text) };
						return this.host;
					}
					else
					{
						if (!this.HasTimedOut && this.host != null)
						{
							return this.host;
						}
						this.lastDnsResolve = DateTime.UtcNow;
						try
						{
							this.host = Dns.GetHostEntry(text);
						}
						catch
						{
							return null;
						}
					}
				}
				return this.host;
			}
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x000C0420 File Offset: 0x000BE620
		internal void SetVersion(Version version)
		{
			this.protocolVersion = version;
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000C042C File Offset: 0x000BE62C
		internal void SendRequest(WebOperation operation, string groupName)
		{
			lock (this)
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(typeof(ServicePoint).FullName);
				}
				this.Scheduler.SendRequest(operation, groupName);
			}
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x000C048C File Offset: 0x000BE68C
		public bool CloseConnectionGroup(string connectionGroupName)
		{
			bool flag2;
			lock (this)
			{
				if (this.disposed)
				{
					flag2 = true;
				}
				else
				{
					flag2 = this.Scheduler.CloseConnectionGroup(connectionGroupName);
				}
			}
			return flag2;
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x000C04DC File Offset: 0x000BE6DC
		internal void FreeServicePoint()
		{
			this.disposed = true;
			this.Scheduler = null;
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x000C04EC File Offset: 0x000BE6EC
		public X509Certificate Certificate
		{
			get
			{
				object serverCertificateOrBytes = this.m_ServerCertificateOrBytes;
				if (serverCertificateOrBytes != null && serverCertificateOrBytes.GetType() == typeof(byte[]))
				{
					return (X509Certificate)(this.m_ServerCertificateOrBytes = new X509Certificate((byte[])serverCertificateOrBytes));
				}
				return serverCertificateOrBytes as X509Certificate;
			}
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000C053A File Offset: 0x000BE73A
		internal void UpdateServerCertificate(X509Certificate certificate)
		{
			if (certificate != null)
			{
				this.m_ServerCertificateOrBytes = certificate.GetRawCertData();
				return;
			}
			this.m_ServerCertificateOrBytes = null;
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x000C0554 File Offset: 0x000BE754
		public X509Certificate ClientCertificate
		{
			get
			{
				object clientCertificateOrBytes = this.m_ClientCertificateOrBytes;
				if (clientCertificateOrBytes != null && clientCertificateOrBytes.GetType() == typeof(byte[]))
				{
					return (X509Certificate)(this.m_ClientCertificateOrBytes = new X509Certificate((byte[])clientCertificateOrBytes));
				}
				return clientCertificateOrBytes as X509Certificate;
			}
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x000C05A2 File Offset: 0x000BE7A2
		internal void UpdateClientCertificate(X509Certificate certificate)
		{
			if (certificate != null)
			{
				this.m_ClientCertificateOrBytes = certificate.GetRawCertData();
				return;
			}
			this.m_ClientCertificateOrBytes = null;
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x000C05BC File Offset: 0x000BE7BC
		internal bool CallEndPointDelegate(Socket sock, IPEndPoint remote)
		{
			if (this.endPointCallback == null)
			{
				return true;
			}
			int num = 0;
			checked
			{
				for (;;)
				{
					IPEndPoint ipendPoint = null;
					try
					{
						ipendPoint = this.endPointCallback(this, remote, num);
					}
					catch
					{
						return false;
					}
					if (ipendPoint == null)
					{
						break;
					}
					try
					{
						sock.Bind(ipendPoint);
					}
					catch (SocketException)
					{
						num++;
						continue;
					}
					return true;
				}
				return true;
			}
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal ServicePoint()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001FE3 RID: 8163
		private readonly Uri uri;

		// Token: 0x04001FE4 RID: 8164
		private DateTime lastDnsResolve;

		// Token: 0x04001FE5 RID: 8165
		private Version protocolVersion;

		// Token: 0x04001FE6 RID: 8166
		private IPHostEntry host;

		// Token: 0x04001FE7 RID: 8167
		private bool usesProxy;

		// Token: 0x04001FE8 RID: 8168
		private bool sendContinue;

		// Token: 0x04001FE9 RID: 8169
		private bool useConnect;

		// Token: 0x04001FEA RID: 8170
		private object hostE;

		// Token: 0x04001FEB RID: 8171
		private bool useNagle;

		// Token: 0x04001FEC RID: 8172
		private BindIPEndPoint endPointCallback;

		// Token: 0x04001FED RID: 8173
		private bool tcp_keepalive;

		// Token: 0x04001FEE RID: 8174
		private int tcp_keepalive_time;

		// Token: 0x04001FEF RID: 8175
		private int tcp_keepalive_interval;

		// Token: 0x04001FF0 RID: 8176
		private bool disposed;

		// Token: 0x04001FF1 RID: 8177
		private int connectionLeaseTimeout;

		// Token: 0x04001FF2 RID: 8178
		private int receiveBufferSize;

		// Token: 0x04001FF5 RID: 8181
		private int connectionLimit;

		// Token: 0x04001FF6 RID: 8182
		private int maxIdleTime;

		// Token: 0x04001FF7 RID: 8183
		private object m_ServerCertificateOrBytes;

		// Token: 0x04001FF8 RID: 8184
		private object m_ClientCertificateOrBytes;
	}
}
