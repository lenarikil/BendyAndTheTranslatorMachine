using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004B7 RID: 1207
	public class TermsPopup : PropertyAttribute
	{
		// Token: 0x060027CF RID: 10191 RVA: 0x000FB0E8 File Offset: 0x000F92E8
		public TermsPopup(string filter = "")
		{
			this.Filter = filter;
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000FB0F7 File Offset: 0x000F92F7
		// (set) Token: 0x060027D1 RID: 10193 RVA: 0x000FB0FF File Offset: 0x000F92FF
		public string Filter { get; private set; }
	}
}
