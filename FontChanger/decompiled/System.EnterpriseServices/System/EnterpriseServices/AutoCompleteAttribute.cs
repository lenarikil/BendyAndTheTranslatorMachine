using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000012 RID: 18
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(false)]
	public sealed class AutoCompleteAttribute : Attribute
	{
		// Token: 0x06000035 RID: 53 RVA: 0x000021BA File Offset: 0x000003BA
		public AutoCompleteAttribute()
		{
			this.val = true;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000021C9 File Offset: 0x000003C9
		public AutoCompleteAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000021D8 File Offset: 0x000003D8
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x04000045 RID: 69
		private bool val;
	}
}
