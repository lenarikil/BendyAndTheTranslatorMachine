using System;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200005A RID: 90
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class SqlMethodAttribute : SqlFunctionAttribute
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x000109B2 File Offset: 0x0000EBB2
		public SqlMethodAttribute()
		{
			this.m_fCallOnNullInputs = true;
			this.m_fMutator = false;
			this.m_fInvokeIfReceiverIsNull = false;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x000109CF File Offset: 0x0000EBCF
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x000109D7 File Offset: 0x0000EBD7
		public bool OnNullCall
		{
			get
			{
				return this.m_fCallOnNullInputs;
			}
			set
			{
				this.m_fCallOnNullInputs = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000109E0 File Offset: 0x0000EBE0
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x000109E8 File Offset: 0x0000EBE8
		public bool IsMutator
		{
			get
			{
				return this.m_fMutator;
			}
			set
			{
				this.m_fMutator = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x000109F1 File Offset: 0x0000EBF1
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x000109F9 File Offset: 0x0000EBF9
		public bool InvokeIfReceiverIsNull
		{
			get
			{
				return this.m_fInvokeIfReceiverIsNull;
			}
			set
			{
				this.m_fInvokeIfReceiverIsNull = value;
			}
		}

		// Token: 0x0400054F RID: 1359
		private bool m_fCallOnNullInputs;

		// Token: 0x04000550 RID: 1360
		private bool m_fMutator;

		// Token: 0x04000551 RID: 1361
		private bool m_fInvokeIfReceiverIsNull;
	}
}
