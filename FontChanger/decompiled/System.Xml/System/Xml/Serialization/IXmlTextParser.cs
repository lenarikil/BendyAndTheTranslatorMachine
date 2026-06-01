using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200027C RID: 636
	public interface IXmlTextParser
	{
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001810 RID: 6160
		// (set) Token: 0x06001811 RID: 6161
		bool Normalized { get; set; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001812 RID: 6162
		// (set) Token: 0x06001813 RID: 6163
		WhitespaceHandling WhitespaceHandling { get; set; }
	}
}
