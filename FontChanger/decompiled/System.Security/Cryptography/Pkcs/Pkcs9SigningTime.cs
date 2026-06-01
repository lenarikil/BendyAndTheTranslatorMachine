using System;
using System.Threading;
using Internal.Cryptography;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200007E RID: 126
	public sealed class Pkcs9SigningTime : Pkcs9AttributeObject
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x00012C0B File Offset: 0x00010E0B
		public Pkcs9SigningTime()
			: this(DateTime.Now)
		{
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00012C18 File Offset: 0x00010E18
		public Pkcs9SigningTime(DateTime signingTime)
			: base("1.2.840.113549.1.9.5", Pkcs9SigningTime.Encode(signingTime))
		{
			this._lazySigningTime = new DateTime?(signingTime);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00012C37 File Offset: 0x00010E37
		public Pkcs9SigningTime(byte[] encodedSigningTime)
			: base("1.2.840.113549.1.9.5", encodedSigningTime)
		{
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00012C45 File Offset: 0x00010E45
		public DateTime SigningTime
		{
			get
			{
				if (this._lazySigningTime == null)
				{
					this._lazySigningTime = new DateTime?(Pkcs9SigningTime.Decode(base.RawData));
					Interlocked.MemoryBarrier();
				}
				return this._lazySigningTime.Value;
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00012C7A File Offset: 0x00010E7A
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this._lazySigningTime = null;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00012C90 File Offset: 0x00010E90
		private static DateTime Decode(byte[] rawData)
		{
			if (rawData == null)
			{
				return default(DateTime);
			}
			return PkcsPal.Instance.DecodeUtcTime(rawData);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00012CB5 File Offset: 0x00010EB5
		private static byte[] Encode(DateTime signingTime)
		{
			return PkcsPal.Instance.EncodeUtcTime(signingTime);
		}

		// Token: 0x04000296 RID: 662
		private DateTime? _lazySigningTime;
	}
}
