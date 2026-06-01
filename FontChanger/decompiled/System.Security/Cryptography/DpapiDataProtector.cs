using System;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x0200011C RID: 284
	public sealed class DpapiDataProtector : DataProtector
	{
		// Token: 0x06000730 RID: 1840 RVA: 0x000029A4 File Offset: 0x00000BA4
		[SecuritySafeCritical]
		[DataProtectionPermission(SecurityAction.Demand, Unrestricted = true)]
		public DpapiDataProtector(string appName, string primaryPurpose, string[] specificPurpose)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0001DFA4 File Offset: 0x0001C1A4
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x000029A4 File Offset: 0x00000BA4
		public DataProtectionScope Scope
		{
			[CompilerGenerated]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return DataProtectionScope.CurrentUser;
			}
			[CompilerGenerated]
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0001DFC0 File Offset: 0x0001C1C0
		public override bool IsReprotectRequired(byte[] encryptedData)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0001DFDB File Offset: 0x0001C1DB
		[SecuritySafeCritical]
		[DataProtectionPermission(SecurityAction.Assert, ProtectData = true)]
		protected override byte[] ProviderProtect(byte[] userData)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0001DFDB File Offset: 0x0001C1DB
		[SecuritySafeCritical]
		[DataProtectionPermission(SecurityAction.Assert, UnprotectData = true)]
		protected override byte[] ProviderUnprotect(byte[] encryptedData)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
