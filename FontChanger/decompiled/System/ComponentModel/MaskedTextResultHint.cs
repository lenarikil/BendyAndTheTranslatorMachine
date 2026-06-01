using System;

namespace System.ComponentModel
{
	// Token: 0x020003D9 RID: 985
	public enum MaskedTextResultHint
	{
		// Token: 0x04000FA5 RID: 4005
		Unknown,
		// Token: 0x04000FA6 RID: 4006
		CharacterEscaped,
		// Token: 0x04000FA7 RID: 4007
		NoEffect,
		// Token: 0x04000FA8 RID: 4008
		SideEffect,
		// Token: 0x04000FA9 RID: 4009
		Success,
		// Token: 0x04000FAA RID: 4010
		AsciiCharacterExpected = -1,
		// Token: 0x04000FAB RID: 4011
		AlphanumericCharacterExpected = -2,
		// Token: 0x04000FAC RID: 4012
		DigitExpected = -3,
		// Token: 0x04000FAD RID: 4013
		LetterExpected = -4,
		// Token: 0x04000FAE RID: 4014
		SignedDigitExpected = -5,
		// Token: 0x04000FAF RID: 4015
		InvalidInput = -51,
		// Token: 0x04000FB0 RID: 4016
		PromptCharNotAllowed = -52,
		// Token: 0x04000FB1 RID: 4017
		UnavailableEditPosition = -53,
		// Token: 0x04000FB2 RID: 4018
		NonEditPosition = -54,
		// Token: 0x04000FB3 RID: 4019
		PositionOutOfRange = -55
	}
}
