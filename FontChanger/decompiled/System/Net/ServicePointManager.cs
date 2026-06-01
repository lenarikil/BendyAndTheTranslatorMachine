using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Net.Configuration;
using System.Net.Security;
using System.Threading;

namespace System.Net
{
	// Token: 0x020006AE RID: 1710
	public class ServicePointManager
	{
		// Token: 0x060036DE RID: 14046 RVA: 0x000C0624 File Offset: 0x000BE824
		static ServicePointManager()
		{
			ConnectionManagementSection connectionManagementSection = ConfigurationManager.GetSection("system.net/connectionManagement") as ConnectionManagementSection;
			if (connectionManagementSection != null)
			{
				ServicePointManager.manager = new ConnectionManagementData(null);
				foreach (object obj in connectionManagementSection.ConnectionManagement)
				{
					ConnectionManagementElement connectionManagementElement = (ConnectionManagementElement)obj;
					ServicePointManager.manager.Add(connectionManagementElement.Address, connectionManagementElement.MaxConnection);
				}
				ServicePointManager.defaultConnectionLimit = (int)ServicePointManager.manager.GetMaxConnections("*");
				return;
			}
			ServicePointManager.manager = (ConnectionManagementData)ConfigurationSettings.GetConfig("system.net/connectionManagement");
			if (ServicePointManager.manager != null)
			{
				ServicePointManager.defaultConnectionLimit = (int)ServicePointManager.manager.GetMaxConnections("*");
			}
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x0000219B File Offset: 0x0000039B
		private ServicePointManager()
		{
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060036E0 RID: 14048 RVA: 0x000C072C File Offset: 0x000BE92C
		// (set) Token: 0x060036E1 RID: 14049 RVA: 0x000C074B File Offset: 0x000BE94B
		[Obsolete("Use ServerCertificateValidationCallback instead", false)]
		public static ICertificatePolicy CertificatePolicy
		{
			get
			{
				if (ServicePointManager.policy == null)
				{
					Interlocked.CompareExchange<ICertificatePolicy>(ref ServicePointManager.policy, new DefaultCertificatePolicy(), null);
				}
				return ServicePointManager.policy;
			}
			set
			{
				ServicePointManager.policy = value;
			}
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x000C0753 File Offset: 0x000BE953
		internal static ICertificatePolicy GetLegacyCertificatePolicy()
		{
			return ServicePointManager.policy;
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060036E3 RID: 14051 RVA: 0x000C075A File Offset: 0x000BE95A
		// (set) Token: 0x060036E4 RID: 14052 RVA: 0x000C0761 File Offset: 0x000BE961
		[MonoTODO("CRL checks not implemented")]
		public static bool CheckCertificateRevocationList
		{
			get
			{
				return ServicePointManager._checkCRL;
			}
			set
			{
				ServicePointManager._checkCRL = false;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x060036E5 RID: 14053 RVA: 0x000C0769 File Offset: 0x000BE969
		// (set) Token: 0x060036E6 RID: 14054 RVA: 0x000C0770 File Offset: 0x000BE970
		public static int DefaultConnectionLimit
		{
			get
			{
				return ServicePointManager.defaultConnectionLimit;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				ServicePointManager.defaultConnectionLimit = value;
				if (ServicePointManager.manager != null)
				{
					ServicePointManager.manager.Add("*", ServicePointManager.defaultConnectionLimit);
				}
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x0001FD2F File Offset: 0x0001DF2F
		private static Exception GetMustImplement()
		{
			return new NotImplementedException();
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x060036E8 RID: 14056 RVA: 0x000C07A2 File Offset: 0x000BE9A2
		// (set) Token: 0x060036E9 RID: 14057 RVA: 0x000C07A9 File Offset: 0x000BE9A9
		public static int DnsRefreshTimeout
		{
			get
			{
				return ServicePointManager.dnsRefreshTimeout;
			}
			set
			{
				ServicePointManager.dnsRefreshTimeout = Math.Max(-1, value);
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060036EA RID: 14058 RVA: 0x000C07B7 File Offset: 0x000BE9B7
		// (set) Token: 0x060036EB RID: 14059 RVA: 0x000C07B7 File Offset: 0x000BE9B7
		[MonoTODO]
		public static bool EnableDnsRoundRobin
		{
			get
			{
				throw ServicePointManager.GetMustImplement();
			}
			set
			{
				throw ServicePointManager.GetMustImplement();
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x000C07BE File Offset: 0x000BE9BE
		// (set) Token: 0x060036ED RID: 14061 RVA: 0x000C07C5 File Offset: 0x000BE9C5
		public static int MaxServicePointIdleTime
		{
			get
			{
				return ServicePointManager.maxServicePointIdleTime;
			}
			set
			{
				if (value < -2 || value > 2147483647)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				ServicePointManager.maxServicePointIdleTime = value;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060036EE RID: 14062 RVA: 0x000C07E5 File Offset: 0x000BE9E5
		// (set) Token: 0x060036EF RID: 14063 RVA: 0x000C07EC File Offset: 0x000BE9EC
		public static int MaxServicePoints
		{
			get
			{
				return ServicePointManager.maxServicePoints;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("value");
				}
				ServicePointManager.maxServicePoints = value;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x060036F0 RID: 14064 RVA: 0x00003062 File Offset: 0x00001262
		// (set) Token: 0x060036F1 RID: 14065 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public static bool ReusePort
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x060036F2 RID: 14066 RVA: 0x000C0803 File Offset: 0x000BEA03
		// (set) Token: 0x060036F3 RID: 14067 RVA: 0x000C080A File Offset: 0x000BEA0A
		public static SecurityProtocolType SecurityProtocol
		{
			get
			{
				return ServicePointManager._securityProtocol;
			}
			set
			{
				ServicePointManager._securityProtocol = value;
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x060036F4 RID: 14068 RVA: 0x000C0812 File Offset: 0x000BEA12
		internal static ServerCertValidationCallback ServerCertValidationCallback
		{
			get
			{
				return ServicePointManager.server_cert_cb;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x060036F5 RID: 14069 RVA: 0x000C0819 File Offset: 0x000BEA19
		// (set) Token: 0x060036F6 RID: 14070 RVA: 0x000C082E File Offset: 0x000BEA2E
		public static RemoteCertificateValidationCallback ServerCertificateValidationCallback
		{
			get
			{
				if (ServicePointManager.server_cert_cb == null)
				{
					return null;
				}
				return ServicePointManager.server_cert_cb.ValidationCallback;
			}
			set
			{
				if (value == null)
				{
					ServicePointManager.server_cert_cb = null;
					return;
				}
				ServicePointManager.server_cert_cb = new ServerCertValidationCallback(value);
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060036F7 RID: 14071 RVA: 0x00003062 File Offset: 0x00001262
		[MonoTODO("Always returns EncryptionPolicy.RequireEncryption.")]
		public static EncryptionPolicy EncryptionPolicy
		{
			get
			{
				return EncryptionPolicy.RequireEncryption;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060036F8 RID: 14072 RVA: 0x000C0845 File Offset: 0x000BEA45
		// (set) Token: 0x060036F9 RID: 14073 RVA: 0x000C084C File Offset: 0x000BEA4C
		public static bool Expect100Continue
		{
			get
			{
				return ServicePointManager.expectContinue;
			}
			set
			{
				ServicePointManager.expectContinue = value;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060036FA RID: 14074 RVA: 0x000C0854 File Offset: 0x000BEA54
		// (set) Token: 0x060036FB RID: 14075 RVA: 0x000C085B File Offset: 0x000BEA5B
		public static bool UseNagleAlgorithm
		{
			get
			{
				return ServicePointManager.useNagle;
			}
			set
			{
				ServicePointManager.useNagle = value;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x00003062 File Offset: 0x00001262
		internal static bool DisableStrongCrypto
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x060036FD RID: 14077 RVA: 0x00003062 File Offset: 0x00001262
		internal static bool DisableSendAuxRecord
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x000C0863 File Offset: 0x000BEA63
		public static void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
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
			ServicePointManager.tcp_keepalive = enabled;
			ServicePointManager.tcp_keepalive_time = keepAliveTime;
			ServicePointManager.tcp_keepalive_interval = keepAliveInterval;
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000C08A2 File Offset: 0x000BEAA2
		public static ServicePoint FindServicePoint(Uri address)
		{
			return ServicePointManager.FindServicePoint(address, null);
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x000C08AB File Offset: 0x000BEAAB
		public static ServicePoint FindServicePoint(string uriString, IWebProxy proxy)
		{
			return ServicePointManager.FindServicePoint(new Uri(uriString), proxy);
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x000C08BC File Offset: 0x000BEABC
		public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			Uri uri = new Uri(address.Scheme + "://" + address.Authority);
			bool flag = false;
			bool flag2 = false;
			if (proxy != null && !proxy.IsBypassed(address))
			{
				flag = true;
				bool flag3 = address.Scheme == "https";
				address = proxy.GetProxy(address);
				if (address.Scheme != "http")
				{
					throw new NotSupportedException("Proxy scheme not supported.");
				}
				if (flag3 && address.Scheme == "http")
				{
					flag2 = true;
				}
			}
			address = new Uri(address.Scheme + "://" + address.Authority);
			ServicePointManager.SPKey spkey = new ServicePointManager.SPKey(uri, flag ? address : null, flag2);
			ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint> concurrentDictionary = ServicePointManager.servicePoints;
			ServicePoint servicePoint2;
			lock (concurrentDictionary)
			{
				ServicePoint servicePoint;
				if (ServicePointManager.servicePoints.TryGetValue(spkey, out servicePoint))
				{
					servicePoint2 = servicePoint;
				}
				else
				{
					if (ServicePointManager.maxServicePoints > 0 && ServicePointManager.servicePoints.Count >= ServicePointManager.maxServicePoints)
					{
						throw new InvalidOperationException("maximum number of service points reached");
					}
					string text = address.ToString();
					int maxConnections = (int)ServicePointManager.manager.GetMaxConnections(text);
					servicePoint = new ServicePoint(spkey, address, maxConnections, ServicePointManager.maxServicePointIdleTime);
					servicePoint.Expect100Continue = ServicePointManager.expectContinue;
					servicePoint.UseNagleAlgorithm = ServicePointManager.useNagle;
					servicePoint.UsesProxy = flag;
					servicePoint.UseConnect = flag2;
					servicePoint.SetTcpKeepAlive(ServicePointManager.tcp_keepalive, ServicePointManager.tcp_keepalive_time, ServicePointManager.tcp_keepalive_interval);
					servicePoint2 = ServicePointManager.servicePoints.GetOrAdd(spkey, servicePoint);
				}
			}
			return servicePoint2;
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x000C0A60 File Offset: 0x000BEC60
		internal static void CloseConnectionGroup(string connectionGroupName)
		{
			ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint> concurrentDictionary = ServicePointManager.servicePoints;
			lock (concurrentDictionary)
			{
				foreach (ServicePoint servicePoint in ServicePointManager.servicePoints.Values)
				{
					servicePoint.CloseConnectionGroup(connectionGroupName);
				}
			}
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x000C0AD8 File Offset: 0x000BECD8
		internal static void RemoveServicePoint(ServicePoint sp)
		{
			ServicePoint servicePoint;
			ServicePointManager.servicePoints.TryRemove(sp.Key, out servicePoint);
		}

		// Token: 0x04001FF9 RID: 8185
		private static ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint> servicePoints = new ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint>();

		// Token: 0x04001FFA RID: 8186
		private static ICertificatePolicy policy;

		// Token: 0x04001FFB RID: 8187
		private static int defaultConnectionLimit = 2;

		// Token: 0x04001FFC RID: 8188
		private static int maxServicePointIdleTime = 100000;

		// Token: 0x04001FFD RID: 8189
		private static int maxServicePoints = 0;

		// Token: 0x04001FFE RID: 8190
		private static int dnsRefreshTimeout = 120000;

		// Token: 0x04001FFF RID: 8191
		private static bool _checkCRL = false;

		// Token: 0x04002000 RID: 8192
		private static SecurityProtocolType _securityProtocol = SecurityProtocolType.SystemDefault;

		// Token: 0x04002001 RID: 8193
		private static bool expectContinue = true;

		// Token: 0x04002002 RID: 8194
		private static bool useNagle;

		// Token: 0x04002003 RID: 8195
		private static ServerCertValidationCallback server_cert_cb;

		// Token: 0x04002004 RID: 8196
		private static bool tcp_keepalive;

		// Token: 0x04002005 RID: 8197
		private static int tcp_keepalive_time;

		// Token: 0x04002006 RID: 8198
		private static int tcp_keepalive_interval;

		// Token: 0x04002007 RID: 8199
		public const int DefaultNonPersistentConnectionLimit = 4;

		// Token: 0x04002008 RID: 8200
		public const int DefaultPersistentConnectionLimit = 2;

		// Token: 0x04002009 RID: 8201
		private const string configKey = "system.net/connectionManagement";

		// Token: 0x0400200A RID: 8202
		private static ConnectionManagementData manager;

		// Token: 0x020006AF RID: 1711
		internal class SPKey
		{
			// Token: 0x06003704 RID: 14084 RVA: 0x000C0AF8 File Offset: 0x000BECF8
			public SPKey(Uri uri, Uri proxy, bool use_connect)
			{
				this.uri = uri;
				this.proxy = proxy;
				this.use_connect = use_connect;
			}

			// Token: 0x17000B79 RID: 2937
			// (get) Token: 0x06003705 RID: 14085 RVA: 0x000C0B15 File Offset: 0x000BED15
			public Uri Uri
			{
				get
				{
					return this.uri;
				}
			}

			// Token: 0x17000B7A RID: 2938
			// (get) Token: 0x06003706 RID: 14086 RVA: 0x000C0B1D File Offset: 0x000BED1D
			public bool UseConnect
			{
				get
				{
					return this.use_connect;
				}
			}

			// Token: 0x17000B7B RID: 2939
			// (get) Token: 0x06003707 RID: 14087 RVA: 0x000C0B25 File Offset: 0x000BED25
			public bool UsesProxy
			{
				get
				{
					return this.proxy != null;
				}
			}

			// Token: 0x06003708 RID: 14088 RVA: 0x000C0B34 File Offset: 0x000BED34
			public override int GetHashCode()
			{
				return ((23 * 31 + (this.use_connect ? 1 : 0)) * 31 + this.uri.GetHashCode()) * 31 + ((this.proxy != null) ? this.proxy.GetHashCode() : 0);
			}

			// Token: 0x06003709 RID: 14089 RVA: 0x000C0B84 File Offset: 0x000BED84
			public override bool Equals(object obj)
			{
				ServicePointManager.SPKey spkey = obj as ServicePointManager.SPKey;
				return obj != null && this.uri.Equals(spkey.uri) && this.use_connect == spkey.use_connect && this.UsesProxy == spkey.UsesProxy && (!this.UsesProxy || this.proxy.Equals(spkey.proxy));
			}

			// Token: 0x0400200B RID: 8203
			private Uri uri;

			// Token: 0x0400200C RID: 8204
			private Uri proxy;

			// Token: 0x0400200D RID: 8205
			private bool use_connect;
		}
	}
}
