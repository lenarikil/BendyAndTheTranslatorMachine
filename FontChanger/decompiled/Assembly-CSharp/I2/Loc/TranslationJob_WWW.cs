using System;
using UnityEngine.Networking;

namespace I2.Loc
{
	// Token: 0x02000494 RID: 1172
	public class TranslationJob_WWW : TranslationJob
	{
		// Token: 0x06002666 RID: 9830 RVA: 0x000F3FE0 File Offset: 0x000F21E0
		public override void Dispose()
		{
			if (this.www != null)
			{
				this.www.Dispose();
			}
			this.www = null;
		}

		// Token: 0x04001EDE RID: 7902
		public UnityWebRequest www;
	}
}
