using System;
using System.Runtime.Serialization;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public sealed class CommittableTransaction : Transaction, ISerializable, IDisposable, IAsyncResult
	{
		// Token: 0x0600000C RID: 12 RVA: 0x0000208C File Offset: 0x0000028C
		public CommittableTransaction()
			: this(default(TransactionOptions))
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000020A8 File Offset: 0x000002A8
		public CommittableTransaction(TimeSpan timeout)
			: base(IsolationLevel.Serializable)
		{
			this.options = default(TransactionOptions);
			this.options.Timeout = timeout;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020C9 File Offset: 0x000002C9
		public CommittableTransaction(TransactionOptions options)
			: base(options.IsolationLevel)
		{
			this.options = options;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000020E0 File Offset: 0x000002E0
		public IAsyncResult BeginCommit(AsyncCallback asyncCallback, object asyncState)
		{
			this.callback = asyncCallback;
			this.user_defined_state = asyncState;
			AsyncCallback asyncCallback2 = null;
			if (asyncCallback != null)
			{
				asyncCallback2 = new AsyncCallback(this.CommitCallback);
			}
			this.asyncResult = base.BeginCommitInternal(asyncCallback2);
			return this;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000211B File Offset: 0x0000031B
		public void EndCommit(IAsyncResult asyncResult)
		{
			if (asyncResult != this)
			{
				throw new ArgumentException("The IAsyncResult parameter must be the same parameter as returned by BeginCommit.", "asyncResult");
			}
			base.EndCommitInternal(this.asyncResult);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000213D File Offset: 0x0000033D
		private void CommitCallback(IAsyncResult ar)
		{
			if (this.asyncResult == null && ar.CompletedSynchronously)
			{
				this.asyncResult = ar;
			}
			this.callback(this);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002162 File Offset: 0x00000362
		public void Commit()
		{
			base.CommitInternal();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO("Not implemented")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002171 File Offset: 0x00000371
		object IAsyncResult.AsyncState
		{
			get
			{
				return this.user_defined_state;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002179 File Offset: 0x00000379
		WaitHandle IAsyncResult.AsyncWaitHandle
		{
			get
			{
				return this.asyncResult.AsyncWaitHandle;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002186 File Offset: 0x00000386
		bool IAsyncResult.CompletedSynchronously
		{
			get
			{
				return this.asyncResult.CompletedSynchronously;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002193 File Offset: 0x00000393
		bool IAsyncResult.IsCompleted
		{
			get
			{
				return this.asyncResult.IsCompleted;
			}
		}

		// Token: 0x0400002B RID: 43
		private TransactionOptions options;

		// Token: 0x0400002C RID: 44
		private AsyncCallback callback;

		// Token: 0x0400002D RID: 45
		private object user_defined_state;

		// Token: 0x0400002E RID: 46
		private IAsyncResult asyncResult;
	}
}
