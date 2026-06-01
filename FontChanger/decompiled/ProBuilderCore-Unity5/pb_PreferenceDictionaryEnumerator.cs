using System;
using System.Collections;

namespace ProBuilder2.Common
{
	// Token: 0x02000039 RID: 57
	public class pb_PreferenceDictionaryEnumerator : IEnumerator
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0001762C File Offset: 0x00015A2C
		public pb_PreferenceDictionaryEnumerator(pb_PreferenceDictionary dictionary)
		{
			this.m_Preferences = dictionary;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00017642 File Offset: 0x00015A42
		public bool MoveNext()
		{
			this.m_Position++;
			return this.m_Position < this.m_Preferences.Length;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00017665 File Offset: 0x00015A65
		public void Reset()
		{
			this.m_Position = -1;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0001766E File Offset: 0x00015A6E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00017678 File Offset: 0x00015A78
		public IEnumerable Current
		{
			get
			{
				if (this.m_Position == 0)
				{
					return this.m_Preferences.GetBoolDictionary();
				}
				if (this.m_Position == 1)
				{
					return this.m_Preferences.GetIntDictionary();
				}
				if (this.m_Position == 2)
				{
					return this.m_Preferences.GetFloatDictionary();
				}
				if (this.m_Position == 3)
				{
					return this.m_Preferences.GetStringDictionary();
				}
				if (this.m_Position == 4)
				{
					return this.m_Preferences.GetColorDictionary();
				}
				if (this.m_Position == 5)
				{
					return this.m_Preferences.GetMaterialDictionary();
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000163 RID: 355
		private int m_Position = -1;

		// Token: 0x04000164 RID: 356
		private pb_PreferenceDictionary m_Preferences;
	}
}
