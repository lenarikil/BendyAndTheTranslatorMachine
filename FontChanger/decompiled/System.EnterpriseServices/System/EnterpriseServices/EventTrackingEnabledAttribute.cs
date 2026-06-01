using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x0200001C RID: 28
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(false)]
	public sealed class EventTrackingEnabledAttribute : Attribute
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000022F8 File Offset: 0x000004F8
		public EventTrackingEnabledAttribute()
		{
			this.val = true;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002307 File Offset: 0x00000507
		public EventTrackingEnabledAttribute(bool val)
		{
			this.val = val;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002316 File Offset: 0x00000516
		public bool Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x04000053 RID: 83
		private bool val;
	}
}
