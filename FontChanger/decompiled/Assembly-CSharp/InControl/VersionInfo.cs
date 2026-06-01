using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace InControl
{
	// Token: 0x020003D1 RID: 977
	public struct VersionInfo : IComparable<VersionInfo>
	{
		// Token: 0x06002502 RID: 9474 RVA: 0x000DC67B File Offset: 0x000DA87B
		public VersionInfo(int major, int minor, int patch, int build)
		{
			this.Major = major;
			this.Minor = minor;
			this.Patch = patch;
			this.Build = build;
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x000DC69C File Offset: 0x000DA89C
		public static VersionInfo InControlVersion()
		{
			return new VersionInfo
			{
				Major = 1,
				Minor = 7,
				Patch = 1,
				Build = 9323
			};
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000DC6D8 File Offset: 0x000DA8D8
		public static VersionInfo UnityVersion()
		{
			Match match = Regex.Match(Application.unityVersion, "^(\\d+)\\.(\\d+)\\.(\\d+)");
			return new VersionInfo
			{
				Major = Convert.ToInt32(match.Groups[1].Value),
				Minor = Convert.ToInt32(match.Groups[2].Value),
				Patch = Convert.ToInt32(match.Groups[3].Value),
				Build = 0
			};
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x000DC75D File Offset: 0x000DA95D
		public static VersionInfo Min
		{
			get
			{
				return new VersionInfo(int.MinValue, int.MinValue, int.MinValue, int.MinValue);
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x000DC778 File Offset: 0x000DA978
		public static VersionInfo Max
		{
			get
			{
				return new VersionInfo(int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x000DC793 File Offset: 0x000DA993
		public VersionInfo Next
		{
			get
			{
				return new VersionInfo(this.Major, this.Minor, this.Patch, this.Build + 1);
			}
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000DC7B4 File Offset: 0x000DA9B4
		public int CompareTo(VersionInfo other)
		{
			if (this.Major < other.Major)
			{
				return -1;
			}
			if (this.Major > other.Major)
			{
				return 1;
			}
			if (this.Minor < other.Minor)
			{
				return -1;
			}
			if (this.Minor > other.Minor)
			{
				return 1;
			}
			if (this.Patch < other.Patch)
			{
				return -1;
			}
			if (this.Patch > other.Patch)
			{
				return 1;
			}
			if (this.Build < other.Build)
			{
				return -1;
			}
			if (this.Build > other.Build)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000DC842 File Offset: 0x000DAA42
		public static bool operator ==(VersionInfo a, VersionInfo b)
		{
			return a.CompareTo(b) == 0;
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000DC84F File Offset: 0x000DAA4F
		public static bool operator !=(VersionInfo a, VersionInfo b)
		{
			return a.CompareTo(b) != 0;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000DC85C File Offset: 0x000DAA5C
		public static bool operator <=(VersionInfo a, VersionInfo b)
		{
			return a.CompareTo(b) <= 0;
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000DC86C File Offset: 0x000DAA6C
		public static bool operator >=(VersionInfo a, VersionInfo b)
		{
			return a.CompareTo(b) >= 0;
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x000DC87C File Offset: 0x000DAA7C
		public static bool operator <(VersionInfo a, VersionInfo b)
		{
			return a.CompareTo(b) < 0;
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x000DC889 File Offset: 0x000DAA89
		public static bool operator >(VersionInfo a, VersionInfo b)
		{
			return a.CompareTo(b) > 0;
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x000DC896 File Offset: 0x000DAA96
		public override bool Equals(object other)
		{
			return other is VersionInfo && this == (VersionInfo)other;
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x000DC8B3 File Offset: 0x000DAAB3
		public override int GetHashCode()
		{
			return this.Major.GetHashCode() ^ this.Minor.GetHashCode() ^ this.Patch.GetHashCode() ^ this.Build.GetHashCode();
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x000DC8E4 File Offset: 0x000DAAE4
		public override string ToString()
		{
			if (this.Build == 0)
			{
				return string.Format("{0}.{1}.{2}", this.Major, this.Minor, this.Patch);
			}
			return string.Format("{0}.{1}.{2} build {3}", new object[] { this.Major, this.Minor, this.Patch, this.Build });
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x000DC970 File Offset: 0x000DAB70
		public string ToShortString()
		{
			if (this.Build == 0)
			{
				return string.Format("{0}.{1}.{2}", this.Major, this.Minor, this.Patch);
			}
			return string.Format("{0}.{1}.{2}b{3}", new object[] { this.Major, this.Minor, this.Patch, this.Build });
		}

		// Token: 0x04001E9E RID: 7838
		public int Major;

		// Token: 0x04001E9F RID: 7839
		public int Minor;

		// Token: 0x04001EA0 RID: 7840
		public int Patch;

		// Token: 0x04001EA1 RID: 7841
		public int Build;
	}
}
