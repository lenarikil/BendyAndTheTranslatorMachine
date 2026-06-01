using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000482 RID: 1154
	public class Example_ChangeLanguage : MonoBehaviour
	{
		// Token: 0x060025F5 RID: 9717 RVA: 0x000EE4EC File Offset: 0x000EC6EC
		public void SetLanguage_English()
		{
			this.SetLanguage("English");
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000EE4F9 File Offset: 0x000EC6F9
		public void SetLanguage_French()
		{
			this.SetLanguage("French");
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000EE506 File Offset: 0x000EC706
		public void SetLanguage_Spanish()
		{
			this.SetLanguage("Spanish");
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000EE513 File Offset: 0x000EC713
		public void SetLanguage(string LangName)
		{
			if (LocalizationManager.HasLanguage(LangName, true, true, true))
			{
				LocalizationManager.CurrentLanguage = LangName;
			}
		}
	}
}
