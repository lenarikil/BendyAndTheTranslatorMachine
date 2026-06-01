using System;

namespace System.Xml.Schema
{
	// Token: 0x020005E8 RID: 1512
	[Flags]
	public enum XmlSchemaValidationFlags
	{
		// Token: 0x04002BE3 RID: 11235
		None = 0,
		// Token: 0x04002BE4 RID: 11236
		ProcessInlineSchema = 1,
		// Token: 0x04002BE5 RID: 11237
		ProcessSchemaLocation = 2,
		// Token: 0x04002BE6 RID: 11238
		ReportValidationWarnings = 4,
		// Token: 0x04002BE7 RID: 11239
		ProcessIdentityConstraints = 8,
		// Token: 0x04002BE8 RID: 11240
		AllowXmlAttributes = 16
	}
}
