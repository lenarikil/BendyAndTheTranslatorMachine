using System;

namespace Steamworks
{
	// Token: 0x02000144 RID: 324
	[Serializable]
	public struct ControllerAnalogActionHandle_t : IEquatable<ControllerAnalogActionHandle_t>, IComparable<ControllerAnalogActionHandle_t>
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x00009C3B File Offset: 0x00007E3B
		public ControllerAnalogActionHandle_t(ulong value)
		{
			this.m_ControllerAnalogActionHandle = value;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00009C44 File Offset: 0x00007E44
		public override string ToString()
		{
			return this.m_ControllerAnalogActionHandle.ToString();
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00009C51 File Offset: 0x00007E51
		public override bool Equals(object other)
		{
			return other is ControllerAnalogActionHandle_t && this == (ControllerAnalogActionHandle_t)other;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00009C6E File Offset: 0x00007E6E
		public override int GetHashCode()
		{
			return this.m_ControllerAnalogActionHandle.GetHashCode();
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00009C7B File Offset: 0x00007E7B
		public static bool operator ==(ControllerAnalogActionHandle_t x, ControllerAnalogActionHandle_t y)
		{
			return x.m_ControllerAnalogActionHandle == y.m_ControllerAnalogActionHandle;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00009C8B File Offset: 0x00007E8B
		public static bool operator !=(ControllerAnalogActionHandle_t x, ControllerAnalogActionHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00009C97 File Offset: 0x00007E97
		public static explicit operator ControllerAnalogActionHandle_t(ulong value)
		{
			return new ControllerAnalogActionHandle_t(value);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00009C9F File Offset: 0x00007E9F
		public static explicit operator ulong(ControllerAnalogActionHandle_t that)
		{
			return that.m_ControllerAnalogActionHandle;
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00009CA7 File Offset: 0x00007EA7
		public bool Equals(ControllerAnalogActionHandle_t other)
		{
			return this.m_ControllerAnalogActionHandle == other.m_ControllerAnalogActionHandle;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00009CB7 File Offset: 0x00007EB7
		public int CompareTo(ControllerAnalogActionHandle_t other)
		{
			return this.m_ControllerAnalogActionHandle.CompareTo(other.m_ControllerAnalogActionHandle);
		}

		// Token: 0x0400077E RID: 1918
		public ulong m_ControllerAnalogActionHandle;
	}
}
