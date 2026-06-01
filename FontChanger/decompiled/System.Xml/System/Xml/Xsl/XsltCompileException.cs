using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Xml.Xsl
{
	// Token: 0x0200034D RID: 845
	[Serializable]
	public class XsltCompileException : XsltException
	{
		// Token: 0x060022E8 RID: 8936 RVA: 0x000D91A7 File Offset: 0x000D73A7
		protected XsltCompileException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000DAA62 File Offset: 0x000D8C62
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000DAA6C File Offset: 0x000D8C6C
		public XsltCompileException()
		{
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x000DAA74 File Offset: 0x000D8C74
		public XsltCompileException(string message)
			: base(message)
		{
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x000DAA7D File Offset: 0x000D8C7D
		public XsltCompileException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000DAA88 File Offset: 0x000D8C88
		public XsltCompileException(Exception inner, string sourceUri, int lineNumber, int linePosition)
			: base((lineNumber != 0) ? "XSLT compile error at {0}({1},{2}). See InnerException for details." : "XSLT compile error.", new string[]
			{
				sourceUri,
				lineNumber.ToString(CultureInfo.InvariantCulture),
				linePosition.ToString(CultureInfo.InvariantCulture)
			}, sourceUri, lineNumber, linePosition, inner)
		{
		}
	}
}
