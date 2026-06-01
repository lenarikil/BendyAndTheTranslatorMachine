using System;
using System.Reflection;

namespace System.ComponentModel
{
	// Token: 0x020003C7 RID: 967
	public class LicenseContext : IServiceProvider
	{
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001F49 RID: 8009 RVA: 0x00003062 File Offset: 0x00001262
		public virtual LicenseUsageMode UsageMode
		{
			get
			{
				return LicenseUsageMode.Runtime;
			}
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x00002F6A File Offset: 0x0000116A
		public virtual string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			return null;
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x00002F6A File Offset: 0x0000116A
		public virtual object GetService(Type type)
		{
			return null;
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x00003917 File Offset: 0x00001B17
		public virtual void SetSavedLicenseKey(Type type, string key)
		{
		}
	}
}
