using System;

namespace Steamworks
{
	// Token: 0x02000146 RID: 326
	[Serializable]
	public struct ControllerHandle_t : IEquatable<ControllerHandle_t>, IComparable<ControllerHandle_t>
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x00009D59 File Offset: 0x00007F59
		public ControllerHandle_t(ulong value)
		{
			this.m_ControllerHandle = value;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00009D62 File Offset: 0x00007F62
		public override string ToString()
		{
			return this.m_ControllerHandle.ToString();
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00009D6F File Offset: 0x00007F6F
		public override bool Equals(object other)
		{
			return other is ControllerHandle_t && this == (ControllerHandle_t)other;
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00009D8C File Offset: 0x00007F8C
		public override int GetHashCode()
		{
			return this.m_ControllerHandle.GetHashCode();
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00009D99 File Offset: 0x00007F99
		public static bool operator ==(ControllerHandle_t x, ControllerHandle_t y)
		{
			return x.m_ControllerHandle == y.m_ControllerHandle;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00009DA9 File Offset: 0x00007FA9
		public static bool operator !=(ControllerHandle_t x, ControllerHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00009DB5 File Offset: 0x00007FB5
		public static explicit operator ControllerHandle_t(ulong value)
		{
			return new ControllerHandle_t(value);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00009DBD File Offset: 0x00007FBD
		public static explicit operator ulong(ControllerHandle_t that)
		{
			return that.m_ControllerHandle;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00009DC5 File Offset: 0x00007FC5
		public bool Equals(ControllerHandle_t other)
		{
			return this.m_ControllerHandle == other.m_ControllerHandle;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00009DD5 File Offset: 0x00007FD5
		public int CompareTo(ControllerHandle_t other)
		{
			return this.m_ControllerHandle.CompareTo(other.m_ControllerHandle);
		}

		// Token: 0x04000780 RID: 1920
		public ulong m_ControllerHandle;
	}
}
