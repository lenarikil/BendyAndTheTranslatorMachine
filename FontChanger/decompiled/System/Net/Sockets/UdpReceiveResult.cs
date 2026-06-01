using System;

namespace System.Net.Sockets
{
	// Token: 0x020007BF RID: 1983
	public struct UdpReceiveResult : IEquatable<UdpReceiveResult>
	{
		// Token: 0x06003F4E RID: 16206 RVA: 0x000D86B5 File Offset: 0x000D68B5
		public UdpReceiveResult(byte[] buffer, IPEndPoint remoteEndPoint)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (remoteEndPoint == null)
			{
				throw new ArgumentNullException("remoteEndPoint");
			}
			this.m_buffer = buffer;
			this.m_remoteEndPoint = remoteEndPoint;
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06003F4F RID: 16207 RVA: 0x000D86E1 File Offset: 0x000D68E1
		public byte[] Buffer
		{
			get
			{
				return this.m_buffer;
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x000D86E9 File Offset: 0x000D68E9
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.m_remoteEndPoint;
			}
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x000D86F1 File Offset: 0x000D68F1
		public override int GetHashCode()
		{
			if (this.m_buffer == null)
			{
				return 0;
			}
			return this.m_buffer.GetHashCode() ^ this.m_remoteEndPoint.GetHashCode();
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x000D8714 File Offset: 0x000D6914
		public override bool Equals(object obj)
		{
			return obj is UdpReceiveResult && this.Equals((UdpReceiveResult)obj);
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x000D872C File Offset: 0x000D692C
		public bool Equals(UdpReceiveResult other)
		{
			return object.Equals(this.m_buffer, other.m_buffer) && object.Equals(this.m_remoteEndPoint, other.m_remoteEndPoint);
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x000D8754 File Offset: 0x000D6954
		public static bool operator ==(UdpReceiveResult left, UdpReceiveResult right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003F55 RID: 16213 RVA: 0x000D875E File Offset: 0x000D695E
		public static bool operator !=(UdpReceiveResult left, UdpReceiveResult right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040025D2 RID: 9682
		private byte[] m_buffer;

		// Token: 0x040025D3 RID: 9683
		private IPEndPoint m_remoteEndPoint;
	}
}
