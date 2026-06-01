using System;
using System.Collections.Specialized;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200003E RID: 62
	public sealed class DpapiProtectedConfigurationProvider : ProtectedConfigurationProvider
	{
		// Token: 0x06000222 RID: 546 RVA: 0x0000774D File Offset: 0x0000594D
		[MonoNotSupported("DpapiProtectedConfigurationProvider depends on the Microsoft Data\nProtection API, and is unimplemented in Mono.  For portability's sake,\nit is suggested that you use the RsaProtectedConfigurationProvider.")]
		public override XmlNode Decrypt(XmlNode encryptedNode)
		{
			throw new NotSupportedException("DpapiProtectedConfigurationProvider depends on the Microsoft Data\nProtection API, and is unimplemented in Mono.  For portability's sake,\nit is suggested that you use the RsaProtectedConfigurationProvider.");
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000774D File Offset: 0x0000594D
		[MonoNotSupported("DpapiProtectedConfigurationProvider depends on the Microsoft Data\nProtection API, and is unimplemented in Mono.  For portability's sake,\nit is suggested that you use the RsaProtectedConfigurationProvider.")]
		public override XmlNode Encrypt(XmlNode node)
		{
			throw new NotSupportedException("DpapiProtectedConfigurationProvider depends on the Microsoft Data\nProtection API, and is unimplemented in Mono.  For portability's sake,\nit is suggested that you use the RsaProtectedConfigurationProvider.");
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000775C File Offset: 0x0000595C
		[MonoTODO]
		public override void Initialize(string name, NameValueCollection configurationValues)
		{
			base.Initialize(name, configurationValues);
			string text = configurationValues["useMachineProtection"];
			if (text != null && text.ToLowerInvariant() == "true")
			{
				this.useMachineProtection = true;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00007799 File Offset: 0x00005999
		public bool UseMachineProtection
		{
			get
			{
				return this.useMachineProtection;
			}
		}

		// Token: 0x040000E0 RID: 224
		private bool useMachineProtection;

		// Token: 0x040000E1 RID: 225
		private const string NotSupportedReason = "DpapiProtectedConfigurationProvider depends on the Microsoft Data\nProtection API, and is unimplemented in Mono.  For portability's sake,\nit is suggested that you use the RsaProtectedConfigurationProvider.";
	}
}
