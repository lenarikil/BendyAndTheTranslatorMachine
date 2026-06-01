using System;
using System.Collections;
using Unity;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002DC RID: 732
	public sealed class X509ChainElementEnumerator : IEnumerator
	{
		// Token: 0x06001719 RID: 5913 RVA: 0x0005B7A4 File Offset: 0x000599A4
		internal X509ChainElementEnumerator(IEnumerable enumerable)
		{
			this.enumerator = enumerable.GetEnumerator();
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x0005B7B8 File Offset: 0x000599B8
		public X509ChainElement Current
		{
			get
			{
				return (X509ChainElement)this.enumerator.Current;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x0005B7CA File Offset: 0x000599CA
		object IEnumerator.Current
		{
			get
			{
				return this.enumerator.Current;
			}
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0005B7D7 File Offset: 0x000599D7
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0005B7E4 File Offset: 0x000599E4
		public void Reset()
		{
			this.enumerator.Reset();
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal X509ChainElementEnumerator()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000D08 RID: 3336
		private IEnumerator enumerator;
	}
}
