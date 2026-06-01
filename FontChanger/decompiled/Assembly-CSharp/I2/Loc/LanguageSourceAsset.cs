using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x0200049C RID: 1180
	[CreateAssetMenu(fileName = "I2Languages", menuName = "I2 Localization/LanguageSource", order = 1)]
	public class LanguageSourceAsset : ScriptableObject
	{
		// Token: 0x04001F0F RID: 7951
		public LanguageSourceData mSource = new LanguageSourceData();
	}
}
