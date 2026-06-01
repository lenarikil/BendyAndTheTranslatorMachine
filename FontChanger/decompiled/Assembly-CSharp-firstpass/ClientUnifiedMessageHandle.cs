using System;

namespace Steamworks
{
	// Token: 0x0200015E RID: 350
	[Serializable]
	public struct ClientUnifiedMessageHandle : IEquatable<ClientUnifiedMessageHandle>, IComparable<ClientUnifiedMessageHandle>
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x0000ABBC File Offset: 0x00008DBC
		public ClientUnifiedMessageHandle(ulong value)
		{
			this.m_ClientUnifiedMessageHandle = value;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0000ABC5 File Offset: 0x00008DC5
		public override string ToString()
		{
			return this.m_ClientUnifiedMessageHandle.ToString();
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0000ABD2 File Offset: 0x00008DD2
		public override bool Equals(object other)
		{
			return other is ClientUnifiedMessageHandle && this == (ClientUnifiedMessageHandle)other;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0000ABEF File Offset: 0x00008DEF
		public override int GetHashCode()
		{
			return this.m_ClientUnifiedMessageHandle.GetHashCode();
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0000ABFC File Offset: 0x00008DFC
		public static bool operator ==(ClientUnifiedMessageHandle x, ClientUnifiedMessageHandle y)
		{
			return x.m_ClientUnifiedMessageHandle == y.m_ClientUnifiedMessageHandle;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0000AC0C File Offset: 0x00008E0C
		public static bool operator !=(ClientUnifiedMessageHandle x, ClientUnifiedMessageHandle y)
		{
			return !(x == y);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0000AC18 File Offset: 0x00008E18
		public static explicit operator ClientUnifiedMessageHandle(ulong value)
		{
			return new ClientUnifiedMessageHandle(value);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0000AC20 File Offset: 0x00008E20
		public static explicit operator ulong(ClientUnifiedMessageHandle that)
		{
			return that.m_ClientUnifiedMessageHandle;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0000AC28 File Offset: 0x00008E28
		public bool Equals(ClientUnifiedMessageHandle other)
		{
			return this.m_ClientUnifiedMessageHandle == other.m_ClientUnifiedMessageHandle;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0000AC38 File Offset: 0x00008E38
		public int CompareTo(ClientUnifiedMessageHandle other)
		{
			return this.m_ClientUnifiedMessageHandle.CompareTo(other.m_ClientUnifiedMessageHandle);
		}

		// Token: 0x040007AB RID: 1963
		public static readonly ClientUnifiedMessageHandle Invalid = new ClientUnifiedMessageHandle(0UL);

		// Token: 0x040007AC RID: 1964
		public ulong m_ClientUnifiedMessageHandle;
	}
}
