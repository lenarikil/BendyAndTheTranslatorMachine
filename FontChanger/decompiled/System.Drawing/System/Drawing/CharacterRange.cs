using System;

namespace System.Drawing
{
	// Token: 0x02000052 RID: 82
	public struct CharacterRange
	{
		// Token: 0x060003B4 RID: 948 RVA: 0x00009C00 File Offset: 0x00007E00
		public CharacterRange(int First, int Length)
		{
			this.first = First;
			this.length = Length;
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00009C10 File Offset: 0x00007E10
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00009C18 File Offset: 0x00007E18
		public int First
		{
			get
			{
				return this.first;
			}
			set
			{
				this.first = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00009C21 File Offset: 0x00007E21
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00009C29 File Offset: 0x00007E29
		public int Length
		{
			get
			{
				return this.length;
			}
			set
			{
				this.length = value;
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00009C34 File Offset: 0x00007E34
		public override bool Equals(object obj)
		{
			if (!(obj is CharacterRange))
			{
				return false;
			}
			CharacterRange characterRange = (CharacterRange)obj;
			return this == characterRange;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00009C5E File Offset: 0x00007E5E
		public override int GetHashCode()
		{
			return this.first ^ this.length;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00009C6D File Offset: 0x00007E6D
		public static bool operator ==(CharacterRange cr1, CharacterRange cr2)
		{
			return cr1.first == cr2.first && cr1.length == cr2.length;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00009C8D File Offset: 0x00007E8D
		public static bool operator !=(CharacterRange cr1, CharacterRange cr2)
		{
			return cr1.first != cr2.first || cr1.length != cr2.length;
		}

		// Token: 0x04000434 RID: 1076
		private int first;

		// Token: 0x04000435 RID: 1077
		private int length;
	}
}
