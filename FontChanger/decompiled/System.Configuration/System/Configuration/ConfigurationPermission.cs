using System;
using System.Security;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public sealed class ConfigurationPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x0600015A RID: 346 RVA: 0x00006114 File Offset: 0x00004314
		public ConfigurationPermission(PermissionState state)
		{
			this.unrestricted = state == PermissionState.Unrestricted;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006126 File Offset: 0x00004326
		public override IPermission Copy()
		{
			return new ConfigurationPermission(this.unrestricted ? PermissionState.Unrestricted : PermissionState.None);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000613C File Offset: 0x0000433C
		public override void FromXml(SecurityElement securityElement)
		{
			if (securityElement == null)
			{
				throw new ArgumentNullException("securityElement");
			}
			if (securityElement.Tag != "IPermission")
			{
				throw new ArgumentException("securityElement");
			}
			string text = securityElement.Attribute("Unrestricted");
			if (text != null)
			{
				this.unrestricted = string.Compare(text, "true", StringComparison.InvariantCultureIgnoreCase) == 0;
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00006198 File Offset: 0x00004398
		public override IPermission Intersect(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			ConfigurationPermission configurationPermission = target as ConfigurationPermission;
			if (configurationPermission == null)
			{
				throw new ArgumentException("target");
			}
			return new ConfigurationPermission((this.unrestricted && configurationPermission.IsUnrestricted()) ? PermissionState.Unrestricted : PermissionState.None);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000061D8 File Offset: 0x000043D8
		public override IPermission Union(IPermission target)
		{
			if (target == null)
			{
				return this.Copy();
			}
			ConfigurationPermission configurationPermission = target as ConfigurationPermission;
			if (configurationPermission == null)
			{
				throw new ArgumentException("target");
			}
			return new ConfigurationPermission((this.unrestricted || configurationPermission.IsUnrestricted()) ? PermissionState.Unrestricted : PermissionState.None);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00006220 File Offset: 0x00004420
		public override bool IsSubsetOf(IPermission target)
		{
			if (target == null)
			{
				return !this.unrestricted;
			}
			ConfigurationPermission configurationPermission = target as ConfigurationPermission;
			if (configurationPermission == null)
			{
				throw new ArgumentException("target");
			}
			return !this.unrestricted || configurationPermission.IsUnrestricted();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000625F File Offset: 0x0000445F
		public bool IsUnrestricted()
		{
			return this.unrestricted;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006268 File Offset: 0x00004468
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("IPermission");
			securityElement.AddAttribute("class", base.GetType().AssemblyQualifiedName);
			securityElement.AddAttribute("version", "1");
			if (this.unrestricted)
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			return securityElement;
		}

		// Token: 0x0400009D RID: 157
		private bool unrestricted;
	}
}
