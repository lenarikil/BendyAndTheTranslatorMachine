using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200005C RID: 92
	public sealed class SHA384Cng : SHA384
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x00005F84 File Offset: 0x00004184
		[SecurityCritical]
		public SHA384Cng()
		{
			this.hash = new SHA384Managed();
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00005F97 File Offset: 0x00004197
		[SecurityCritical]
		public override void Initialize()
		{
			this.hash.Initialize();
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00005FA4 File Offset: 0x000041A4
		[SecurityCritical]
		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
			this.hash.TransformBlock(array, ibStart, cbSize, null, 0);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00005FB7 File Offset: 0x000041B7
		[SecurityCritical]
		protected override byte[] HashFinal()
		{
			this.hash.TransformFinalBlock(SHA384Cng.Empty, 0, 0);
			this.HashValue = this.hash.Hash;
			return this.HashValue;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00005FE3 File Offset: 0x000041E3
		[SecurityCritical]
		protected override void Dispose(bool disposing)
		{
			((IDisposable)this.hash).Dispose();
			base.Dispose(disposing);
		}

		// Token: 0x04000364 RID: 868
		private static byte[] Empty = new byte[0];

		// Token: 0x04000365 RID: 869
		private SHA384 hash;
	}
}
