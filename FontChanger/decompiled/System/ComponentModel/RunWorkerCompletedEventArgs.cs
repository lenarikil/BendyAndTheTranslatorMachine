using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200041F RID: 1055
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class RunWorkerCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06002255 RID: 8789 RVA: 0x000778A2 File Offset: 0x00075AA2
		public RunWorkerCompletedEventArgs(object result, Exception error, bool cancelled)
			: base(error, cancelled, null)
		{
			this.result = result;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002256 RID: 8790 RVA: 0x000778B4 File Offset: 0x00075AB4
		public object Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.result;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x000778C2 File Offset: 0x00075AC2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new object UserState
		{
			get
			{
				return base.UserState;
			}
		}

		// Token: 0x0400106C RID: 4204
		private object result;
	}
}
