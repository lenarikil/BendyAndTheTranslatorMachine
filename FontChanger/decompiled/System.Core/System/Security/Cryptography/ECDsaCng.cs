using System;
using System.IO;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	// Token: 0x0200004B RID: 75
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ECDsaCng : ECDsa
	{
		// Token: 0x0600019C RID: 412 RVA: 0x00003EC8 File Offset: 0x000020C8
		public ECDsaCng()
			: this(521)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00003ED5 File Offset: 0x000020D5
		public ECDsaCng(int keySize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00003ED5 File Offset: 0x000020D5
		[SecuritySafeCritical]
		public ECDsaCng(CngKey key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00003ED5 File Offset: 0x000020D5
		public ECDsaCng(ECCurve curve)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00003EE2 File Offset: 0x000020E2
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00003EEA File Offset: 0x000020EA
		public CngAlgorithm HashAlgorithm { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000023CA File Offset: 0x000005CA
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x000023CA File Offset: 0x000005CA
		public CngKey Key
		{
			get
			{
				throw new NotImplementedException();
			}
			private set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000023CA File Offset: 0x000005CA
		public override byte[] SignHash(byte[] hash)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000023CA File Offset: 0x000005CA
		public override bool VerifyHash(byte[] hash, byte[] signature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000023CA File Offset: 0x000005CA
		public void FromXmlString(string xml, ECKeyXmlFormat format)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000023CA File Offset: 0x000005CA
		public byte[] SignData(byte[] data)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000023CA File Offset: 0x000005CA
		public byte[] SignData(Stream data)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000023CA File Offset: 0x000005CA
		public byte[] SignData(byte[] data, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000023CA File Offset: 0x000005CA
		public string ToXmlString(ECKeyXmlFormat format)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000023CA File Offset: 0x000005CA
		public bool VerifyData(byte[] data, byte[] signature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000023CA File Offset: 0x000005CA
		public bool VerifyData(Stream data, byte[] signature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000023CA File Offset: 0x000005CA
		public bool VerifyData(byte[] data, int offset, int count, byte[] signature)
		{
			throw new NotImplementedException();
		}
	}
}
