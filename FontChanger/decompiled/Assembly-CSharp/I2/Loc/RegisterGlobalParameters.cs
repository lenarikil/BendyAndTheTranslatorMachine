using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004C2 RID: 1218
	public class RegisterGlobalParameters : MonoBehaviour, ILocalizationParamsManager
	{
		// Token: 0x060027F8 RID: 10232 RVA: 0x000FB9A5 File Offset: 0x000F9BA5
		public virtual void OnEnable()
		{
			if (!LocalizationManager.ParamManagers.Contains(this))
			{
				LocalizationManager.ParamManagers.Add(this);
				LocalizationManager.LocalizeAll(true);
			}
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x000FB9C5 File Offset: 0x000F9BC5
		public virtual void OnDisable()
		{
			LocalizationManager.ParamManagers.Remove(this);
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x000FB9D3 File Offset: 0x000F9BD3
		public virtual string GetParameterValue(string ParamName)
		{
			return null;
		}
	}
}
