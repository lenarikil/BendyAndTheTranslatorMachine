using System;

namespace System.Xml.Schema
{
	// Token: 0x0200055E RID: 1374
	public interface IXmlSchemaInfo
	{
		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600369B RID: 13979
		XmlSchemaValidity Validity { get; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600369C RID: 13980
		bool IsDefault { get; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x0600369D RID: 13981
		bool IsNil { get; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x0600369E RID: 13982
		XmlSchemaSimpleType MemberType { get; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600369F RID: 13983
		XmlSchemaType SchemaType { get; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x060036A0 RID: 13984
		XmlSchemaElement SchemaElement { get; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x060036A1 RID: 13985
		XmlSchemaAttribute SchemaAttribute { get; }
	}
}
