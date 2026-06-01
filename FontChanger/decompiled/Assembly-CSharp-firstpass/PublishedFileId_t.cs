using System;

namespace Steamworks
{
	// Token: 0x02000152 RID: 338
	[Serializable]
	public struct PublishedFileId_t : IEquatable<PublishedFileId_t>, IComparable<PublishedFileId_t>
	{
		// Token: 0x06000813 RID: 2067 RVA: 0x0000A46D File Offset: 0x0000866D
		public PublishedFileId_t(ulong value)
		{
			this.m_PublishedFileId = value;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0000A476 File Offset: 0x00008676
		public override string ToString()
		{
			return this.m_PublishedFileId.ToString();
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0000A483 File Offset: 0x00008683
		public override bool Equals(object other)
		{
			return other is PublishedFileId_t && this == (PublishedFileId_t)other;
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0000A4A0 File Offset: 0x000086A0
		public override int GetHashCode()
		{
			return this.m_PublishedFileId.GetHashCode();
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0000A4AD File Offset: 0x000086AD
		public static bool operator ==(PublishedFileId_t x, PublishedFileId_t y)
		{
			return x.m_PublishedFileId == y.m_PublishedFileId;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0000A4BD File Offset: 0x000086BD
		public static bool operator !=(PublishedFileId_t x, PublishedFileId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0000A4C9 File Offset: 0x000086C9
		public static explicit operator PublishedFileId_t(ulong value)
		{
			return new PublishedFileId_t(value);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0000A4D1 File Offset: 0x000086D1
		public static explicit operator ulong(PublishedFileId_t that)
		{
			return that.m_PublishedFileId;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0000A4D9 File Offset: 0x000086D9
		public bool Equals(PublishedFileId_t other)
		{
			return this.m_PublishedFileId == other.m_PublishedFileId;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0000A4E9 File Offset: 0x000086E9
		public int CompareTo(PublishedFileId_t other)
		{
			return this.m_PublishedFileId.CompareTo(other.m_PublishedFileId);
		}

		// Token: 0x04000794 RID: 1940
		public static readonly PublishedFileId_t Invalid = new PublishedFileId_t(0UL);

		// Token: 0x04000795 RID: 1941
		public ulong m_PublishedFileId;
	}
}
