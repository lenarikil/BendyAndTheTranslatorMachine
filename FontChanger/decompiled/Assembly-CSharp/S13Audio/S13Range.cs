using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200024D RID: 589
	public class S13Range
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x0007FA68 File Offset: 0x0007DC68
		// (set) Token: 0x0600186F RID: 6255 RVA: 0x0007FA70 File Offset: 0x0007DC70
		public int Start
		{
			get
			{
				return this._start;
			}
			set
			{
				this.Set(value, this.End);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x0007FA7F File Offset: 0x0007DC7F
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x0007FA87 File Offset: 0x0007DC87
		public int End
		{
			get
			{
				return this._end;
			}
			set
			{
				this.Set(this.Start, value);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x0007FA96 File Offset: 0x0007DC96
		public int Length
		{
			get
			{
				return this.End - this.Start + 1;
			}
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0007FAA7 File Offset: 0x0007DCA7
		public S13Range(int start, int end)
		{
			this.Set(start, end);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0007FAB7 File Offset: 0x0007DCB7
		public override string ToString()
		{
			return string.Format("[Range: {0} to {1}]", this.Start, this.End);
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0007FAD9 File Offset: 0x0007DCD9
		public void Set(int start, int end)
		{
			if (end - start < 0)
			{
				throw new UnityException("Invalid range.");
			}
			this._start = start;
			this._end = end;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0007FAFA File Offset: 0x0007DCFA
		public bool InRange(int value)
		{
			return this.Start <= value && value <= this.End;
		}

		// Token: 0x04001602 RID: 5634
		private int _start;

		// Token: 0x04001603 RID: 5635
		private int _end;
	}
}
