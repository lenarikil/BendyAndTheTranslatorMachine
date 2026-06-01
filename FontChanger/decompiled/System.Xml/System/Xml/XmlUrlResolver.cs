using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000248 RID: 584
	public class XmlUrlResolver : XmlResolver
	{
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x00084C14 File Offset: 0x00082E14
		private static XmlDownloadManager DownloadManager
		{
			get
			{
				if (XmlUrlResolver.s_DownloadManager == null)
				{
					object obj = new XmlDownloadManager();
					Interlocked.CompareExchange<object>(ref XmlUrlResolver.s_DownloadManager, obj, null);
				}
				return (XmlDownloadManager)XmlUrlResolver.s_DownloadManager;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x00084C45 File Offset: 0x00082E45
		public override ICredentials Credentials
		{
			set
			{
				this._credentials = value;
			}
		}

		// Token: 0x170003DA RID: 986
		// (set) Token: 0x060015B8 RID: 5560 RVA: 0x00084C4E File Offset: 0x00082E4E
		public IWebProxy Proxy
		{
			set
			{
				this._proxy = value;
			}
		}

		// Token: 0x170003DB RID: 987
		// (set) Token: 0x060015B9 RID: 5561 RVA: 0x00084C57 File Offset: 0x00082E57
		public RequestCachePolicy CachePolicy
		{
			set
			{
				this._cachePolicy = value;
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x00084C60 File Offset: 0x00082E60
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
			{
				return XmlUrlResolver.DownloadManager.GetStream(absoluteUri, this._credentials, this._proxy, this._cachePolicy);
			}
			throw new XmlException("Object type is not supported.", string.Empty);
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00084CC7 File Offset: 0x00082EC7
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return base.ResolveUri(baseUri, relativeUri);
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00084CD4 File Offset: 0x00082ED4
		public override async Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
			{
				return await XmlUrlResolver.DownloadManager.GetStreamAsync(absoluteUri, this._credentials, this._proxy, this._cachePolicy).ConfigureAwait(false);
			}
			throw new XmlException("Object type is not supported.", string.Empty);
		}

		// Token: 0x04001325 RID: 4901
		private static object s_DownloadManager;

		// Token: 0x04001326 RID: 4902
		private ICredentials _credentials;

		// Token: 0x04001327 RID: 4903
		private IWebProxy _proxy;

		// Token: 0x04001328 RID: 4904
		private RequestCachePolicy _cachePolicy;
	}
}
