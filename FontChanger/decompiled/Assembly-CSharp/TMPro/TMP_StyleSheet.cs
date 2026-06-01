using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002AC RID: 684
	[Serializable]
	public class TMP_StyleSheet : ScriptableObject
	{
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x000A48E0 File Offset: 0x000A2AE0
		public static TMP_StyleSheet instance
		{
			get
			{
				if (TMP_StyleSheet.s_Instance == null)
				{
					TMP_StyleSheet.s_Instance = TMP_Settings.defaultStyleSheet;
					if (TMP_StyleSheet.s_Instance == null)
					{
						TMP_StyleSheet.s_Instance = Resources.Load("Style Sheets/TMP Default Style Sheet") as TMP_StyleSheet;
					}
					if (TMP_StyleSheet.s_Instance == null)
					{
						return null;
					}
					TMP_StyleSheet.s_Instance.LoadStyleDictionaryInternal();
				}
				return TMP_StyleSheet.s_Instance;
			}
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x000A4943 File Offset: 0x000A2B43
		public static TMP_StyleSheet LoadDefaultStyleSheet()
		{
			return TMP_StyleSheet.instance;
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x000A494A File Offset: 0x000A2B4A
		public static TMP_Style GetStyle(int hashCode)
		{
			return TMP_StyleSheet.instance.GetStyleInternal(hashCode);
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x000A4958 File Offset: 0x000A2B58
		private TMP_Style GetStyleInternal(int hashCode)
		{
			TMP_Style tmp_Style;
			if (this.m_StyleDictionary.TryGetValue(hashCode, out tmp_Style))
			{
				return tmp_Style;
			}
			return null;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x000A4978 File Offset: 0x000A2B78
		public void UpdateStyleDictionaryKey(int old_key, int new_key)
		{
			if (this.m_StyleDictionary.ContainsKey(old_key))
			{
				TMP_Style tmp_Style = this.m_StyleDictionary[old_key];
				this.m_StyleDictionary.Add(new_key, tmp_Style);
				this.m_StyleDictionary.Remove(old_key);
			}
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x000A49BA File Offset: 0x000A2BBA
		public static void RefreshStyles()
		{
			TMP_StyleSheet.s_Instance.LoadStyleDictionaryInternal();
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x000A49C8 File Offset: 0x000A2BC8
		private void LoadStyleDictionaryInternal()
		{
			this.m_StyleDictionary.Clear();
			for (int i = 0; i < this.m_StyleList.Count; i++)
			{
				this.m_StyleList[i].RefreshStyle();
				if (!this.m_StyleDictionary.ContainsKey(this.m_StyleList[i].hashCode))
				{
					this.m_StyleDictionary.Add(this.m_StyleList[i].hashCode, this.m_StyleList[i]);
				}
			}
		}

		// Token: 0x04001900 RID: 6400
		private static TMP_StyleSheet s_Instance;

		// Token: 0x04001901 RID: 6401
		[SerializeField]
		private List<TMP_Style> m_StyleList = new List<TMP_Style>(1);

		// Token: 0x04001902 RID: 6402
		private Dictionary<int, TMP_Style> m_StyleDictionary = new Dictionary<int, TMP_Style>();
	}
}
