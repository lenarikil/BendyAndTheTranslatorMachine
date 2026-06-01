using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002AB RID: 683
	[Serializable]
	public class TMP_Style
	{
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x000A47DE File Offset: 0x000A29DE
		// (set) Token: 0x06001D4A RID: 7498 RVA: 0x000A47E6 File Offset: 0x000A29E6
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				if (value != this.m_Name)
				{
					this.m_Name = value;
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x000A47FD File Offset: 0x000A29FD
		// (set) Token: 0x06001D4C RID: 7500 RVA: 0x000A4805 File Offset: 0x000A2A05
		public int hashCode
		{
			get
			{
				return this.m_HashCode;
			}
			set
			{
				if (value != this.m_HashCode)
				{
					this.m_HashCode = value;
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06001D4D RID: 7501 RVA: 0x000A4817 File Offset: 0x000A2A17
		public string styleOpeningDefinition
		{
			get
			{
				return this.m_OpeningDefinition;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x000A481F File Offset: 0x000A2A1F
		public string styleClosingDefinition
		{
			get
			{
				return this.m_ClosingDefinition;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x000A4827 File Offset: 0x000A2A27
		public int[] styleOpeningTagArray
		{
			get
			{
				return this.m_OpeningTagArray;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x000A482F File Offset: 0x000A2A2F
		public int[] styleClosingTagArray
		{
			get
			{
				return this.m_ClosingTagArray;
			}
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x000A4838 File Offset: 0x000A2A38
		public void RefreshStyle()
		{
			this.m_HashCode = TMP_TextUtilities.GetSimpleHashCode(this.m_Name);
			this.m_OpeningTagArray = new int[this.m_OpeningDefinition.Length];
			for (int i = 0; i < this.m_OpeningDefinition.Length; i++)
			{
				this.m_OpeningTagArray[i] = (int)this.m_OpeningDefinition[i];
			}
			this.m_ClosingTagArray = new int[this.m_ClosingDefinition.Length];
			for (int j = 0; j < this.m_ClosingDefinition.Length; j++)
			{
				this.m_ClosingTagArray[j] = (int)this.m_ClosingDefinition[j];
			}
		}

		// Token: 0x040018FA RID: 6394
		[SerializeField]
		private string m_Name;

		// Token: 0x040018FB RID: 6395
		[SerializeField]
		private int m_HashCode;

		// Token: 0x040018FC RID: 6396
		[SerializeField]
		private string m_OpeningDefinition;

		// Token: 0x040018FD RID: 6397
		[SerializeField]
		private string m_ClosingDefinition;

		// Token: 0x040018FE RID: 6398
		[SerializeField]
		private int[] m_OpeningTagArray;

		// Token: 0x040018FF RID: 6399
		[SerializeField]
		private int[] m_ClosingTagArray;
	}
}
