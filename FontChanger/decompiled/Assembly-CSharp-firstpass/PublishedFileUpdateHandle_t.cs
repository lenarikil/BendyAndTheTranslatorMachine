using System;

namespace Steamworks
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public struct PublishedFileUpdateHandle_t : IEquatable<PublishedFileUpdateHandle_t>, IComparable<PublishedFileUpdateHandle_t>
	{
		// Token: 0x0600081E RID: 2078 RVA: 0x0000A50A File Offset: 0x0000870A
		public PublishedFileUpdateHandle_t(ulong value)
		{
			this.m_PublishedFileUpdateHandle = value;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0000A513 File Offset: 0x00008713
		public override string ToString()
		{
			return this.m_PublishedFileUpdateHandle.ToString();
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0000A520 File Offset: 0x00008720
		public override bool Equals(object other)
		{
			return other is PublishedFileUpdateHandle_t && this == (PublishedFileUpdateHandle_t)other;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0000A53D File Offset: 0x0000873D
		public override int GetHashCode()
		{
			return this.m_PublishedFileUpdateHandle.GetHashCode();
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0000A54A File Offset: 0x0000874A
		public static bool operator ==(PublishedFileUpdateHandle_t x, PublishedFileUpdateHandle_t y)
		{
			return x.m_PublishedFileUpdateHandle == y.m_PublishedFileUpdateHandle;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0000A55A File Offset: 0x0000875A
		public static bool operator !=(PublishedFileUpdateHandle_t x, PublishedFileUpdateHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0000A566 File Offset: 0x00008766
		public static explicit operator PublishedFileUpdateHandle_t(ulong value)
		{
			return new PublishedFileUpdateHandle_t(value);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0000A56E File Offset: 0x0000876E
		public static explicit operator ulong(PublishedFileUpdateHandle_t that)
		{
			return that.m_PublishedFileUpdateHandle;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0000A576 File Offset: 0x00008776
		public bool Equals(PublishedFileUpdateHandle_t other)
		{
			return this.m_PublishedFileUpdateHandle == other.m_PublishedFileUpdateHandle;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0000A586 File Offset: 0x00008786
		public int CompareTo(PublishedFileUpdateHandle_t other)
		{
			return this.m_PublishedFileUpdateHandle.CompareTo(other.m_PublishedFileUpdateHandle);
		}

		// Token: 0x04000796 RID: 1942
		public static readonly PublishedFileUpdateHandle_t Invalid = new PublishedFileUpdateHandle_t(ulong.MaxValue);

		// Token: 0x04000797 RID: 1943
		public ulong m_PublishedFileUpdateHandle;
	}
}
