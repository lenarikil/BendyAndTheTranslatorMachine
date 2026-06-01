using System;

namespace System.Xml.Serialization
{
	// Token: 0x020002B0 RID: 688
	[AttributeUsage(AttributeTargets.Field)]
	public class SoapEnumAttribute : Attribute
	{
		// Token: 0x060019EE RID: 6638 RVA: 0x000021EA File Offset: 0x000003EA
		public SoapEnumAttribute()
		{
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00094D27 File Offset: 0x00092F27
		public SoapEnumAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x00094D36 File Offset: 0x00092F36
		// (set) Token: 0x060019F1 RID: 6641 RVA: 0x00094D4C File Offset: 0x00092F4C
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x04001950 RID: 6480
		private string name;
	}
}
