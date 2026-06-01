using System;

namespace System.Xml
{
	// Token: 0x020001E2 RID: 482
	public interface IXmlLineInfo
	{
		// Token: 0x0600131B RID: 4891
		bool HasLineInfo();

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x0600131C RID: 4892
		int LineNumber { get; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600131D RID: 4893
		int LinePosition { get; }
	}
}
