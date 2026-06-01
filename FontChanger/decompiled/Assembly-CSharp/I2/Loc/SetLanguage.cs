using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004CC RID: 1228
	[AddComponentMenu("I2/Localization/SetLanguage Button")]
	public class SetLanguage : MonoBehaviour
	{
		// Token: 0x06002818 RID: 10264 RVA: 0x000FD28E File Offset: 0x000FB48E
		private void OnClick()
		{
			this.ApplyLanguage();
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x000FD296 File Offset: 0x000FB496
		public void ApplyLanguage()
		{
			if (LocalizationManager.HasLanguage(this._Language, true, true, true))
			{
				LocalizationManager.CurrentLanguage = this._Language;
			}
		}

		// Token: 0x04001FEE RID: 8174
		public string _Language;
	}
}
