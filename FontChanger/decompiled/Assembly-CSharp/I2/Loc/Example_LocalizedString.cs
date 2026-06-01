using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000483 RID: 1155
	public class Example_LocalizedString : MonoBehaviour
	{
		// Token: 0x060025FA RID: 9722 RVA: 0x000EE530 File Offset: 0x000EC730
		public void Start()
		{
			Debug.Log(this._MyLocalizedString);
			Debug.Log(LocalizationManager.GetTranslation(this._NormalString, true, 0, true, false, null, null));
			Debug.Log(LocalizationManager.GetTranslation(this._StringWithTermPopup, true, 0, true, false, null, null));
			Debug.Log("Term2");
			Debug.Log(this._MyLocalizedString);
			Debug.Log("Term3");
			LocalizedString localizedString = "Term3";
			localizedString.mRTL_IgnoreArabicFix = true;
			Debug.Log(localizedString);
			LocalizedString localizedString2 = "Term3";
			localizedString2.mRTL_ConvertNumbers = true;
			localizedString2.mRTL_MaxLineLength = 20;
			Debug.Log(localizedString2);
			Debug.Log(localizedString2);
		}

		// Token: 0x04001EC1 RID: 7873
		public LocalizedString _MyLocalizedString;

		// Token: 0x04001EC2 RID: 7874
		public string _NormalString;

		// Token: 0x04001EC3 RID: 7875
		[TermsPopup("")]
		public string _StringWithTermPopup;
	}
}
