using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x020001D4 RID: 468
	public abstract class XmlNodeList : IEnumerable, IDisposable
	{
		// Token: 0x06001243 RID: 4675
		public abstract XmlNode Item(int index);

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001244 RID: 4676
		public abstract int Count { get; }

		// Token: 0x06001245 RID: 4677
		public abstract IEnumerator GetEnumerator();

		// Token: 0x17000350 RID: 848
		[IndexerName("ItemOf")]
		public virtual XmlNode this[int i]
		{
			get
			{
				return this.Item(i);
			}
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0006E518 File Offset: 0x0006C718
		void IDisposable.Dispose()
		{
			this.PrivateDisposeNodeList();
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0000B528 File Offset: 0x00009728
		protected virtual void PrivateDisposeNodeList()
		{
		}
	}
}
