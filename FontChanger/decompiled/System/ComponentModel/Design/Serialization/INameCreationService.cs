using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200048B RID: 1163
	public interface INameCreationService
	{
		// Token: 0x06002530 RID: 9520
		string CreateName(IContainer container, Type dataType);

		// Token: 0x06002531 RID: 9521
		bool IsValidName(string name);

		// Token: 0x06002532 RID: 9522
		void ValidateName(string name);
	}
}
