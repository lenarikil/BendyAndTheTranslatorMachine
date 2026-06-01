using System;

namespace System.ComponentModel
{
	// Token: 0x020003B6 RID: 950
	public interface IIntellisenseBuilder
	{
		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001F13 RID: 7955
		string Name { get; }

		// Token: 0x06001F14 RID: 7956
		bool Show(string language, string value, ref string newValue);
	}
}
