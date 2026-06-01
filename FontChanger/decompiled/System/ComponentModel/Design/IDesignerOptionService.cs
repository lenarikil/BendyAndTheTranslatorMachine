using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200045E RID: 1118
	public interface IDesignerOptionService
	{
		// Token: 0x06002440 RID: 9280
		object GetOptionValue(string pageName, string valueName);

		// Token: 0x06002441 RID: 9281
		void SetOptionValue(string pageName, string valueName, object value);
	}
}
