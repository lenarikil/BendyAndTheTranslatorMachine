using System;

namespace System.Xml
{
	// Token: 0x0200023C RID: 572
	public abstract class XmlNameTable
	{
		// Token: 0x06001572 RID: 5490
		public abstract string Get(char[] array, int offset, int length);

		// Token: 0x06001573 RID: 5491
		public abstract string Get(string array);

		// Token: 0x06001574 RID: 5492
		public abstract string Add(char[] array, int offset, int length);

		// Token: 0x06001575 RID: 5493
		public abstract string Add(string array);
	}
}
