using System;

namespace I2.Loc
{
	// Token: 0x020004C1 RID: 1217
	[Serializable]
	public struct LocalizedString
	{
		// Token: 0x060027F4 RID: 10228 RVA: 0x000FB8F5 File Offset: 0x000F9AF5
		public static implicit operator string(LocalizedString s)
		{
			return s.ToString();
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000FB904 File Offset: 0x000F9B04
		public static implicit operator LocalizedString(string term)
		{
			return new LocalizedString
			{
				mTerm = term
			};
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x000FB922 File Offset: 0x000F9B22
		public LocalizedString(LocalizedString str)
		{
			this.mTerm = str.mTerm;
			this.mRTL_IgnoreArabicFix = str.mRTL_IgnoreArabicFix;
			this.mRTL_MaxLineLength = str.mRTL_MaxLineLength;
			this.mRTL_ConvertNumbers = str.mRTL_ConvertNumbers;
			this.m_DontLocalizeParameters = str.m_DontLocalizeParameters;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x000FB960 File Offset: 0x000F9B60
		public override string ToString()
		{
			string translation = LocalizationManager.GetTranslation(this.mTerm, !this.mRTL_IgnoreArabicFix, this.mRTL_MaxLineLength, !this.mRTL_ConvertNumbers, true, null, null);
			LocalizationManager.ApplyLocalizationParams(ref translation, !this.m_DontLocalizeParameters);
			return translation;
		}

		// Token: 0x04001F89 RID: 8073
		public string mTerm;

		// Token: 0x04001F8A RID: 8074
		public bool mRTL_IgnoreArabicFix;

		// Token: 0x04001F8B RID: 8075
		public int mRTL_MaxLineLength;

		// Token: 0x04001F8C RID: 8076
		public bool mRTL_ConvertNumbers;

		// Token: 0x04001F8D RID: 8077
		public bool m_DontLocalizeParameters;
	}
}
