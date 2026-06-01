using System;
using System.Collections;

namespace System.Xml.Xsl
{
	// Token: 0x02000348 RID: 840
	public class XsltArgumentList
	{
		// Token: 0x060022BF RID: 8895 RVA: 0x000DA602 File Offset: 0x000D8802
		public object GetParam(string name, string namespaceUri)
		{
			return this.parameters[new XmlQualifiedName(name, namespaceUri)];
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000DA616 File Offset: 0x000D8816
		public object GetExtensionObject(string namespaceUri)
		{
			return this.extensions[namespaceUri];
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x000DA624 File Offset: 0x000D8824
		public void AddParam(string name, string namespaceUri, object parameter)
		{
			XsltArgumentList.CheckArgumentNull(name, "name");
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(parameter, "parameter");
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, namespaceUri);
			xmlQualifiedName.Verify();
			this.parameters.Add(xmlQualifiedName, parameter);
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000DA66D File Offset: 0x000D886D
		public void AddExtensionObject(string namespaceUri, object extension)
		{
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(extension, "extension");
			this.extensions.Add(namespaceUri, extension);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000DA694 File Offset: 0x000D8894
		public object RemoveParam(string name, string namespaceUri)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, namespaceUri);
			object obj = this.parameters[xmlQualifiedName];
			this.parameters.Remove(xmlQualifiedName);
			return obj;
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000DA6C1 File Offset: 0x000D88C1
		public object RemoveExtensionObject(string namespaceUri)
		{
			object obj = this.extensions[namespaceUri];
			this.extensions.Remove(namespaceUri);
			return obj;
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060022C5 RID: 8901 RVA: 0x000DA6DB File Offset: 0x000D88DB
		// (remove) Token: 0x060022C6 RID: 8902 RVA: 0x000DA6F4 File Offset: 0x000D88F4
		public event XsltMessageEncounteredEventHandler XsltMessageEncountered
		{
			add
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Combine(this.xsltMessageEncountered, value);
			}
			remove
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Remove(this.xsltMessageEncountered, value);
			}
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000DA70D File Offset: 0x000D890D
		public void Clear()
		{
			this.parameters.Clear();
			this.extensions.Clear();
			this.xsltMessageEncountered = null;
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000DA72C File Offset: 0x000D892C
		private static void CheckArgumentNull(object param, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		// Token: 0x04001C4F RID: 7247
		private Hashtable parameters = new Hashtable();

		// Token: 0x04001C50 RID: 7248
		private Hashtable extensions = new Hashtable();

		// Token: 0x04001C51 RID: 7249
		internal XsltMessageEncounteredEventHandler xsltMessageEncountered;
	}
}
