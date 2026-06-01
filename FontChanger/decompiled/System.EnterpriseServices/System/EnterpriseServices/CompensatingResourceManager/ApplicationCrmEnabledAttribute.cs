using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices.CompensatingResourceManager
{
	// Token: 0x0200006F RID: 111
	[AttributeUsage(AttributeTargets.Assembly)]
	[ComVisible(false)]
	[ProgId("System.EnterpriseServices.Crm.ApplicationCrmEnabledAttribute")]
	public sealed class ApplicationCrmEnabledAttribute : Attribute
	{
		// Token: 0x060001AC RID: 428 RVA: 0x000026ED File Offset: 0x000008ED
		public ApplicationCrmEnabledAttribute()
		{
			this.val = true;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000026FC File Offset: 0x000008FC
		public ApplicationCrmEnabledAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000270B File Offset: 0x0000090B
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x040000B7 RID: 183
		private bool val;
	}
}
