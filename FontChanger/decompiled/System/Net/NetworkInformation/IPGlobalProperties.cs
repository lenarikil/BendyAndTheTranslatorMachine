using System;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006E2 RID: 1762
	public abstract class IPGlobalProperties
	{
		// Token: 0x06003888 RID: 14472 RVA: 0x000C82AD File Offset: 0x000C64AD
		public static IPGlobalProperties GetIPGlobalProperties()
		{
			return IPGlobalPropertiesFactoryPal.Create();
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x000C82B4 File Offset: 0x000C64B4
		internal static IPGlobalProperties InternalGetIPGlobalProperties()
		{
			return IPGlobalProperties.GetIPGlobalProperties();
		}

		// Token: 0x0600388A RID: 14474
		public abstract IPEndPoint[] GetActiveUdpListeners();

		// Token: 0x0600388B RID: 14475
		public abstract IPEndPoint[] GetActiveTcpListeners();

		// Token: 0x0600388C RID: 14476
		public abstract TcpConnectionInformation[] GetActiveTcpConnections();

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x0600388D RID: 14477
		public abstract string DhcpScopeName { get; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x0600388E RID: 14478
		public abstract string DomainName { get; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x0600388F RID: 14479
		public abstract string HostName { get; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06003890 RID: 14480
		public abstract bool IsWinsProxy { get; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06003891 RID: 14481
		public abstract NetBiosNodeType NodeType { get; }

		// Token: 0x06003892 RID: 14482
		public abstract TcpStatistics GetTcpIPv4Statistics();

		// Token: 0x06003893 RID: 14483
		public abstract TcpStatistics GetTcpIPv6Statistics();

		// Token: 0x06003894 RID: 14484
		public abstract UdpStatistics GetUdpIPv4Statistics();

		// Token: 0x06003895 RID: 14485
		public abstract UdpStatistics GetUdpIPv6Statistics();

		// Token: 0x06003896 RID: 14486
		public abstract IcmpV4Statistics GetIcmpV4Statistics();

		// Token: 0x06003897 RID: 14487
		public abstract IcmpV6Statistics GetIcmpV6Statistics();

		// Token: 0x06003898 RID: 14488
		public abstract IPGlobalStatistics GetIPv4GlobalStatistics();

		// Token: 0x06003899 RID: 14489
		public abstract IPGlobalStatistics GetIPv6GlobalStatistics();

		// Token: 0x0600389A RID: 14490 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual UnicastIPAddressInformationCollection GetUnicastAddresses()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual IAsyncResult BeginGetUnicastAddresses(AsyncCallback callback, object state)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual UnicastIPAddressInformationCollection EndGetUnicastAddresses(IAsyncResult asyncResult)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x000C82BB File Offset: 0x000C64BB
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<UnicastIPAddressInformationCollection> GetUnicastAddressesAsync()
		{
			return Task<UnicastIPAddressInformationCollection>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetUnicastAddresses), new Func<IAsyncResult, UnicastIPAddressInformationCollection>(this.EndGetUnicastAddresses), null);
		}
	}
}
