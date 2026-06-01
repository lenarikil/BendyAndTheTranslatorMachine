using System;

namespace System.CodeDom
{
	// Token: 0x02000332 RID: 818
	[Serializable]
	public class CodeTypeConstructor : CodeMemberMethod
	{
		// Token: 0x060019EB RID: 6635 RVA: 0x00060F80 File Offset: 0x0005F180
		public CodeTypeConstructor()
		{
			base.Name = ".cctor";
		}
	}
}
