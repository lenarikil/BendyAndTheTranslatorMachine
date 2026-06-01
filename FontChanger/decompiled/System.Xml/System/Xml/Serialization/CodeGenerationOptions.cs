using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000267 RID: 615
	[Flags]
	public enum CodeGenerationOptions
	{
		// Token: 0x04001843 RID: 6211
		[XmlIgnore]
		None = 0,
		// Token: 0x04001844 RID: 6212
		[XmlEnum("properties")]
		GenerateProperties = 1,
		// Token: 0x04001845 RID: 6213
		[XmlEnum("newAsync")]
		GenerateNewAsync = 2,
		// Token: 0x04001846 RID: 6214
		[XmlEnum("oldAsync")]
		GenerateOldAsync = 4,
		// Token: 0x04001847 RID: 6215
		[XmlEnum("order")]
		GenerateOrder = 8,
		// Token: 0x04001848 RID: 6216
		[XmlEnum("enableDataBinding")]
		EnableDataBinding = 16
	}
}
