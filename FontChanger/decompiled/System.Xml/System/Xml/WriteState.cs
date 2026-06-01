using System;

namespace System.Xml
{
	// Token: 0x02000178 RID: 376
	public enum WriteState
	{
		// Token: 0x04000EA5 RID: 3749
		Start,
		// Token: 0x04000EA6 RID: 3750
		Prolog,
		// Token: 0x04000EA7 RID: 3751
		Element,
		// Token: 0x04000EA8 RID: 3752
		Attribute,
		// Token: 0x04000EA9 RID: 3753
		Content,
		// Token: 0x04000EAA RID: 3754
		Closed,
		// Token: 0x04000EAB RID: 3755
		Error
	}
}
