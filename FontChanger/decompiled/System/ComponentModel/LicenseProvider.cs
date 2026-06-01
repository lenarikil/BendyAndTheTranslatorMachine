using System;

namespace System.ComponentModel
{
	// Token: 0x020003C9 RID: 969
	public abstract class LicenseProvider
	{
		// Token: 0x06001F62 RID: 8034
		public abstract License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions);
	}
}
