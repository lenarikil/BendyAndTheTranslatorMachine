using System;

namespace System.Transactions
{
	// Token: 0x02000027 RID: 39
	public struct TransactionOptions
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x00002DD7 File Offset: 0x00000FD7
		internal TransactionOptions(IsolationLevel level, TimeSpan timeout)
		{
			this.level = level;
			this.timeout = timeout;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002DE7 File Offset: 0x00000FE7
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002DEF File Offset: 0x00000FEF
		public IsolationLevel IsolationLevel
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002DF8 File Offset: 0x00000FF8
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002E00 File Offset: 0x00001000
		public TimeSpan Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				this.timeout = value;
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002E09 File Offset: 0x00001009
		public static bool operator ==(TransactionOptions x, TransactionOptions y)
		{
			return x.level == y.level && x.timeout == y.timeout;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002E2C File Offset: 0x0000102C
		public static bool operator !=(TransactionOptions x, TransactionOptions y)
		{
			return x.level != y.level || x.timeout != y.timeout;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002E4F File Offset: 0x0000104F
		public override bool Equals(object obj)
		{
			return obj is TransactionOptions && this == (TransactionOptions)obj;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002E6C File Offset: 0x0000106C
		public override int GetHashCode()
		{
			return (int)(this.level ^ (IsolationLevel)this.timeout.GetHashCode());
		}

		// Token: 0x04000065 RID: 101
		private IsolationLevel level;

		// Token: 0x04000066 RID: 102
		private TimeSpan timeout;
	}
}
