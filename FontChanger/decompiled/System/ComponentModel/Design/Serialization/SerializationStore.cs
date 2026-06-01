using System;
using System.Collections;
using System.IO;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000493 RID: 1171
	public abstract class SerializationStore : IDisposable
	{
		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600255E RID: 9566
		public abstract ICollection Errors { get; }

		// Token: 0x0600255F RID: 9567
		public abstract void Close();

		// Token: 0x06002560 RID: 9568
		public abstract void Save(Stream stream);

		// Token: 0x06002561 RID: 9569 RVA: 0x00083377 File Offset: 0x00081577
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x00083380 File Offset: 0x00081580
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
		}
	}
}
