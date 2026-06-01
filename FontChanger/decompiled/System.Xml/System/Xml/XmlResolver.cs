using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000246 RID: 582
	public abstract class XmlResolver
	{
		// Token: 0x060015A7 RID: 5543
		public abstract object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn);

		// Token: 0x060015A8 RID: 5544 RVA: 0x00084B04 File Offset: 0x00082D04
		public virtual Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			if (baseUri == null || (!baseUri.IsAbsoluteUri && baseUri.OriginalString.Length == 0))
			{
				Uri uri = new Uri(relativeUri, UriKind.RelativeOrAbsolute);
				if (!uri.IsAbsoluteUri && uri.OriginalString.Length > 0)
				{
					uri = new Uri(Path.GetFullPath(relativeUri));
				}
				return uri;
			}
			if (relativeUri == null || relativeUri.Length == 0)
			{
				return baseUri;
			}
			if (!baseUri.IsAbsoluteUri)
			{
				throw new NotSupportedException(Res.GetString("Relative URIs are not supported."));
			}
			return new Uri(baseUri, relativeUri);
		}

		// Token: 0x170003D6 RID: 982
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x0000B528 File Offset: 0x00009728
		public virtual ICredentials Credentials
		{
			set
			{
			}
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00084B87 File Offset: 0x00082D87
		public virtual bool SupportsType(Uri absoluteUri, Type type)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			return type == null || type == typeof(Stream);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x0000349C File Offset: 0x0000169C
		public virtual Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			throw new NotImplementedException();
		}
	}
}
