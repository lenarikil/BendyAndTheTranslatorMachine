using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000020 RID: 32
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(false)]
	public sealed class IISIntrinsicsAttribute : Attribute
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00002335 File Offset: 0x00000535
		public IISIntrinsicsAttribute()
		{
			this.val = true;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002344 File Offset: 0x00000544
		public IISIntrinsicsAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002353 File Offset: 0x00000553
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x04000055 RID: 85
		private bool val;
	}
}
