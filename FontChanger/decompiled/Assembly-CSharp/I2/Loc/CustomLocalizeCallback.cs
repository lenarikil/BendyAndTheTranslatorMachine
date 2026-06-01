using System;
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc
{
	// Token: 0x020004BA RID: 1210
	[AddComponentMenu("I2/Localization/I2 Localize Callback")]
	public class CustomLocalizeCallback : MonoBehaviour
	{
		// Token: 0x060027D8 RID: 10200 RVA: 0x000FB18B File Offset: 0x000F938B
		public void Enable()
		{
			LocalizationManager.OnLocalizeEvent -= this.OnLocalize;
			LocalizationManager.OnLocalizeEvent += this.OnLocalize;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x000FB1AF File Offset: 0x000F93AF
		public void OnDisable()
		{
			LocalizationManager.OnLocalizeEvent -= this.OnLocalize;
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x000FB1C2 File Offset: 0x000F93C2
		public void OnLocalize()
		{
			this._OnLocalize.Invoke();
		}

		// Token: 0x04001F87 RID: 8071
		public UnityEvent _OnLocalize = new UnityEvent();
	}
}
