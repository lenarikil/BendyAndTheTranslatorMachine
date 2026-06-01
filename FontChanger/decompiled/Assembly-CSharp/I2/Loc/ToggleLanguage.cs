using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000488 RID: 1160
	public class ToggleLanguage : MonoBehaviour
	{
		// Token: 0x0600260F RID: 9743 RVA: 0x000EEA5C File Offset: 0x000ECC5C
		private void Start()
		{
			base.Invoke("test", 3f);
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x000EEA70 File Offset: 0x000ECC70
		private void test()
		{
			List<string> allLanguages = LocalizationManager.GetAllLanguages(true);
			int num = allLanguages.IndexOf(LocalizationManager.CurrentLanguage);
			if (num >= 0)
			{
				num = (num + 1) % allLanguages.Count;
			}
			base.Invoke("test", 3f);
		}
	}
}
