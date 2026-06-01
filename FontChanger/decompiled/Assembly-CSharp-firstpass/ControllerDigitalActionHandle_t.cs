using System;

namespace Steamworks
{
	// Token: 0x02000145 RID: 325
	[Serializable]
	public struct ControllerDigitalActionHandle_t : IEquatable<ControllerDigitalActionHandle_t>, IComparable<ControllerDigitalActionHandle_t>
	{
		// Token: 0x0600078A RID: 1930 RVA: 0x00009CCA File Offset: 0x00007ECA
		public ControllerDigitalActionHandle_t(ulong value)
		{
			this.m_ControllerDigitalActionHandle = value;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00009CD3 File Offset: 0x00007ED3
		public override string ToString()
		{
			return this.m_ControllerDigitalActionHandle.ToString();
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00009CE0 File Offset: 0x00007EE0
		public override bool Equals(object other)
		{
			return other is ControllerDigitalActionHandle_t && this == (ControllerDigitalActionHandle_t)other;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00009CFD File Offset: 0x00007EFD
		public override int GetHashCode()
		{
			return this.m_ControllerDigitalActionHandle.GetHashCode();
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00009D0A File Offset: 0x00007F0A
		public static bool operator ==(ControllerDigitalActionHandle_t x, ControllerDigitalActionHandle_t y)
		{
			return x.m_ControllerDigitalActionHandle == y.m_ControllerDigitalActionHandle;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00009D1A File Offset: 0x00007F1A
		public static bool operator !=(ControllerDigitalActionHandle_t x, ControllerDigitalActionHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00009D26 File Offset: 0x00007F26
		public static explicit operator ControllerDigitalActionHandle_t(ulong value)
		{
			return new ControllerDigitalActionHandle_t(value);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00009D2E File Offset: 0x00007F2E
		public static explicit operator ulong(ControllerDigitalActionHandle_t that)
		{
			return that.m_ControllerDigitalActionHandle;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00009D36 File Offset: 0x00007F36
		public bool Equals(ControllerDigitalActionHandle_t other)
		{
			return this.m_ControllerDigitalActionHandle == other.m_ControllerDigitalActionHandle;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00009D46 File Offset: 0x00007F46
		public int CompareTo(ControllerDigitalActionHandle_t other)
		{
			return this.m_ControllerDigitalActionHandle.CompareTo(other.m_ControllerDigitalActionHandle);
		}

		// Token: 0x0400077F RID: 1919
		public ulong m_ControllerDigitalActionHandle;
	}
}
