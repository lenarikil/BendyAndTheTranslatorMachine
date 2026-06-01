using System;
using System.Globalization;
using System.Resources;

namespace System.ComponentModel.Design
{
	// Token: 0x02000467 RID: 1127
	public interface IResourceService
	{
		// Token: 0x06002466 RID: 9318
		IResourceReader GetResourceReader(CultureInfo info);

		// Token: 0x06002467 RID: 9319
		IResourceWriter GetResourceWriter(CultureInfo info);
	}
}
