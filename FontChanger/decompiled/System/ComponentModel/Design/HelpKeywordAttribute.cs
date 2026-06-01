using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000454 RID: 1108
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class HelpKeywordAttribute : Attribute
	{
		// Token: 0x060023F4 RID: 9204 RVA: 0x00003D9F File Offset: 0x00001F9F
		public HelpKeywordAttribute()
		{
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x00081825 File Offset: 0x0007FA25
		public HelpKeywordAttribute(string keyword)
		{
			if (keyword == null)
			{
				throw new ArgumentNullException("keyword");
			}
			this.HelpKeyword = keyword;
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x00081842 File Offset: 0x0007FA42
		public HelpKeywordAttribute(Type t)
		{
			if (t == null)
			{
				throw new ArgumentNullException("t");
			}
			this.HelpKeyword = t.FullName;
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x0008186A File Offset: 0x0007FA6A
		public string HelpKeyword { get; }

		// Token: 0x060023F8 RID: 9208 RVA: 0x00081872 File Offset: 0x0007FA72
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is HelpKeywordAttribute && ((HelpKeywordAttribute)obj).HelpKeyword == this.HelpKeyword);
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x0008189D File Offset: 0x0007FA9D
		public override bool IsDefaultAttribute()
		{
			return this.Equals(HelpKeywordAttribute.Default);
		}

		// Token: 0x040010CB RID: 4299
		public static readonly HelpKeywordAttribute Default = new HelpKeywordAttribute();
	}
}
