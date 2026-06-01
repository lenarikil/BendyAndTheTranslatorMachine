using System;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	// Token: 0x02000049 RID: 73
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public abstract class ECDiffieHellmanPublicKey : IDisposable
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00003A15 File Offset: 0x00001C15
		protected ECDiffieHellmanPublicKey()
		{
			this.m_keyBlob = new byte[0];
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00003A29 File Offset: 0x00001C29
		protected ECDiffieHellmanPublicKey(byte[] keyBlob)
		{
			if (keyBlob == null)
			{
				throw new ArgumentNullException("keyBlob");
			}
			this.m_keyBlob = keyBlob.Clone() as byte[];
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00003A50 File Offset: 0x00001C50
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00003A59 File Offset: 0x00001C59
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00003A5B File Offset: 0x00001C5B
		public virtual byte[] ToByteArray()
		{
			return this.m_keyBlob.Clone() as byte[];
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00003A6D File Offset: 0x00001C6D
		public virtual string ToXmlString()
		{
			throw new NotImplementedException(global::SR.GetString("Method not supported. Derived class must override."));
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000039F5 File Offset: 0x00001BF5
		public virtual ECParameters ExportParameters()
		{
			throw new NotSupportedException(global::SR.GetString("Method not supported. Derived class must override."));
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000039F5 File Offset: 0x00001BF5
		public virtual ECParameters ExportExplicitParameters()
		{
			throw new NotSupportedException(global::SR.GetString("Method not supported. Derived class must override."));
		}

		// Token: 0x04000329 RID: 809
		private byte[] m_keyBlob;
	}
}
