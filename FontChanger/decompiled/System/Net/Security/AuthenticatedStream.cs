using System;
using System.IO;

namespace System.Net.Security
{
	// Token: 0x02000856 RID: 2134
	public abstract class AuthenticatedStream : Stream
	{
		// Token: 0x060043F5 RID: 17397 RVA: 0x000EC7B8 File Offset: 0x000EA9B8
		protected AuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen)
		{
			if (innerStream == null || innerStream == Stream.Null)
			{
				throw new ArgumentNullException("innerStream");
			}
			if (!innerStream.CanRead || !innerStream.CanWrite)
			{
				throw new ArgumentException(SR.GetString("The stream has to be read/write."), "innerStream");
			}
			this._InnerStream = innerStream;
			this._LeaveStreamOpen = leaveInnerStreamOpen;
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x000EC814 File Offset: 0x000EAA14
		public bool LeaveInnerStreamOpen
		{
			get
			{
				return this._LeaveStreamOpen;
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x060043F7 RID: 17399 RVA: 0x000EC81C File Offset: 0x000EAA1C
		protected Stream InnerStream
		{
			get
			{
				return this._InnerStream;
			}
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x000EC824 File Offset: 0x000EAA24
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					if (this._LeaveStreamOpen)
					{
						this._InnerStream.Flush();
					}
					else
					{
						this._InnerStream.Close();
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x060043F9 RID: 17401
		public abstract bool IsAuthenticated { get; }

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x060043FA RID: 17402
		public abstract bool IsMutuallyAuthenticated { get; }

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x060043FB RID: 17403
		public abstract bool IsEncrypted { get; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x060043FC RID: 17404
		public abstract bool IsSigned { get; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x060043FD RID: 17405
		public abstract bool IsServer { get; }

		// Token: 0x04002910 RID: 10512
		private Stream _InnerStream;

		// Token: 0x04002911 RID: 10513
		private bool _LeaveStreamOpen;
	}
}
