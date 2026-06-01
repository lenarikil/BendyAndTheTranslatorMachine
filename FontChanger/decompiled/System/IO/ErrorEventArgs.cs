using System;

namespace System.IO
{
	// Token: 0x0200050A RID: 1290
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x060029EA RID: 10730 RVA: 0x0009027E File Offset: 0x0008E47E
		public ErrorEventArgs(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x0009028D File Offset: 0x0008E48D
		public virtual Exception GetException()
		{
			return this.exception;
		}

		// Token: 0x04001637 RID: 5687
		private Exception exception;
	}
}
