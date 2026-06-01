using System;

namespace Steamworks
{
	// Token: 0x0200015A RID: 346
	[Serializable]
	public struct ManifestId_t : IEquatable<ManifestId_t>, IComparable<ManifestId_t>
	{
		// Token: 0x0600086A RID: 2154 RVA: 0x0000A948 File Offset: 0x00008B48
		public ManifestId_t(ulong value)
		{
			this.m_ManifestId = value;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0000A951 File Offset: 0x00008B51
		public override string ToString()
		{
			return this.m_ManifestId.ToString();
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0000A95E File Offset: 0x00008B5E
		public override bool Equals(object other)
		{
			return other is ManifestId_t && this == (ManifestId_t)other;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0000A97B File Offset: 0x00008B7B
		public override int GetHashCode()
		{
			return this.m_ManifestId.GetHashCode();
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0000A988 File Offset: 0x00008B88
		public static bool operator ==(ManifestId_t x, ManifestId_t y)
		{
			return x.m_ManifestId == y.m_ManifestId;
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0000A998 File Offset: 0x00008B98
		public static bool operator !=(ManifestId_t x, ManifestId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		public static explicit operator ManifestId_t(ulong value)
		{
			return new ManifestId_t(value);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0000A9AC File Offset: 0x00008BAC
		public static explicit operator ulong(ManifestId_t that)
		{
			return that.m_ManifestId;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0000A9B4 File Offset: 0x00008BB4
		public bool Equals(ManifestId_t other)
		{
			return this.m_ManifestId == other.m_ManifestId;
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0000A9C4 File Offset: 0x00008BC4
		public int CompareTo(ManifestId_t other)
		{
			return this.m_ManifestId.CompareTo(other.m_ManifestId);
		}

		// Token: 0x040007A3 RID: 1955
		public static readonly ManifestId_t Invalid = new ManifestId_t(0UL);

		// Token: 0x040007A4 RID: 1956
		public ulong m_ManifestId;
	}
}
