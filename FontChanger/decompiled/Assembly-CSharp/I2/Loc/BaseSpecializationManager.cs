using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x0200048C RID: 1164
	public class BaseSpecializationManager
	{
		// Token: 0x06002629 RID: 9769 RVA: 0x000EEFF8 File Offset: 0x000ED1F8
		public virtual void InitializeSpecializations()
		{
			this.mSpecializations = new string[]
			{
				"Any", "PC", "Touch", "Controller", "VR", "XBox", "PS4", "OculusVR", "ViveVR", "GearVR",
				"Android", "IOS"
			};
			this.mSpecializationsFallbacks = new Dictionary<string, string>
			{
				{ "XBox", "Controller" },
				{ "PS4", "Controller" },
				{ "OculusVR", "VR" },
				{ "ViveVR", "VR" },
				{ "GearVR", "VR" },
				{ "Android", "Touch" },
				{ "IOS", "Touch" }
			};
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000EF0F0 File Offset: 0x000ED2F0
		public virtual string GetCurrentSpecialization()
		{
			if (this.mSpecializations == null)
			{
				this.InitializeSpecializations();
			}
			return "PC";
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000EF108 File Offset: 0x000ED308
		public virtual string GetFallbackSpecialization(string specialization)
		{
			if (this.mSpecializationsFallbacks == null)
			{
				this.InitializeSpecializations();
			}
			string text;
			if (this.mSpecializationsFallbacks.TryGetValue(specialization, out text))
			{
				return text;
			}
			return "Any";
		}

		// Token: 0x04001EC8 RID: 7880
		public string[] mSpecializations;

		// Token: 0x04001EC9 RID: 7881
		public Dictionary<string, string> mSpecializationsFallbacks;
	}
}
