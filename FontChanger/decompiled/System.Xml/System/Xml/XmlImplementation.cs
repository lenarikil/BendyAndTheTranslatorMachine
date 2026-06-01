using System;

namespace System.Xml
{
	// Token: 0x020001C8 RID: 456
	public class XmlImplementation
	{
		// Token: 0x06001185 RID: 4485 RVA: 0x0006AD43 File Offset: 0x00068F43
		public XmlImplementation()
			: this(new NameTable())
		{
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0006AD50 File Offset: 0x00068F50
		public XmlImplementation(XmlNameTable nt)
		{
			this.nameTable = nt;
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0006AD5F File Offset: 0x00068F5F
		public bool HasFeature(string strFeature, string strVersion)
		{
			return string.Compare("XML", strFeature, StringComparison.OrdinalIgnoreCase) == 0 && (strVersion == null || strVersion == "1.0" || strVersion == "2.0");
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0006AD8F File Offset: 0x00068F8F
		public virtual XmlDocument CreateDocument()
		{
			return new XmlDocument(this);
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0006AD97 File Offset: 0x00068F97
		internal XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
		}

		// Token: 0x0400109F RID: 4255
		private XmlNameTable nameTable;
	}
}
