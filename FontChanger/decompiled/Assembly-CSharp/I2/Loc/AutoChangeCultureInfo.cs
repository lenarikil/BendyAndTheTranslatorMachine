using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004B8 RID: 1208
	public class AutoChangeCultureInfo : MonoBehaviour
	{
		// Token: 0x060027D2 RID: 10194 RVA: 0x000FB108 File Offset: 0x000F9308
		public void Start()
		{
			LocalizationManager.EnableChangingCultureInfo(true);
		}
	}
}
