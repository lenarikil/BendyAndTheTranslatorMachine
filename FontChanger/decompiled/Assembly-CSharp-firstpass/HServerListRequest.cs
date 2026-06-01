using System;

namespace Steamworks
{
	// Token: 0x0200014E RID: 334
	[Serializable]
	public struct HServerListRequest : IEquatable<HServerListRequest>
	{
		// Token: 0x060007EA RID: 2026 RVA: 0x0000A220 File Offset: 0x00008420
		public HServerListRequest(IntPtr value)
		{
			this.m_HServerListRequest = value;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0000A229 File Offset: 0x00008429
		public override string ToString()
		{
			return this.m_HServerListRequest.ToString();
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0000A236 File Offset: 0x00008436
		public override bool Equals(object other)
		{
			return other is HServerListRequest && this == (HServerListRequest)other;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0000A253 File Offset: 0x00008453
		public override int GetHashCode()
		{
			return this.m_HServerListRequest.GetHashCode();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0000A260 File Offset: 0x00008460
		public static bool operator ==(HServerListRequest x, HServerListRequest y)
		{
			return x.m_HServerListRequest == y.m_HServerListRequest;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0000A273 File Offset: 0x00008473
		public static bool operator !=(HServerListRequest x, HServerListRequest y)
		{
			return !(x == y);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0000A27F File Offset: 0x0000847F
		public static explicit operator HServerListRequest(IntPtr value)
		{
			return new HServerListRequest(value);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0000A287 File Offset: 0x00008487
		public static explicit operator IntPtr(HServerListRequest that)
		{
			return that.m_HServerListRequest;
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0000A28F File Offset: 0x0000848F
		public bool Equals(HServerListRequest other)
		{
			return this.m_HServerListRequest == other.m_HServerListRequest;
		}

		// Token: 0x0400078E RID: 1934
		public static readonly HServerListRequest Invalid = new HServerListRequest(IntPtr.Zero);

		// Token: 0x0400078F RID: 1935
		public IntPtr m_HServerListRequest;
	}
}
