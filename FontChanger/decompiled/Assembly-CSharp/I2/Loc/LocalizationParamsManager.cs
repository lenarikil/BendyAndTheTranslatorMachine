using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004C0 RID: 1216
	public class LocalizationParamsManager : MonoBehaviour, ILocalizationParamsManager
	{
		// Token: 0x060027ED RID: 10221 RVA: 0x000FB794 File Offset: 0x000F9994
		public string GetParameterValue(string ParamName)
		{
			if (this._Params != null)
			{
				int i = 0;
				int count = this._Params.Count;
				while (i < count)
				{
					if (this._Params[i].Name == ParamName)
					{
						return this._Params[i].Value;
					}
					i++;
				}
			}
			return null;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000FB7F0 File Offset: 0x000F99F0
		public void SetParameterValue(string ParamName, string ParamValue, bool localize = true)
		{
			bool flag = false;
			int i = 0;
			int count = this._Params.Count;
			while (i < count)
			{
				if (this._Params[i].Name == ParamName)
				{
					LocalizationParamsManager.ParamValue paramValue = this._Params[i];
					paramValue.Value = ParamValue;
					this._Params[i] = paramValue;
					flag = true;
					break;
				}
				i++;
			}
			if (!flag)
			{
				this._Params.Add(new LocalizationParamsManager.ParamValue
				{
					Name = ParamName,
					Value = ParamValue
				});
			}
			if (localize)
			{
				this.OnLocalize();
			}
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000FB888 File Offset: 0x000F9A88
		public void OnLocalize()
		{
			Localize component = base.GetComponent<Localize>();
			if (component != null)
			{
				component.OnLocalize(true);
			}
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x000FB8AC File Offset: 0x000F9AAC
		public virtual void OnEnable()
		{
			this.DoAutoRegister();
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x000FB8B4 File Offset: 0x000F9AB4
		public void DoAutoRegister()
		{
			if (!LocalizationManager.ParamManagers.Contains(this))
			{
				LocalizationManager.ParamManagers.Add(this);
				LocalizationManager.LocalizeAll(true);
			}
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x000FB8D4 File Offset: 0x000F9AD4
		public void OnDisable()
		{
			LocalizationManager.ParamManagers.Remove(this);
		}

		// Token: 0x04001F88 RID: 8072
		[SerializeField]
		public List<LocalizationParamsManager.ParamValue> _Params = new List<LocalizationParamsManager.ParamValue>();

		// Token: 0x02000640 RID: 1600
		[Serializable]
		public struct ParamValue
		{
			// Token: 0x040031EA RID: 12778
			public string Name;

			// Token: 0x040031EB RID: 12779
			public string Value;
		}
	}
}
