using System;
using System.Globalization;
using System.Net.Sockets;

namespace System.Net
{
	// Token: 0x0200057F RID: 1407
	[Serializable]
	public class IPEndPoint : EndPoint
	{
		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06002D96 RID: 11670 RVA: 0x0009C126 File Offset: 0x0009A326
		public override AddressFamily AddressFamily
		{
			get
			{
				return this._address.AddressFamily;
			}
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x0009C133 File Offset: 0x0009A333
		public IPEndPoint(long address, int port)
		{
			if (!TcpValidationHelpers.ValidatePortNumber(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			this._port = port;
			this._address = new IPAddress(address);
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x0009C161 File Offset: 0x0009A361
		public IPEndPoint(IPAddress address, int port)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (!TcpValidationHelpers.ValidatePortNumber(port))
			{
				throw new ArgumentOutOfRangeException("port");
			}
			this._port = port;
			this._address = address;
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06002D99 RID: 11673 RVA: 0x0009C198 File Offset: 0x0009A398
		// (set) Token: 0x06002D9A RID: 11674 RVA: 0x0009C1A0 File Offset: 0x0009A3A0
		public IPAddress Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x0009C1A9 File Offset: 0x0009A3A9
		// (set) Token: 0x06002D9C RID: 11676 RVA: 0x0009C1B1 File Offset: 0x0009A3B1
		public int Port
		{
			get
			{
				return this._port;
			}
			set
			{
				if (!TcpValidationHelpers.ValidatePortNumber(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._port = value;
			}
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x0009C1D0 File Offset: 0x0009A3D0
		public override string ToString()
		{
			return string.Format((this._address.AddressFamily == AddressFamily.InterNetworkV6) ? "[{0}]:{1}" : "{0}:{1}", this._address.ToString(), this.Port.ToString(NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x0009C21B File Offset: 0x0009A41B
		public override SocketAddress Serialize()
		{
			return new SocketAddress(this.Address, this.Port);
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x0009C230 File Offset: 0x0009A430
		public override EndPoint Create(SocketAddress socketAddress)
		{
			if (socketAddress.Family != this.AddressFamily)
			{
				throw new ArgumentException(SR.Format("The AddressFamily {0} is not valid for the {1} end point, use {2} instead.", socketAddress.Family.ToString(), base.GetType().FullName, this.AddressFamily.ToString()), "socketAddress");
			}
			if (socketAddress.Size < 8)
			{
				throw new ArgumentException(SR.Format("The supplied {0} is an invalid size for the {1} end point.", socketAddress.GetType().FullName, base.GetType().FullName), "socketAddress");
			}
			return socketAddress.GetIPEndPoint();
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x0009C2D0 File Offset: 0x0009A4D0
		public override bool Equals(object comparand)
		{
			IPEndPoint ipendPoint = comparand as IPEndPoint;
			return ipendPoint != null && ipendPoint._address.Equals(this._address) && ipendPoint._port == this._port;
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x0009C30A File Offset: 0x0009A50A
		public override int GetHashCode()
		{
			return this._address.GetHashCode() ^ this._port;
		}

		// Token: 0x040018F2 RID: 6386
		public const int MinPort = 0;

		// Token: 0x040018F3 RID: 6387
		public const int MaxPort = 65535;

		// Token: 0x040018F4 RID: 6388
		private IPAddress _address;

		// Token: 0x040018F5 RID: 6389
		private int _port;

		// Token: 0x040018F6 RID: 6390
		internal const int AnyPort = 0;

		// Token: 0x040018F7 RID: 6391
		internal static IPEndPoint Any = new IPEndPoint(IPAddress.Any, 0);

		// Token: 0x040018F8 RID: 6392
		internal static IPEndPoint IPv6Any = new IPEndPoint(IPAddress.IPv6Any, 0);
	}
}
