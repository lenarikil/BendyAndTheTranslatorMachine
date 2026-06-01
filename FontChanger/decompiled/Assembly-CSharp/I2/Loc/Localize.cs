using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc
{
	// Token: 0x020004A0 RID: 1184
	[AddComponentMenu("I2/Localization/I2 Localize")]
	public class Localize : MonoBehaviour
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x000F77B4 File Offset: 0x000F59B4
		// (set) Token: 0x060026DF RID: 9951 RVA: 0x000F77BC File Offset: 0x000F59BC
		public string Term
		{
			get
			{
				return this.mTerm;
			}
			set
			{
				this.SetTerm(value);
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x000F77C5 File Offset: 0x000F59C5
		// (set) Token: 0x060026E1 RID: 9953 RVA: 0x000F77CD File Offset: 0x000F59CD
		public string SecondaryTerm
		{
			get
			{
				return this.mTermSecondary;
			}
			set
			{
				this.SetTerm(null, value);
			}
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x000F77D7 File Offset: 0x000F59D7
		private void Awake()
		{
			this.UpdateAssetDictionary();
			this.FindTarget();
			if (this.LocalizeOnAwake)
			{
				this.OnLocalize(false);
			}
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x000F77F5 File Offset: 0x000F59F5
		private void OnEnable()
		{
			this.OnLocalize(false);
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x000F77FE File Offset: 0x000F59FE
		public bool HasCallback()
		{
			return this.LocalizeCallBack.HasCallback() || this.LocalizeEvent.GetPersistentEventCount() > 0;
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x000F7820 File Offset: 0x000F5A20
		public void OnLocalize(bool Force = false)
		{
			if (!Force && (!base.enabled || base.gameObject == null || !base.gameObject.activeInHierarchy))
			{
				return;
			}
			if (string.IsNullOrEmpty(LocalizationManager.CurrentLanguage))
			{
				return;
			}
			if (!this.AlwaysForceLocalize && !Force && !this.HasCallback() && this.LastLocalizedLanguage == LocalizationManager.CurrentLanguage)
			{
				return;
			}
			this.LastLocalizedLanguage = LocalizationManager.CurrentLanguage;
			if (string.IsNullOrEmpty(this.FinalTerm) || string.IsNullOrEmpty(this.FinalSecondaryTerm))
			{
				this.GetFinalTerms(out this.FinalTerm, out this.FinalSecondaryTerm);
			}
			bool flag = I2Utils.IsPlaying() && this.HasCallback();
			if (!flag && string.IsNullOrEmpty(this.FinalTerm) && string.IsNullOrEmpty(this.FinalSecondaryTerm))
			{
				return;
			}
			Localize.CallBackTerm = this.FinalTerm;
			Localize.CallBackSecondaryTerm = this.FinalSecondaryTerm;
			Localize.MainTranslation = ((string.IsNullOrEmpty(this.FinalTerm) || this.FinalTerm == "-") ? null : LocalizationManager.GetTranslation(this.FinalTerm, false, 0, true, false, null, null));
			Localize.SecondaryTranslation = ((string.IsNullOrEmpty(this.FinalSecondaryTerm) || this.FinalSecondaryTerm == "-") ? null : LocalizationManager.GetTranslation(this.FinalSecondaryTerm, false, 0, true, false, null, null));
			if (!flag && string.IsNullOrEmpty(this.FinalTerm) && string.IsNullOrEmpty(Localize.SecondaryTranslation))
			{
				return;
			}
			Localize.CurrentLocalizeComponent = this;
			this.LocalizeCallBack.Execute(this);
			this.LocalizeEvent.Invoke();
			LocalizationManager.ApplyLocalizationParams(ref Localize.MainTranslation, base.gameObject, this.AllowLocalizedParameters);
			if (!this.FindTarget())
			{
				return;
			}
			bool flag2 = LocalizationManager.IsRight2Left && !this.IgnoreRTL;
			if (Localize.MainTranslation != null)
			{
				switch (this.PrimaryTermModifier)
				{
				case Localize.TermModification.ToUpper:
					Localize.MainTranslation = Localize.MainTranslation.ToUpper();
					break;
				case Localize.TermModification.ToLower:
					Localize.MainTranslation = Localize.MainTranslation.ToLower();
					break;
				case Localize.TermModification.ToUpperFirst:
					Localize.MainTranslation = GoogleTranslation.UppercaseFirst(Localize.MainTranslation);
					break;
				case Localize.TermModification.ToTitle:
					Localize.MainTranslation = GoogleTranslation.TitleCase(Localize.MainTranslation);
					break;
				}
				if (!string.IsNullOrEmpty(this.TermPrefix))
				{
					Localize.MainTranslation = (flag2 ? (Localize.MainTranslation + this.TermPrefix) : (this.TermPrefix + Localize.MainTranslation));
				}
				if (!string.IsNullOrEmpty(this.TermSuffix))
				{
					Localize.MainTranslation = (flag2 ? (this.TermSuffix + Localize.MainTranslation) : (Localize.MainTranslation + this.TermSuffix));
				}
				if (this.AddSpacesToJoinedLanguages && LocalizationManager.HasJoinedWords && !string.IsNullOrEmpty(Localize.MainTranslation))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(Localize.MainTranslation[0]);
					int i = 1;
					int length = Localize.MainTranslation.Length;
					while (i < length)
					{
						stringBuilder.Append(' ');
						stringBuilder.Append(Localize.MainTranslation[i]);
						i++;
					}
					Localize.MainTranslation = stringBuilder.ToString();
				}
				if (flag2 && this.mLocalizeTarget.AllowMainTermToBeRTL() && !string.IsNullOrEmpty(Localize.MainTranslation))
				{
					Localize.MainTranslation = LocalizationManager.ApplyRTLfix(Localize.MainTranslation, this.MaxCharactersInRTL, this.IgnoreNumbersInRTL);
				}
			}
			if (Localize.SecondaryTranslation != null)
			{
				switch (this.SecondaryTermModifier)
				{
				case Localize.TermModification.ToUpper:
					Localize.SecondaryTranslation = Localize.SecondaryTranslation.ToUpper();
					break;
				case Localize.TermModification.ToLower:
					Localize.SecondaryTranslation = Localize.SecondaryTranslation.ToLower();
					break;
				case Localize.TermModification.ToUpperFirst:
					Localize.SecondaryTranslation = GoogleTranslation.UppercaseFirst(Localize.SecondaryTranslation);
					break;
				case Localize.TermModification.ToTitle:
					Localize.SecondaryTranslation = GoogleTranslation.TitleCase(Localize.SecondaryTranslation);
					break;
				}
				if (flag2 && this.mLocalizeTarget.AllowSecondTermToBeRTL() && !string.IsNullOrEmpty(Localize.SecondaryTranslation))
				{
					Localize.SecondaryTranslation = LocalizationManager.ApplyRTLfix(Localize.SecondaryTranslation);
				}
			}
			if (LocalizationManager.HighlightLocalizedTargets)
			{
				Localize.MainTranslation = "LOC:" + this.FinalTerm;
			}
			this.mLocalizeTarget.DoLocalize(this, Localize.MainTranslation, Localize.SecondaryTranslation);
			Localize.CurrentLocalizeComponent = null;
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x000F7C3C File Offset: 0x000F5E3C
		public bool FindTarget()
		{
			if (this.mLocalizeTarget != null && this.mLocalizeTarget.IsValid(this))
			{
				return true;
			}
			if (this.mLocalizeTarget != null)
			{
				Object.DestroyImmediate(this.mLocalizeTarget);
				this.mLocalizeTarget = null;
				this.mLocalizeTargetName = null;
			}
			if (!string.IsNullOrEmpty(this.mLocalizeTargetName))
			{
				foreach (ILocalizeTargetDescriptor localizeTargetDescriptor in LocalizationManager.mLocalizeTargets)
				{
					if (this.mLocalizeTargetName == localizeTargetDescriptor.GetTargetType().ToString())
					{
						if (localizeTargetDescriptor.CanLocalize(this))
						{
							this.mLocalizeTarget = localizeTargetDescriptor.CreateTarget(this);
						}
						if (this.mLocalizeTarget != null)
						{
							return true;
						}
					}
				}
			}
			foreach (ILocalizeTargetDescriptor localizeTargetDescriptor2 in LocalizationManager.mLocalizeTargets)
			{
				if (localizeTargetDescriptor2.CanLocalize(this))
				{
					this.mLocalizeTarget = localizeTargetDescriptor2.CreateTarget(this);
					this.mLocalizeTargetName = localizeTargetDescriptor2.GetTargetType().ToString();
					if (this.mLocalizeTarget != null)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x000F7D94 File Offset: 0x000F5F94
		public void GetFinalTerms(out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = string.Empty;
			secondaryTerm = string.Empty;
			if (!this.FindTarget())
			{
				return;
			}
			if (this.mLocalizeTarget != null)
			{
				this.mLocalizeTarget.GetFinalTerms(this, this.mTerm, this.mTermSecondary, out primaryTerm, out secondaryTerm);
				primaryTerm = I2Utils.RemoveNonASCII(primaryTerm, false);
			}
			if (!string.IsNullOrEmpty(this.mTerm))
			{
				primaryTerm = this.mTerm;
			}
			if (!string.IsNullOrEmpty(this.mTermSecondary))
			{
				secondaryTerm = this.mTermSecondary;
			}
			if (primaryTerm != null)
			{
				primaryTerm = primaryTerm.Trim();
			}
			if (secondaryTerm != null)
			{
				secondaryTerm = secondaryTerm.Trim();
			}
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x000F7E30 File Offset: 0x000F6030
		public string GetMainTargetsText()
		{
			string text = null;
			string text2 = null;
			if (this.mLocalizeTarget != null)
			{
				this.mLocalizeTarget.GetFinalTerms(this, null, null, out text, out text2);
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return this.mTerm;
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x000F7E71 File Offset: 0x000F6071
		public void SetFinalTerms(string Main, string Secondary, out string primaryTerm, out string secondaryTerm, bool RemoveNonASCII)
		{
			primaryTerm = (RemoveNonASCII ? I2Utils.RemoveNonASCII(Main, false) : Main);
			secondaryTerm = Secondary;
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x000F7E88 File Offset: 0x000F6088
		public void SetTerm(string primary)
		{
			if (!string.IsNullOrEmpty(primary))
			{
				this.mTerm = primary;
				this.FinalTerm = primary;
			}
			this.OnLocalize(true);
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000F7EB4 File Offset: 0x000F60B4
		public void SetTerm(string primary, string secondary)
		{
			if (!string.IsNullOrEmpty(primary))
			{
				this.mTerm = primary;
				this.FinalTerm = primary;
			}
			this.mTermSecondary = secondary;
			this.FinalSecondaryTerm = secondary;
			this.OnLocalize(true);
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x000F7EF0 File Offset: 0x000F60F0
		internal T GetSecondaryTranslatedObj<T>(ref string mainTranslation, ref string secondaryTranslation) where T : Object
		{
			string text;
			string text2;
			this.DeserializeTranslation(mainTranslation, out text, out text2);
			T t = default(T);
			if (!string.IsNullOrEmpty(text2))
			{
				t = this.GetObject<T>(text2);
				if (t != null)
				{
					mainTranslation = text;
					secondaryTranslation = text2;
				}
			}
			if (t == null)
			{
				t = this.GetObject<T>(secondaryTranslation);
			}
			return t;
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000F7F50 File Offset: 0x000F6150
		public void UpdateAssetDictionary()
		{
			this.TranslatedObjects.RemoveAll((Object x) => x == null);
			this.mAssetDictionary = this.TranslatedObjects.Distinct<Object>().ToDictionary<Object, string>((Object o) => o.name);
			this.mAssetDictionary = (from o in this.TranslatedObjects.Distinct<Object>()
				group o by o.name).ToDictionary<IGrouping<string, Object>, string, Object>((IGrouping<string, Object> g) => g.Key, (IGrouping<string, Object> g) => g.First<Object>());
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000F8038 File Offset: 0x000F6238
		internal T GetObject<T>(string Translation) where T : Object
		{
			if (string.IsNullOrEmpty(Translation))
			{
				return default(T);
			}
			return this.GetTranslatedObject<T>(Translation);
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000F805E File Offset: 0x000F625E
		private T GetTranslatedObject<T>(string Translation) where T : Object
		{
			return this.FindTranslatedObject<T>(Translation);
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000F8068 File Offset: 0x000F6268
		private void DeserializeTranslation(string translation, out string value, out string secondary)
		{
			if (!string.IsNullOrEmpty(translation) && translation.Length > 1 && translation[0] == '[')
			{
				int num = translation.IndexOf(']');
				if (num > 0)
				{
					secondary = translation.Substring(1, num - 1);
					value = translation.Substring(num + 1);
					return;
				}
			}
			value = translation;
			secondary = string.Empty;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000F80C0 File Offset: 0x000F62C0
		public T FindTranslatedObject<T>(string value) where T : Object
		{
			if (string.IsNullOrEmpty(value))
			{
				T t = default(T);
				return t;
			}
			if (this.mAssetDictionary == null || this.mAssetDictionary.Count != this.TranslatedObjects.Count)
			{
				this.UpdateAssetDictionary();
			}
			foreach (KeyValuePair<string, Object> keyValuePair in this.mAssetDictionary)
			{
				if (keyValuePair.Value is T && value.EndsWith(keyValuePair.Key, StringComparison.OrdinalIgnoreCase) && string.Compare(value, keyValuePair.Key, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return (T)((object)keyValuePair.Value);
				}
			}
			T t2 = LocalizationManager.FindAsset(value) as T;
			if (t2)
			{
				return t2;
			}
			return ResourceManager.pInstance.GetAsset<T>(value);
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x000F81B0 File Offset: 0x000F63B0
		public bool HasTranslatedObject(Object Obj)
		{
			return this.TranslatedObjects.Contains(Obj) || ResourceManager.pInstance.HasAsset(Obj);
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000F81CD File Offset: 0x000F63CD
		public void AddTranslatedObject(Object Obj)
		{
			if (this.TranslatedObjects.Contains(Obj))
			{
				return;
			}
			this.TranslatedObjects.Add(Obj);
			this.UpdateAssetDictionary();
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000F81F0 File Offset: 0x000F63F0
		public void SetGlobalLanguage(string Language)
		{
			LocalizationManager.CurrentLanguage = Language;
		}

		// Token: 0x04001F2E RID: 7982
		public string mTerm = string.Empty;

		// Token: 0x04001F2F RID: 7983
		public string mTermSecondary = string.Empty;

		// Token: 0x04001F30 RID: 7984
		[NonSerialized]
		public string FinalTerm;

		// Token: 0x04001F31 RID: 7985
		[NonSerialized]
		public string FinalSecondaryTerm;

		// Token: 0x04001F32 RID: 7986
		public Localize.TermModification PrimaryTermModifier;

		// Token: 0x04001F33 RID: 7987
		public Localize.TermModification SecondaryTermModifier;

		// Token: 0x04001F34 RID: 7988
		public string TermPrefix;

		// Token: 0x04001F35 RID: 7989
		public string TermSuffix;

		// Token: 0x04001F36 RID: 7990
		public bool LocalizeOnAwake = true;

		// Token: 0x04001F37 RID: 7991
		private string LastLocalizedLanguage;

		// Token: 0x04001F38 RID: 7992
		public bool IgnoreRTL;

		// Token: 0x04001F39 RID: 7993
		public int MaxCharactersInRTL;

		// Token: 0x04001F3A RID: 7994
		public bool IgnoreNumbersInRTL = true;

		// Token: 0x04001F3B RID: 7995
		public bool CorrectAlignmentForRTL = true;

		// Token: 0x04001F3C RID: 7996
		public bool AddSpacesToJoinedLanguages;

		// Token: 0x04001F3D RID: 7997
		public bool AllowLocalizedParameters = true;

		// Token: 0x04001F3E RID: 7998
		public List<Object> TranslatedObjects = new List<Object>();

		// Token: 0x04001F3F RID: 7999
		[NonSerialized]
		public Dictionary<string, Object> mAssetDictionary = new Dictionary<string, Object>(StringComparer.Ordinal);

		// Token: 0x04001F40 RID: 8000
		public UnityEvent LocalizeEvent = new UnityEvent();

		// Token: 0x04001F41 RID: 8001
		public static string MainTranslation;

		// Token: 0x04001F42 RID: 8002
		public static string SecondaryTranslation;

		// Token: 0x04001F43 RID: 8003
		public static string CallBackTerm;

		// Token: 0x04001F44 RID: 8004
		public static string CallBackSecondaryTerm;

		// Token: 0x04001F45 RID: 8005
		public static Localize CurrentLocalizeComponent;

		// Token: 0x04001F46 RID: 8006
		public bool AlwaysForceLocalize;

		// Token: 0x04001F47 RID: 8007
		[SerializeField]
		public EventCallback LocalizeCallBack = new EventCallback();

		// Token: 0x04001F48 RID: 8008
		public bool mGUI_ShowReferences;

		// Token: 0x04001F49 RID: 8009
		public bool mGUI_ShowTems = true;

		// Token: 0x04001F4A RID: 8010
		public bool mGUI_ShowCallback;

		// Token: 0x04001F4B RID: 8011
		public ILocalizeTarget mLocalizeTarget;

		// Token: 0x04001F4C RID: 8012
		public string mLocalizeTargetName;

		// Token: 0x02000631 RID: 1585
		public enum TermModification
		{
			// Token: 0x040031CA RID: 12746
			DontModify,
			// Token: 0x040031CB RID: 12747
			ToUpper,
			// Token: 0x040031CC RID: 12748
			ToLower,
			// Token: 0x040031CD RID: 12749
			ToUpperFirst,
			// Token: 0x040031CE RID: 12750
			ToTitle
		}
	}
}
