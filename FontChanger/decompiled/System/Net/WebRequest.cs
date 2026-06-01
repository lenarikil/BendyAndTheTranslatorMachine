using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Net.Cache;
using System.Net.Configuration;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000612 RID: 1554
	[Serializable]
	public abstract class WebRequest : MarshalByRefObject, ISerializable
	{
		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x000AB1F1 File Offset: 0x000A93F1
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual IWebRequestCreate CreatorInstance
		{
			get
			{
				return WebRequest.webRequestCreate;
			}
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x00003917 File Offset: 0x00001B17
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void RegisterPortableWebRequestCreator(IWebRequestCreate creator)
		{
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x000AB1F8 File Offset: 0x000A93F8
		private static object InternalSyncObject
		{
			get
			{
				if (WebRequest.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref WebRequest.s_InternalSyncObject, obj, null);
				}
				return WebRequest.s_InternalSyncObject;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x000AB224 File Offset: 0x000A9424
		internal static TimerThread.Queue DefaultTimerQueue
		{
			get
			{
				return WebRequest.s_DefaultTimerQueue;
			}
		}

		// Token: 0x06003145 RID: 12613 RVA: 0x000AB22C File Offset: 0x000A942C
		private static WebRequest Create(Uri requestUri, bool useUriBase)
		{
			bool on = Logging.On;
			WebRequestPrefixElement webRequestPrefixElement = null;
			bool flag = false;
			string text;
			if (!useUriBase)
			{
				text = requestUri.AbsoluteUri;
			}
			else
			{
				text = requestUri.Scheme + ":";
			}
			int length = text.Length;
			ArrayList prefixList = WebRequest.PrefixList;
			for (int i = 0; i < prefixList.Count; i++)
			{
				webRequestPrefixElement = (WebRequestPrefixElement)prefixList[i];
				if (length >= webRequestPrefixElement.Prefix.Length && string.Compare(webRequestPrefixElement.Prefix, 0, text, 0, webRequestPrefixElement.Prefix.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				WebRequest webRequest = webRequestPrefixElement.Creator.Create(requestUri);
				bool on2 = Logging.On;
				return webRequest;
			}
			bool on3 = Logging.On;
			throw new NotSupportedException(SR.GetString("The URI prefix is not recognized."));
		}

		// Token: 0x06003146 RID: 12614 RVA: 0x000AB2EC File Offset: 0x000A94EC
		public static WebRequest Create(string requestUriString)
		{
			if (requestUriString == null)
			{
				throw new ArgumentNullException("requestUriString");
			}
			return WebRequest.Create(new Uri(requestUriString), false);
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x000AB308 File Offset: 0x000A9508
		public static WebRequest Create(Uri requestUri)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			return WebRequest.Create(requestUri, false);
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x000AB325 File Offset: 0x000A9525
		public static WebRequest CreateDefault(Uri requestUri)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			return WebRequest.Create(requestUri, true);
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x000AB342 File Offset: 0x000A9542
		public static HttpWebRequest CreateHttp(string requestUriString)
		{
			if (requestUriString == null)
			{
				throw new ArgumentNullException("requestUriString");
			}
			return WebRequest.CreateHttp(new Uri(requestUriString));
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x000AB360 File Offset: 0x000A9560
		public static HttpWebRequest CreateHttp(Uri requestUri)
		{
			if (requestUri == null)
			{
				throw new ArgumentNullException("requestUri");
			}
			if (requestUri.Scheme != Uri.UriSchemeHttp && requestUri.Scheme != Uri.UriSchemeHttps)
			{
				throw new NotSupportedException(SR.GetString("The URI prefix is not recognized."));
			}
			return (HttpWebRequest)WebRequest.CreateDefault(requestUri);
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x000AB3C0 File Offset: 0x000A95C0
		public static bool RegisterPrefix(string prefix, IWebRequestCreate creator)
		{
			bool flag = false;
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (creator == null)
			{
				throw new ArgumentNullException("creator");
			}
			object internalSyncObject = WebRequest.InternalSyncObject;
			lock (internalSyncObject)
			{
				ArrayList arrayList = (ArrayList)WebRequest.PrefixList.Clone();
				Uri uri;
				if (Uri.TryCreate(prefix, UriKind.Absolute, out uri))
				{
					string text = uri.AbsoluteUri;
					if (!prefix.EndsWith("/", StringComparison.Ordinal) && uri.GetComponents(UriComponents.Path | UriComponents.Query | UriComponents.Fragment, UriFormat.UriEscaped).Equals("/"))
					{
						text = text.Substring(0, text.Length - 1);
					}
					prefix = text;
				}
				int i;
				for (i = 0; i < arrayList.Count; i++)
				{
					WebRequestPrefixElement webRequestPrefixElement = (WebRequestPrefixElement)arrayList[i];
					if (prefix.Length > webRequestPrefixElement.Prefix.Length)
					{
						break;
					}
					if (prefix.Length == webRequestPrefixElement.Prefix.Length && string.Compare(webRequestPrefixElement.Prefix, prefix, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					arrayList.Insert(i, new WebRequestPrefixElement(prefix, creator));
					WebRequest.PrefixList = arrayList;
				}
			}
			return !flag;
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x0600314C RID: 12620 RVA: 0x000AB4F0 File Offset: 0x000A96F0
		// (set) Token: 0x0600314D RID: 12621 RVA: 0x000AB550 File Offset: 0x000A9750
		internal static ArrayList PrefixList
		{
			get
			{
				if (WebRequest.s_PrefixList == null)
				{
					object internalSyncObject = WebRequest.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (WebRequest.s_PrefixList == null)
						{
							WebRequest.s_PrefixList = WebRequest.PopulatePrefixList();
						}
					}
				}
				return WebRequest.s_PrefixList;
			}
			set
			{
				WebRequest.s_PrefixList = value;
			}
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x000AB55C File Offset: 0x000A975C
		private static ArrayList PopulatePrefixList()
		{
			ArrayList arrayList = new ArrayList();
			if (Console.IsRunningOnAndroid)
			{
				IWebRequestCreate webRequestCreate = new HttpRequestCreator();
				arrayList.Add(new WebRequestPrefixElement("http", webRequestCreate));
				arrayList.Add(new WebRequestPrefixElement("https", webRequestCreate));
				arrayList.Add(new WebRequestPrefixElement("file", new FileWebRequestCreator()));
				arrayList.Add(new WebRequestPrefixElement("ftp", new FtpWebRequestCreator()));
			}
			else
			{
				WebRequestModulesSection webRequestModulesSection = ConfigurationManager.GetSection("system.net/webRequestModules") as WebRequestModulesSection;
				if (webRequestModulesSection != null)
				{
					foreach (object obj in webRequestModulesSection.WebRequestModules)
					{
						WebRequestModuleElement webRequestModuleElement = (WebRequestModuleElement)obj;
						arrayList.Add(new WebRequestPrefixElement(webRequestModuleElement.Prefix, webRequestModuleElement.Type));
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x000AB648 File Offset: 0x000A9848
		protected WebRequest()
		{
			this.m_ImpersonationLevel = TokenImpersonationLevel.Delegation;
			this.m_AuthenticationLevel = AuthenticationLevel.MutualAuthRequested;
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x0002D758 File Offset: 0x0002B958
		protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x000AB65E File Offset: 0x000A985E
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x00003917 File Offset: 0x00001B17
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x000AB668 File Offset: 0x000A9868
		// (set) Token: 0x06003154 RID: 12628 RVA: 0x000AB67C File Offset: 0x000A987C
		public static RequestCachePolicy DefaultCachePolicy
		{
			get
			{
				return RequestCacheManager.GetBinding(string.Empty).Policy;
			}
			set
			{
				RequestCacheBinding binding = RequestCacheManager.GetBinding(string.Empty);
				RequestCacheManager.SetBinding(string.Empty, new RequestCacheBinding(binding.Cache, binding.Validator, value));
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06003155 RID: 12629 RVA: 0x000AB6B0 File Offset: 0x000A98B0
		// (set) Token: 0x06003156 RID: 12630 RVA: 0x000AB6B8 File Offset: 0x000A98B8
		public virtual RequestCachePolicy CachePolicy
		{
			get
			{
				return this.m_CachePolicy;
			}
			set
			{
				this.InternalSetCachePolicy(value);
			}
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x000AB6C4 File Offset: 0x000A98C4
		private void InternalSetCachePolicy(RequestCachePolicy policy)
		{
			if (this.m_CacheBinding != null && this.m_CacheBinding.Cache != null && this.m_CacheBinding.Validator != null && this.CacheProtocol == null && policy != null && policy.Level != RequestCacheLevel.BypassCache)
			{
				this.CacheProtocol = new RequestCacheProtocol(this.m_CacheBinding.Cache, this.m_CacheBinding.Validator.CreateValidator());
			}
			this.m_CachePolicy = policy;
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06003158 RID: 12632 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x06003159 RID: 12633 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual string Method
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual Uri RequestUri
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600315B RID: 12635 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x0600315C RID: 12636 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual string ConnectionGroupName
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x0600315E RID: 12638 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual WebHeaderCollection Headers
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x06003160 RID: 12640 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual long ContentLength
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06003161 RID: 12641 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x06003162 RID: 12642 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual string ContentType
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06003163 RID: 12643 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x06003164 RID: 12644 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual ICredentials Credentials
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06003165 RID: 12645 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x06003166 RID: 12646 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual bool UseDefaultCredentials
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06003167 RID: 12647 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x06003168 RID: 12648 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual IWebProxy Proxy
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06003169 RID: 12649 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x0600316A RID: 12650 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual bool PreAuthenticate
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600316B RID: 12651 RVA: 0x000A5C43 File Offset: 0x000A3E43
		// (set) Token: 0x0600316C RID: 12652 RVA: 0x000A5C43 File Offset: 0x000A3E43
		public virtual int Timeout
		{
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
			set
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual Stream GetRequestStream()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual WebResponse GetResponse()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual Stream EndGetRequestStream(IAsyncResult asyncResult)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000AB734 File Offset: 0x000A9934
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<Stream> GetRequestStreamAsync()
		{
			IWebProxy webProxy = null;
			try
			{
				webProxy = this.Proxy;
			}
			catch (NotImplementedException)
			{
			}
			if (ExecutionContext.IsFlowSuppressed() && (this.UseDefaultCredentials || this.Credentials != null || (webProxy != null && webProxy.Credentials != null)))
			{
				WindowsIdentity currentUser = this.SafeCaptureIdenity();
				return Task.Run<Stream>(delegate
				{
					Task<Stream> task;
					using (currentUser)
					{
						using (currentUser.Impersonate())
						{
							task = Task<Stream>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetRequestStream), new Func<IAsyncResult, Stream>(this.EndGetRequestStream), null);
						}
					}
					return task;
				});
			}
			return Task.Run<Stream>(() => Task<Stream>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetRequestStream), new Func<IAsyncResult, Stream>(this.EndGetRequestStream), null));
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000AB7BC File Offset: 0x000A99BC
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<WebResponse> GetResponseAsync()
		{
			IWebProxy webProxy = null;
			try
			{
				webProxy = this.Proxy;
			}
			catch (NotImplementedException)
			{
			}
			if (ExecutionContext.IsFlowSuppressed() && (this.UseDefaultCredentials || this.Credentials != null || (webProxy != null && webProxy.Credentials != null)))
			{
				WindowsIdentity currentUser = this.SafeCaptureIdenity();
				return Task.Run<WebResponse>(delegate
				{
					Task<WebResponse> task;
					using (currentUser)
					{
						using (currentUser.Impersonate())
						{
							task = Task<WebResponse>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetResponse), new Func<IAsyncResult, WebResponse>(this.EndGetResponse), null);
						}
					}
					return task;
				});
			}
			return Task.Run<WebResponse>(() => Task<WebResponse>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetResponse), new Func<IAsyncResult, WebResponse>(this.EndGetResponse), null));
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000AB844 File Offset: 0x000A9A44
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		private WindowsIdentity SafeCaptureIdenity()
		{
			return WindowsIdentity.GetCurrent();
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		public virtual void Abort()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06003177 RID: 12663 RVA: 0x000AB84B File Offset: 0x000A9A4B
		// (set) Token: 0x06003178 RID: 12664 RVA: 0x000AB853 File Offset: 0x000A9A53
		internal RequestCacheProtocol CacheProtocol
		{
			get
			{
				return this.m_CacheProtocol;
			}
			set
			{
				this.m_CacheProtocol = value;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06003179 RID: 12665 RVA: 0x000AB85C File Offset: 0x000A9A5C
		// (set) Token: 0x0600317A RID: 12666 RVA: 0x000AB864 File Offset: 0x000A9A64
		public AuthenticationLevel AuthenticationLevel
		{
			get
			{
				return this.m_AuthenticationLevel;
			}
			set
			{
				this.m_AuthenticationLevel = value;
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x0600317B RID: 12667 RVA: 0x000AB86D File Offset: 0x000A9A6D
		// (set) Token: 0x0600317C RID: 12668 RVA: 0x000AB875 File Offset: 0x000A9A75
		public TokenImpersonationLevel ImpersonationLevel
		{
			get
			{
				return this.m_ImpersonationLevel;
			}
			set
			{
				this.m_ImpersonationLevel = value;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x0600317D RID: 12669 RVA: 0x000AB880 File Offset: 0x000A9A80
		// (set) Token: 0x0600317E RID: 12670 RVA: 0x000AB8F0 File Offset: 0x000A9AF0
		internal static IWebProxy InternalDefaultWebProxy
		{
			get
			{
				if (!WebRequest.s_DefaultWebProxyInitialized)
				{
					object internalSyncObject = WebRequest.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (!WebRequest.s_DefaultWebProxyInitialized)
						{
							DefaultProxySectionInternal section = DefaultProxySectionInternal.GetSection();
							if (section != null)
							{
								WebRequest.s_DefaultWebProxy = section.WebProxy;
							}
							WebRequest.s_DefaultWebProxyInitialized = true;
						}
					}
				}
				return WebRequest.s_DefaultWebProxy;
			}
			set
			{
				if (!WebRequest.s_DefaultWebProxyInitialized)
				{
					object internalSyncObject = WebRequest.InternalSyncObject;
					lock (internalSyncObject)
					{
						WebRequest.s_DefaultWebProxy = value;
						WebRequest.s_DefaultWebProxyInitialized = true;
						return;
					}
				}
				WebRequest.s_DefaultWebProxy = value;
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600317F RID: 12671 RVA: 0x000AB94C File Offset: 0x000A9B4C
		// (set) Token: 0x06003180 RID: 12672 RVA: 0x000AB953 File Offset: 0x000A9B53
		public static IWebProxy DefaultWebProxy
		{
			get
			{
				return WebRequest.InternalDefaultWebProxy;
			}
			set
			{
				WebRequest.InternalDefaultWebProxy = value;
			}
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000AB95B File Offset: 0x000A9B5B
		public static IWebProxy GetSystemWebProxy()
		{
			return WebRequest.InternalGetSystemWebProxy();
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x000AB962 File Offset: 0x000A9B62
		internal static IWebProxy InternalGetSystemWebProxy()
		{
			return WebProxy.CreateDefaultProxy();
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x000AB969 File Offset: 0x000A9B69
		internal void SetupCacheProtocol(Uri uri)
		{
			this.m_CacheBinding = RequestCacheManager.GetBinding(uri.Scheme);
			this.InternalSetCachePolicy(this.m_CacheBinding.Policy);
			if (this.m_CachePolicy == null)
			{
				this.InternalSetCachePolicy(WebRequest.DefaultCachePolicy);
			}
		}

		// Token: 0x04001CA1 RID: 7329
		internal const int DefaultTimeout = 100000;

		// Token: 0x04001CA2 RID: 7330
		private static volatile ArrayList s_PrefixList;

		// Token: 0x04001CA3 RID: 7331
		private static object s_InternalSyncObject;

		// Token: 0x04001CA4 RID: 7332
		private static TimerThread.Queue s_DefaultTimerQueue = TimerThread.CreateQueue(100000);

		// Token: 0x04001CA5 RID: 7333
		private AuthenticationLevel m_AuthenticationLevel;

		// Token: 0x04001CA6 RID: 7334
		private TokenImpersonationLevel m_ImpersonationLevel;

		// Token: 0x04001CA7 RID: 7335
		private RequestCachePolicy m_CachePolicy;

		// Token: 0x04001CA8 RID: 7336
		private RequestCacheProtocol m_CacheProtocol;

		// Token: 0x04001CA9 RID: 7337
		private RequestCacheBinding m_CacheBinding;

		// Token: 0x04001CAA RID: 7338
		private static WebRequest.DesignerWebRequestCreate webRequestCreate = new WebRequest.DesignerWebRequestCreate();

		// Token: 0x04001CAB RID: 7339
		private static volatile IWebProxy s_DefaultWebProxy;

		// Token: 0x04001CAC RID: 7340
		private static volatile bool s_DefaultWebProxyInitialized;

		// Token: 0x02000613 RID: 1555
		internal class DesignerWebRequestCreate : IWebRequestCreate
		{
			// Token: 0x06003187 RID: 12679 RVA: 0x000ABA09 File Offset: 0x000A9C09
			public WebRequest Create(Uri uri)
			{
				return WebRequest.Create(uri);
			}
		}

		// Token: 0x02000614 RID: 1556
		internal class WebProxyWrapperOpaque : IAutoWebProxy, IWebProxy
		{
			// Token: 0x06003189 RID: 12681 RVA: 0x000ABA11 File Offset: 0x000A9C11
			internal WebProxyWrapperOpaque(WebProxy webProxy)
			{
				this.webProxy = webProxy;
			}

			// Token: 0x0600318A RID: 12682 RVA: 0x000ABA20 File Offset: 0x000A9C20
			public Uri GetProxy(Uri destination)
			{
				return this.webProxy.GetProxy(destination);
			}

			// Token: 0x0600318B RID: 12683 RVA: 0x000ABA2E File Offset: 0x000A9C2E
			public bool IsBypassed(Uri host)
			{
				return this.webProxy.IsBypassed(host);
			}

			// Token: 0x170009F3 RID: 2547
			// (get) Token: 0x0600318C RID: 12684 RVA: 0x000ABA3C File Offset: 0x000A9C3C
			// (set) Token: 0x0600318D RID: 12685 RVA: 0x000ABA49 File Offset: 0x000A9C49
			public ICredentials Credentials
			{
				get
				{
					return this.webProxy.Credentials;
				}
				set
				{
					this.webProxy.Credentials = value;
				}
			}

			// Token: 0x0600318E RID: 12686 RVA: 0x000ABA57 File Offset: 0x000A9C57
			public ProxyChain GetProxies(Uri destination)
			{
				return ((IAutoWebProxy)this.webProxy).GetProxies(destination);
			}

			// Token: 0x04001CAD RID: 7341
			protected readonly WebProxy webProxy;
		}

		// Token: 0x02000615 RID: 1557
		internal class WebProxyWrapper : WebRequest.WebProxyWrapperOpaque
		{
			// Token: 0x0600318F RID: 12687 RVA: 0x000ABA65 File Offset: 0x000A9C65
			internal WebProxyWrapper(WebProxy webProxy)
				: base(webProxy)
			{
			}

			// Token: 0x170009F4 RID: 2548
			// (get) Token: 0x06003190 RID: 12688 RVA: 0x000ABA6E File Offset: 0x000A9C6E
			internal WebProxy WebProxy
			{
				get
				{
					return this.webProxy;
				}
			}
		}
	}
}
