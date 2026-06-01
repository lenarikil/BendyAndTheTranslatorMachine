using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200067E RID: 1662
	[Serializable]
	public sealed class DnsPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x06003456 RID: 13398 RVA: 0x000B656F File Offset: 0x000B476F
		public DnsPermission(PermissionState state)
		{
			this.m_noRestriction = state == PermissionState.Unrestricted;
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x000B6581 File Offset: 0x000B4781
		public override IPermission Copy()
		{
			return new DnsPermission(this.m_noRestriction ? PermissionState.Unrestricted : PermissionState.None);
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000B6594 File Offset: 0x000B4794
		public override IPermission Intersect(IPermission target)
		{
			DnsPermission dnsPermission = this.Cast(target);
			if (dnsPermission == null)
			{
				return null;
			}
			if (this.IsUnrestricted() && dnsPermission.IsUnrestricted())
			{
				return new DnsPermission(PermissionState.Unrestricted);
			}
			return null;
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000B65C8 File Offset: 0x000B47C8
		public override bool IsSubsetOf(IPermission target)
		{
			DnsPermission dnsPermission = this.Cast(target);
			if (dnsPermission == null)
			{
				return this.IsEmpty();
			}
			return dnsPermission.IsUnrestricted() || this.m_noRestriction == dnsPermission.m_noRestriction;
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x000B65FF File Offset: 0x000B47FF
		public bool IsUnrestricted()
		{
			return this.m_noRestriction;
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x000B6608 File Offset: 0x000B4808
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = PermissionHelper.Element(typeof(DnsPermission), 1);
			if (this.m_noRestriction)
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			return securityElement;
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x000B663F File Offset: 0x000B483F
		public override void FromXml(SecurityElement securityElement)
		{
			PermissionHelper.CheckSecurityElement(securityElement, "securityElement", 1, 1);
			if (securityElement.Tag != "IPermission")
			{
				throw new ArgumentException("securityElement");
			}
			this.m_noRestriction = PermissionHelper.IsUnrestricted(securityElement);
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x000B6678 File Offset: 0x000B4878
		public override IPermission Union(IPermission target)
		{
			DnsPermission dnsPermission = this.Cast(target);
			if (dnsPermission == null)
			{
				return this.Copy();
			}
			if (this.IsUnrestricted() || dnsPermission.IsUnrestricted())
			{
				return new DnsPermission(PermissionState.Unrestricted);
			}
			return new DnsPermission(PermissionState.None);
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x000B66B4 File Offset: 0x000B48B4
		private bool IsEmpty()
		{
			return !this.m_noRestriction;
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x000B66BF File Offset: 0x000B48BF
		private DnsPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			DnsPermission dnsPermission = target as DnsPermission;
			if (dnsPermission == null)
			{
				PermissionHelper.ThrowInvalidPermission(target, typeof(DnsPermission));
			}
			return dnsPermission;
		}

		// Token: 0x04001E8D RID: 7821
		private const int version = 1;

		// Token: 0x04001E8E RID: 7822
		private bool m_noRestriction;
	}
}
