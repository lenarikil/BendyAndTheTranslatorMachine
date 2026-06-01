using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Drawing
{
	// Token: 0x02000069 RID: 105
	[Editor("System.Drawing.Design.ContentAlignmentEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public enum ContentAlignment
	{
		// Token: 0x0400045A RID: 1114
		TopLeft = 1,
		// Token: 0x0400045B RID: 1115
		TopCenter,
		// Token: 0x0400045C RID: 1116
		TopRight = 4,
		// Token: 0x0400045D RID: 1117
		MiddleLeft = 16,
		// Token: 0x0400045E RID: 1118
		MiddleCenter = 32,
		// Token: 0x0400045F RID: 1119
		MiddleRight = 64,
		// Token: 0x04000460 RID: 1120
		BottomLeft = 256,
		// Token: 0x04000461 RID: 1121
		BottomCenter = 512,
		// Token: 0x04000462 RID: 1122
		BottomRight = 1024
	}
}
