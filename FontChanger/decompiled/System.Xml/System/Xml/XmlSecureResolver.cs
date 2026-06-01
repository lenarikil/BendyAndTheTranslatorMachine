using System;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000247 RID: 583
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class XmlSecureResolver : XmlResolver
	{
		// Token: 0x060015AD RID: 5549 RVA: 0x00084BBB File Offset: 0x00082DBB
		public XmlSecureResolver(XmlResolver resolver, string securityUrl)
			: this(resolver, null)
		{
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00084BBB File Offset: 0x00082DBB
		public XmlSecureResolver(XmlResolver resolver, Evidence evidence)
			: this(resolver, null)
		{
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00084BC5 File Offset: 0x00082DC5
		public XmlSecureResolver(XmlResolver resolver, PermissionSet permissionSet)
		{
			this.resolver = resolver;
		}

		// Token: 0x170003D7 RID: 983
		// (set) Token: 0x060015B0 RID: 5552 RVA: 0x00084BD4 File Offset: 0x00082DD4
		public override ICredentials Credentials
		{
			set
			{
				this.resolver.Credentials = value;
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00084BE2 File Offset: 0x00082DE2
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			return this.resolver.GetEntity(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00084BF2 File Offset: 0x00082DF2
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return this.resolver.ResolveUri(baseUri, relativeUri);
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x0001DA42 File Offset: 0x0001BC42
		public static Evidence CreateEvidenceForUrl(string securityUrl)
		{
			return null;
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00084C01 File Offset: 0x00082E01
		public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			return this.resolver.GetEntityAsync(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x04001324 RID: 4900
		private XmlResolver resolver;
	}
}
