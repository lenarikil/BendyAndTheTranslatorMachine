using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200076C RID: 1900
	public sealed class MailSettingsSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x000CD3D2 File Offset: 0x000CB5D2
		public SmtpSection Smtp
		{
			get
			{
				return (SmtpSection)base.Sections["smtp"];
			}
		}
	}
}
