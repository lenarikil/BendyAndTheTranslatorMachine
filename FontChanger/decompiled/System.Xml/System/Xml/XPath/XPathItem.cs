using System;
using System.Xml.Schema;

namespace System.Xml.XPath
{
	// Token: 0x02000257 RID: 599
	public abstract class XPathItem
	{
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060015F8 RID: 5624
		public abstract bool IsNode { get; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060015F9 RID: 5625
		public abstract XmlSchemaType XmlType { get; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060015FA RID: 5626
		public abstract string Value { get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060015FB RID: 5627
		public abstract object TypedValue { get; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060015FC RID: 5628
		public abstract Type ValueType { get; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060015FD RID: 5629
		public abstract bool ValueAsBoolean { get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060015FE RID: 5630
		public abstract DateTime ValueAsDateTime { get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060015FF RID: 5631
		public abstract double ValueAsDouble { get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001600 RID: 5632
		public abstract int ValueAsInt { get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001601 RID: 5633
		public abstract long ValueAsLong { get; }

		// Token: 0x06001602 RID: 5634 RVA: 0x0008561C File Offset: 0x0008381C
		public virtual object ValueAs(Type returnType)
		{
			return this.ValueAs(returnType, null);
		}

		// Token: 0x06001603 RID: 5635
		public abstract object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver);
	}
}
