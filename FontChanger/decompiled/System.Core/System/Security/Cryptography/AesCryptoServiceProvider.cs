using System;
using System.Security.Permissions;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x02000056 RID: 86
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class AesCryptoServiceProvider : Aes
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x00003F1A File Offset: 0x0000211A
		public AesCryptoServiceProvider()
		{
			this.FeedbackSizeValue = 8;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00003F29 File Offset: 0x00002129
		public override void GenerateIV()
		{
			this.IVValue = KeyBuilder.IV(this.BlockSizeValue >> 3);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00003F3E File Offset: 0x0000213E
		public override void GenerateKey()
		{
			this.KeyValue = KeyBuilder.Key(this.KeySizeValue >> 3);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00003F53 File Offset: 0x00002153
		public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv)
		{
			if (this.Mode == CipherMode.CFB && this.FeedbackSize > 64)
			{
				throw new CryptographicException("CFB with Feedbaack > 64 bits");
			}
			return new AesTransform(this, false, key, iv);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00003F7C File Offset: 0x0000217C
		public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv)
		{
			if (this.Mode == CipherMode.CFB && this.FeedbackSize > 64)
			{
				throw new CryptographicException("CFB with Feedbaack > 64 bits");
			}
			return new AesTransform(this, true, key, iv);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00003FA5 File Offset: 0x000021A5
		// (set) Token: 0x060001CA RID: 458 RVA: 0x00003FAD File Offset: 0x000021AD
		public override byte[] IV
		{
			get
			{
				return base.IV;
			}
			set
			{
				base.IV = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00003FB6 File Offset: 0x000021B6
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00003FBE File Offset: 0x000021BE
		public override byte[] Key
		{
			get
			{
				return base.Key;
			}
			set
			{
				base.Key = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00003FC7 File Offset: 0x000021C7
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00003FCF File Offset: 0x000021CF
		public override int KeySize
		{
			get
			{
				return base.KeySize;
			}
			set
			{
				base.KeySize = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00003FD8 File Offset: 0x000021D8
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00003FE0 File Offset: 0x000021E0
		public override int FeedbackSize
		{
			get
			{
				return base.FeedbackSize;
			}
			set
			{
				base.FeedbackSize = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00003FE9 File Offset: 0x000021E9
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00003FF1 File Offset: 0x000021F1
		public override CipherMode Mode
		{
			get
			{
				return base.Mode;
			}
			set
			{
				if (value == CipherMode.CTS)
				{
					throw new CryptographicException("CTS is not supported");
				}
				base.Mode = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00004009 File Offset: 0x00002209
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00004011 File Offset: 0x00002211
		public override PaddingMode Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000401A File Offset: 0x0000221A
		public override ICryptoTransform CreateDecryptor()
		{
			return this.CreateDecryptor(this.Key, this.IV);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000402E File Offset: 0x0000222E
		public override ICryptoTransform CreateEncryptor()
		{
			return this.CreateEncryptor(this.Key, this.IV);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00004042 File Offset: 0x00002242
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}
}
