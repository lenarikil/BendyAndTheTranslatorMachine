using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004B6 RID: 1206
	[Serializable]
	public class TermData
	{
		// Token: 0x060027C5 RID: 10181 RVA: 0x000FAE78 File Offset: 0x000F9078
		public string GetTranslation(int idx, string specialization = null, bool editMode = false)
		{
			string text = this.Languages[idx];
			if (text != null)
			{
				text = SpecializationManager.GetSpecializedText(text, specialization);
				if (!editMode)
				{
					text = text.Replace("[i2nt]", "").Replace("[/i2nt]", "");
				}
			}
			return text;
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x000FAEBD File Offset: 0x000F90BD
		public void SetTranslation(int idx, string translation, string specialization = null)
		{
			this.Languages[idx] = SpecializationManager.SetSpecializedText(this.Languages[idx], translation, specialization);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x000FAED8 File Offset: 0x000F90D8
		public void RemoveSpecialization(string specialization)
		{
			for (int i = 0; i < this.Languages.Length; i++)
			{
				this.RemoveSpecialization(i, specialization);
			}
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x000FAF00 File Offset: 0x000F9100
		public void RemoveSpecialization(int idx, string specialization)
		{
			string text = this.Languages[idx];
			if (specialization == "Any" || !text.Contains("[i2s_" + specialization + "]"))
			{
				return;
			}
			Dictionary<string, string> specializations = SpecializationManager.GetSpecializations(text, null);
			specializations.Remove(specialization);
			this.Languages[idx] = SpecializationManager.SetSpecializedText(specializations);
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x000FAF5A File Offset: 0x000F915A
		public bool IsAutoTranslated(int idx, bool IsTouch)
		{
			return (this.Flags[idx] & 2) > 0;
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x000FAF6C File Offset: 0x000F916C
		public void Validate()
		{
			int num = Mathf.Max(this.Languages.Length, this.Flags.Length);
			if (this.Languages.Length != num)
			{
				Array.Resize<string>(ref this.Languages, num);
			}
			if (this.Flags.Length != num)
			{
				Array.Resize<byte>(ref this.Flags, num);
			}
			if (this.Languages_Touch != null)
			{
				for (int i = 0; i < Mathf.Min(this.Languages_Touch.Length, num); i++)
				{
					if (string.IsNullOrEmpty(this.Languages[i]) && !string.IsNullOrEmpty(this.Languages_Touch[i]))
					{
						this.Languages[i] = this.Languages_Touch[i];
						this.Languages_Touch[i] = null;
					}
				}
				this.Languages_Touch = null;
			}
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x000FB01C File Offset: 0x000F921C
		public bool IsTerm(string name, bool allowCategoryMistmatch)
		{
			if (!allowCategoryMistmatch)
			{
				return name == this.Term;
			}
			return name == LanguageSourceData.GetKeyFromFullTerm(this.Term, false);
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x000FB040 File Offset: 0x000F9240
		public bool HasSpecializations()
		{
			for (int i = 0; i < this.Languages.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.Languages[i]) && this.Languages[i].Contains("[i2s_"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x000FB088 File Offset: 0x000F9288
		public List<string> GetAllSpecializations()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < this.Languages.Length; i++)
			{
				SpecializationManager.AppendSpecializations(this.Languages[i], list);
			}
			return list;
		}

		// Token: 0x04001F7F RID: 8063
		public string Term = string.Empty;

		// Token: 0x04001F80 RID: 8064
		public eTermType TermType;

		// Token: 0x04001F81 RID: 8065
		public string Description;

		// Token: 0x04001F82 RID: 8066
		public string[] Languages = new string[0];

		// Token: 0x04001F83 RID: 8067
		public byte[] Flags = new byte[0];

		// Token: 0x04001F84 RID: 8068
		[SerializeField]
		private string[] Languages_Touch;
	}
}
