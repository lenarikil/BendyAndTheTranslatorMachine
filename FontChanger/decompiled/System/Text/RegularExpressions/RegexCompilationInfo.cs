using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x020001FF RID: 511
	[Serializable]
	public class RegexCompilationInfo
	{
		// Token: 0x06000DEC RID: 3564 RVA: 0x0003A448 File Offset: 0x00038648
		public RegexCompilationInfo(string pattern, RegexOptions options, string name, string fullnamespace, bool ispublic)
			: this(pattern, options, name, fullnamespace, ispublic, Regex.s_defaultMatchTimeout)
		{
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0003A45C File Offset: 0x0003865C
		public RegexCompilationInfo(string pattern, RegexOptions options, string name, string fullnamespace, bool ispublic, TimeSpan matchTimeout)
		{
			this.Pattern = pattern;
			this.Name = name;
			this.Namespace = fullnamespace;
			this.Options = options;
			this.IsPublic = ispublic;
			this.MatchTimeout = matchTimeout;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0003A491 File Offset: 0x00038691
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0003A499 File Offset: 0x00038699
		public bool IsPublic { get; set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0003A4A2 File Offset: 0x000386A2
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x0003A4AA File Offset: 0x000386AA
		public TimeSpan MatchTimeout
		{
			get
			{
				return this._matchTimeout;
			}
			set
			{
				Regex.ValidateMatchTimeout(value);
				this._matchTimeout = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0003A4B9 File Offset: 0x000386B9
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0003A4C1 File Offset: 0x000386C1
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Name");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SR.Format("Argument {0} cannot be zero-length.", "Name"), "Name");
				}
				this._name = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0003A4FA File Offset: 0x000386FA
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x0003A502 File Offset: 0x00038702
		public string Namespace
		{
			get
			{
				return this._nspace;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Namespace");
				}
				this._nspace = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0003A51A File Offset: 0x0003871A
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0003A522 File Offset: 0x00038722
		public RegexOptions Options { get; set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0003A52B File Offset: 0x0003872B
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0003A533 File Offset: 0x00038733
		public string Pattern
		{
			get
			{
				return this._pattern;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Pattern");
				}
				this._pattern = value;
			}
		}

		// Token: 0x040008A3 RID: 2211
		private string _pattern;

		// Token: 0x040008A4 RID: 2212
		private string _name;

		// Token: 0x040008A5 RID: 2213
		private string _nspace;

		// Token: 0x040008A6 RID: 2214
		private TimeSpan _matchTimeout;
	}
}
