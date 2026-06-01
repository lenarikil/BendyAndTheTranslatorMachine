using System;

namespace System.Configuration
{
	// Token: 0x0200002C RID: 44
	[Flags]
	public enum ConfigurationPropertyOptions
	{
		// Token: 0x040000AC RID: 172
		None = 0,
		// Token: 0x040000AD RID: 173
		IsDefaultCollection = 1,
		// Token: 0x040000AE RID: 174
		IsRequired = 2,
		// Token: 0x040000AF RID: 175
		IsKey = 4,
		// Token: 0x040000B0 RID: 176
		IsTypeStringTransformationRequired = 8,
		// Token: 0x040000B1 RID: 177
		IsAssemblyStringTransformationRequired = 16,
		// Token: 0x040000B2 RID: 178
		IsVersionCheckRequired = 32
	}
}
