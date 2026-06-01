using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x0200049B RID: 1179
	[AddComponentMenu("I2/Localization/Source")]
	[ExecuteInEditMode]
	public class LanguageSource : MonoBehaviour, ISerializationCallbackReceiver
	{
		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x0600267F RID: 9855 RVA: 0x000F48E0 File Offset: 0x000F2AE0
		// (remove) Token: 0x06002680 RID: 9856 RVA: 0x000F4918 File Offset: 0x000F2B18
		public event Action<LanguageSourceData, bool, string> Event_OnSourceUpdateFromGoogle;

		// Token: 0x06002681 RID: 9857 RVA: 0x000F494D File Offset: 0x000F2B4D
		private void Awake()
		{
			this.mSource.owner = this;
			this.mSource.Awake();
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x000F4966 File Offset: 0x000F2B66
		private void OnDestroy()
		{
			this.NeverDestroy = false;
			if (!this.NeverDestroy)
			{
				this.mSource.OnDestroy();
			}
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000F4984 File Offset: 0x000F2B84
		public string GetSourceName()
		{
			string text = base.gameObject.name;
			Transform transform = base.transform.parent;
			while (transform)
			{
				text = transform.name + "_" + text;
				transform = transform.parent;
			}
			return text;
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000F49CD File Offset: 0x000F2BCD
		public void OnBeforeSerialize()
		{
			this.version = 1;
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000F49D8 File Offset: 0x000F2BD8
		public void OnAfterDeserialize()
		{
			if (this.version == 0 || this.mSource == null)
			{
				this.mSource = new LanguageSourceData();
				this.mSource.owner = this;
				this.mSource.UserAgreesToHaveItOnTheScene = this.UserAgreesToHaveItOnTheScene;
				this.mSource.UserAgreesToHaveItInsideThePluginsFolder = this.UserAgreesToHaveItInsideThePluginsFolder;
				this.mSource.IgnoreDeviceLanguage = this.IgnoreDeviceLanguage;
				this.mSource._AllowUnloadingLanguages = this._AllowUnloadingLanguages;
				this.mSource.CaseInsensitiveTerms = this.CaseInsensitiveTerms;
				this.mSource.OnMissingTranslation = this.OnMissingTranslation;
				this.mSource.mTerm_AppName = this.mTerm_AppName;
				this.mSource.GoogleLiveSyncIsUptoDate = this.GoogleLiveSyncIsUptoDate;
				this.mSource.Google_WebServiceURL = this.Google_WebServiceURL;
				this.mSource.Google_SpreadsheetKey = this.Google_SpreadsheetKey;
				this.mSource.Google_SpreadsheetName = this.Google_SpreadsheetName;
				this.mSource.Google_LastUpdatedVersion = this.Google_LastUpdatedVersion;
				this.mSource.GoogleUpdateFrequency = this.GoogleUpdateFrequency;
				this.mSource.GoogleUpdateDelay = this.GoogleUpdateDelay;
				this.mSource.Event_OnSourceUpdateFromGoogle += this.Event_OnSourceUpdateFromGoogle;
				if (this.mLanguages != null && this.mLanguages.Count > 0)
				{
					this.mSource.mLanguages.Clear();
					this.mSource.mLanguages.AddRange(this.mLanguages);
					this.mLanguages.Clear();
				}
				if (this.Assets != null && this.Assets.Count > 0)
				{
					this.mSource.Assets.Clear();
					this.mSource.Assets.AddRange(this.Assets);
					this.Assets.Clear();
				}
				if (this.mTerms != null && this.mTerms.Count > 0)
				{
					this.mSource.mTerms.Clear();
					for (int i = 0; i < this.mTerms.Count; i++)
					{
						this.mSource.mTerms.Add(this.mTerms[i]);
					}
					this.mTerms.Clear();
				}
				this.version = 1;
				this.Event_OnSourceUpdateFromGoogle = null;
			}
		}

		// Token: 0x04001EFA RID: 7930
		public LanguageSourceData mSource = new LanguageSourceData();

		// Token: 0x04001EFB RID: 7931
		public int version;

		// Token: 0x04001EFC RID: 7932
		public bool NeverDestroy;

		// Token: 0x04001EFD RID: 7933
		public bool UserAgreesToHaveItOnTheScene;

		// Token: 0x04001EFE RID: 7934
		public bool UserAgreesToHaveItInsideThePluginsFolder;

		// Token: 0x04001EFF RID: 7935
		public bool GoogleLiveSyncIsUptoDate = true;

		// Token: 0x04001F00 RID: 7936
		public List<Object> Assets = new List<Object>();

		// Token: 0x04001F01 RID: 7937
		public string Google_WebServiceURL;

		// Token: 0x04001F02 RID: 7938
		public string Google_SpreadsheetKey;

		// Token: 0x04001F03 RID: 7939
		public string Google_SpreadsheetName;

		// Token: 0x04001F04 RID: 7940
		public string Google_LastUpdatedVersion;

		// Token: 0x04001F05 RID: 7941
		public LanguageSourceData.eGoogleUpdateFrequency GoogleUpdateFrequency = LanguageSourceData.eGoogleUpdateFrequency.Weekly;

		// Token: 0x04001F06 RID: 7942
		public float GoogleUpdateDelay = 5f;

		// Token: 0x04001F08 RID: 7944
		public List<LanguageData> mLanguages = new List<LanguageData>();

		// Token: 0x04001F09 RID: 7945
		public bool IgnoreDeviceLanguage;

		// Token: 0x04001F0A RID: 7946
		public LanguageSourceData.eAllowUnloadLanguages _AllowUnloadingLanguages = LanguageSourceData.eAllowUnloadLanguages.OnlyInDevice;

		// Token: 0x04001F0B RID: 7947
		public List<TermData> mTerms = new List<TermData>();

		// Token: 0x04001F0C RID: 7948
		public bool CaseInsensitiveTerms;

		// Token: 0x04001F0D RID: 7949
		public LanguageSourceData.MissingTranslationAction OnMissingTranslation = LanguageSourceData.MissingTranslationAction.Fallback;

		// Token: 0x04001F0E RID: 7950
		public string mTerm_AppName;
	}
}
