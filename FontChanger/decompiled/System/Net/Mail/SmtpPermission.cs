using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x02000811 RID: 2065
	[Serializable]
	public sealed class SmtpPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x0600421D RID: 16925 RVA: 0x000E4979 File Offset: 0x000E2B79
		public SmtpPermission(bool unrestricted)
		{
			this.unrestricted = unrestricted;
			this.access = (unrestricted ? SmtpAccess.ConnectToUnrestrictedPort : SmtpAccess.None);
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x000E4995 File Offset: 0x000E2B95
		public SmtpPermission(PermissionState state)
		{
			this.unrestricted = state == PermissionState.Unrestricted;
			this.access = (this.unrestricted ? SmtpAccess.ConnectToUnrestrictedPort : SmtpAccess.None);
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x000E49B9 File Offset: 0x000E2BB9
		public SmtpPermission(SmtpAccess access)
		{
			this.access = access;
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x000E49C8 File Offset: 0x000E2BC8
		public SmtpAccess Access
		{
			get
			{
				return this.access;
			}
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x000E49D0 File Offset: 0x000E2BD0
		public void AddPermission(SmtpAccess access)
		{
			if (!this.unrestricted && access > this.access)
			{
				this.access = access;
			}
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x000E49EA File Offset: 0x000E2BEA
		public override IPermission Copy()
		{
			if (this.unrestricted)
			{
				return new SmtpPermission(true);
			}
			return new SmtpPermission(this.access);
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x000E4A08 File Offset: 0x000E2C08
		public override IPermission Intersect(IPermission target)
		{
			SmtpPermission smtpPermission = this.Cast(target);
			if (smtpPermission == null)
			{
				return null;
			}
			if (this.unrestricted && smtpPermission.unrestricted)
			{
				return new SmtpPermission(true);
			}
			if (this.access > smtpPermission.access)
			{
				return new SmtpPermission(smtpPermission.access);
			}
			return new SmtpPermission(this.access);
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x000E4A60 File Offset: 0x000E2C60
		public override bool IsSubsetOf(IPermission target)
		{
			SmtpPermission smtpPermission = this.Cast(target);
			if (smtpPermission == null)
			{
				return this.IsEmpty();
			}
			if (this.unrestricted)
			{
				return smtpPermission.unrestricted;
			}
			return this.access <= smtpPermission.access;
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x000E4A9F File Offset: 0x000E2C9F
		public bool IsUnrestricted()
		{
			return this.unrestricted;
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x000E4AA8 File Offset: 0x000E2CA8
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = PermissionHelper.Element(typeof(SmtpPermission), 1);
			if (this.unrestricted)
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			else
			{
				SmtpAccess smtpAccess = this.access;
				if (smtpAccess != SmtpAccess.Connect)
				{
					if (smtpAccess == SmtpAccess.ConnectToUnrestrictedPort)
					{
						securityElement.AddAttribute("Access", "ConnectToUnrestrictedPort");
					}
				}
				else
				{
					securityElement.AddAttribute("Access", "Connect");
				}
			}
			return securityElement;
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x000E4B14 File Offset: 0x000E2D14
		public override void FromXml(SecurityElement securityElement)
		{
			PermissionHelper.CheckSecurityElement(securityElement, "securityElement", 1, 1);
			if (securityElement.Tag != "IPermission")
			{
				throw new ArgumentException("securityElement");
			}
			if (PermissionHelper.IsUnrestricted(securityElement))
			{
				this.access = SmtpAccess.Connect;
				return;
			}
			this.access = SmtpAccess.None;
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x000E4B64 File Offset: 0x000E2D64
		public override IPermission Union(IPermission target)
		{
			SmtpPermission smtpPermission = this.Cast(target);
			if (smtpPermission == null)
			{
				return this.Copy();
			}
			if (this.unrestricted || smtpPermission.unrestricted)
			{
				return new SmtpPermission(true);
			}
			if (this.access > smtpPermission.access)
			{
				return new SmtpPermission(this.access);
			}
			return new SmtpPermission(smtpPermission.access);
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x000E4BBF File Offset: 0x000E2DBF
		private bool IsEmpty()
		{
			return !this.unrestricted && this.access == SmtpAccess.None;
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x000E4BD4 File Offset: 0x000E2DD4
		private SmtpPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			SmtpPermission smtpPermission = target as SmtpPermission;
			if (smtpPermission == null)
			{
				PermissionHelper.ThrowInvalidPermission(target, typeof(SmtpPermission));
			}
			return smtpPermission;
		}

		// Token: 0x04002781 RID: 10113
		private const int version = 1;

		// Token: 0x04002782 RID: 10114
		private bool unrestricted;

		// Token: 0x04002783 RID: 10115
		private SmtpAccess access;
	}
}
