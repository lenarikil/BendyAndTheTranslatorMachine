using System;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	// Token: 0x02000046 RID: 70
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public sealed class CngProvider : IEquatable<CngProvider>
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00003794 File Offset: 0x00001994
		public CngProvider(string provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (provider.Length == 0)
			{
				throw new ArgumentException(global::SR.GetString("The provider name '{0}' is invalid.", new object[] { provider }), "provider");
			}
			this.m_provider = provider;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000037E3 File Offset: 0x000019E3
		public string Provider
		{
			get
			{
				return this.m_provider;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000037EB File Offset: 0x000019EB
		public static bool operator ==(CngProvider left, CngProvider right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000037FC File Offset: 0x000019FC
		public static bool operator !=(CngProvider left, CngProvider right)
		{
			if (left == null)
			{
				return right != null;
			}
			return !left.Equals(right);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00003810 File Offset: 0x00001A10
		public override bool Equals(object obj)
		{
			return this.Equals(obj as CngProvider);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000381E File Offset: 0x00001A1E
		public bool Equals(CngProvider other)
		{
			return other != null && this.m_provider.Equals(other.Provider);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00003836 File Offset: 0x00001A36
		public override int GetHashCode()
		{
			return this.m_provider.GetHashCode();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00003843 File Offset: 0x00001A43
		public override string ToString()
		{
			return this.m_provider.ToString();
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00003850 File Offset: 0x00001A50
		public static CngProvider MicrosoftSmartCardKeyStorageProvider
		{
			get
			{
				if (CngProvider.s_msSmartCardKsp == null)
				{
					CngProvider.s_msSmartCardKsp = new CngProvider("Microsoft Smart Card Key Storage Provider");
				}
				return CngProvider.s_msSmartCardKsp;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00003879 File Offset: 0x00001A79
		public static CngProvider MicrosoftSoftwareKeyStorageProvider
		{
			get
			{
				if (CngProvider.s_msSoftwareKsp == null)
				{
					CngProvider.s_msSoftwareKsp = new CngProvider("Microsoft Software Key Storage Provider");
				}
				return CngProvider.s_msSoftwareKsp;
			}
		}

		// Token: 0x04000321 RID: 801
		private static volatile CngProvider s_msSmartCardKsp;

		// Token: 0x04000322 RID: 802
		private static volatile CngProvider s_msSoftwareKsp;

		// Token: 0x04000323 RID: 803
		private string m_provider;
	}
}
