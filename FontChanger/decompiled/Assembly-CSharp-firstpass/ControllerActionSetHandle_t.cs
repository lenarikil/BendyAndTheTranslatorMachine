using System;

namespace Steamworks
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public struct ControllerActionSetHandle_t : IEquatable<ControllerActionSetHandle_t>, IComparable<ControllerActionSetHandle_t>
	{
		// Token: 0x06000776 RID: 1910 RVA: 0x00009BAC File Offset: 0x00007DAC
		public ControllerActionSetHandle_t(ulong value)
		{
			this.m_ControllerActionSetHandle = value;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00009BB5 File Offset: 0x00007DB5
		public override string ToString()
		{
			return this.m_ControllerActionSetHandle.ToString();
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00009BC2 File Offset: 0x00007DC2
		public override bool Equals(object other)
		{
			return other is ControllerActionSetHandle_t && this == (ControllerActionSetHandle_t)other;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00009BDF File Offset: 0x00007DDF
		public override int GetHashCode()
		{
			return this.m_ControllerActionSetHandle.GetHashCode();
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00009BEC File Offset: 0x00007DEC
		public static bool operator ==(ControllerActionSetHandle_t x, ControllerActionSetHandle_t y)
		{
			return x.m_ControllerActionSetHandle == y.m_ControllerActionSetHandle;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00009BFC File Offset: 0x00007DFC
		public static bool operator !=(ControllerActionSetHandle_t x, ControllerActionSetHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00009C08 File Offset: 0x00007E08
		public static explicit operator ControllerActionSetHandle_t(ulong value)
		{
			return new ControllerActionSetHandle_t(value);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00009C10 File Offset: 0x00007E10
		public static explicit operator ulong(ControllerActionSetHandle_t that)
		{
			return that.m_ControllerActionSetHandle;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00009C18 File Offset: 0x00007E18
		public bool Equals(ControllerActionSetHandle_t other)
		{
			return this.m_ControllerActionSetHandle == other.m_ControllerActionSetHandle;
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00009C28 File Offset: 0x00007E28
		public int CompareTo(ControllerActionSetHandle_t other)
		{
			return this.m_ControllerActionSetHandle.CompareTo(other.m_ControllerActionSetHandle);
		}

		// Token: 0x0400077D RID: 1917
		public ulong m_ControllerActionSetHandle;
	}
}
