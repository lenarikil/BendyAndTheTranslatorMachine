using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020002EB RID: 747
	public class StrongBox<T> : IStrongBox
	{
		// Token: 0x060016AF RID: 5807 RVA: 0x00002162 File Offset: 0x00000362
		public StrongBox()
		{
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x0004C7DB File Offset: 0x0004A9DB
		public StrongBox(T value)
		{
			this.Value = value;
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x0004C7EA File Offset: 0x0004A9EA
		// (set) Token: 0x060016B2 RID: 5810 RVA: 0x0004C7F7 File Offset: 0x0004A9F7
		object IStrongBox.Value
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (T)((object)value);
			}
		}

		// Token: 0x04000B63 RID: 2915
		public T Value;
	}
}
