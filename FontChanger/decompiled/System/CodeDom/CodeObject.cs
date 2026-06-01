using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.CodeDom
{
	// Token: 0x020002EB RID: 747
	[Serializable]
	public class CodeObject
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x0005E720 File Offset: 0x0005C920
		public IDictionary UserData
		{
			get
			{
				IDictionary dictionary;
				if ((dictionary = this._userData) == null)
				{
					dictionary = (this._userData = new ListDictionary());
				}
				return dictionary;
			}
		}

		// Token: 0x04000D3B RID: 3387
		private IDictionary _userData;
	}
}
