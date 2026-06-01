using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000463 RID: 1123
	public interface IHelpService
	{
		// Token: 0x06002450 RID: 9296
		void AddContextAttribute(string name, string value, HelpKeywordType keywordType);

		// Token: 0x06002451 RID: 9297
		void ClearContextAttributes();

		// Token: 0x06002452 RID: 9298
		IHelpService CreateLocalContext(HelpContextType contextType);

		// Token: 0x06002453 RID: 9299
		void RemoveContextAttribute(string name, string value);

		// Token: 0x06002454 RID: 9300
		void RemoveLocalContext(IHelpService localContext);

		// Token: 0x06002455 RID: 9301
		void ShowHelpFromKeyword(string helpKeyword);

		// Token: 0x06002456 RID: 9302
		void ShowHelpFromUrl(string helpUrl);
	}
}
