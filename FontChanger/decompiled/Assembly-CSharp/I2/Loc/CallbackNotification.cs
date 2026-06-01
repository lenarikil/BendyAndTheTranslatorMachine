using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000481 RID: 1153
	public class CallbackNotification : MonoBehaviour
	{
		// Token: 0x060025F3 RID: 9715 RVA: 0x000EE4A4 File Offset: 0x000EC6A4
		public void OnModifyLocalization()
		{
			if (string.IsNullOrEmpty(Localize.MainTranslation))
			{
				return;
			}
			string translation = LocalizationManager.GetTranslation("Color/Red", true, 0, true, false, null, null);
			Localize.MainTranslation = Localize.MainTranslation.Replace("{PLAYER_COLOR}", translation);
		}
	}
}
