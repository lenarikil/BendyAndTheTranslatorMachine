using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000016 RID: 22
	[ComVisible(false)]
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class COMTIIntrinsicsAttribute : Attribute
	{
		// Token: 0x0600003B RID: 59 RVA: 0x000021E8 File Offset: 0x000003E8
		public COMTIIntrinsicsAttribute()
		{
			this.val = false;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000021F7 File Offset: 0x000003F7
		public COMTIIntrinsicsAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002206 File Offset: 0x00000406
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x0400004A RID: 74
		private bool val;
	}
}
