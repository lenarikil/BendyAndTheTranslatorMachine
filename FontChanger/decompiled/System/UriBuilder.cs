using System;

namespace System
{
	// Token: 0x02000146 RID: 326
	public class UriBuilder
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x0001FEF4 File Offset: 0x0001E0F4
		public UriBuilder()
		{
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0001FF70 File Offset: 0x0001E170
		public UriBuilder(string uri)
		{
			Uri uri2 = new Uri(uri, UriKind.RelativeOrAbsolute);
			if (uri2.IsAbsoluteUri)
			{
				this.Init(uri2);
				return;
			}
			uri = Uri.UriSchemeHttp + Uri.SchemeDelimiter + uri;
			this.Init(new Uri(uri));
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00020020 File Offset: 0x0001E220
		public UriBuilder(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this.Init(uri);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x000200B0 File Offset: 0x0001E2B0
		private void Init(Uri uri)
		{
			this._fragment = uri.Fragment;
			this._query = uri.Query;
			this._host = uri.Host;
			this._path = uri.AbsolutePath;
			this._port = uri.Port;
			this._scheme = uri.Scheme;
			this._schemeDelimiter = (uri.HasAuthority ? Uri.SchemeDelimiter : ":");
			string userInfo = uri.UserInfo;
			if (!string.IsNullOrEmpty(userInfo))
			{
				int num = userInfo.IndexOf(':');
				if (num != -1)
				{
					this._password = userInfo.Substring(num + 1);
					this._username = userInfo.Substring(0, num);
				}
				else
				{
					this._username = userInfo;
				}
			}
			this.SetFieldsFromUri(uri);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00020168 File Offset: 0x0001E368
		public UriBuilder(string schemeName, string hostName)
		{
			this.Scheme = schemeName;
			this.Host = hostName;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x000201EF File Offset: 0x0001E3EF
		public UriBuilder(string scheme, string host, int portNumber)
			: this(scheme, host)
		{
			this.Port = portNumber;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00020200 File Offset: 0x0001E400
		public UriBuilder(string scheme, string host, int port, string pathValue)
			: this(scheme, host, port)
		{
			this.Path = pathValue;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00020214 File Offset: 0x0001E414
		public UriBuilder(string scheme, string host, int port, string path, string extraValue)
			: this(scheme, host, port, path)
		{
			try
			{
				this.Extra = extraValue;
			}
			catch (Exception ex)
			{
				if (ex is OutOfMemoryException)
				{
					throw;
				}
				throw new ArgumentException("Extra portion of URI not valid.", "extraValue");
			}
		}

		// Token: 0x1700014D RID: 333
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x00020260 File Offset: 0x0001E460
		private string Extra
		{
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length <= 0)
				{
					this.Fragment = string.Empty;
					this.Query = string.Empty;
					return;
				}
				if (value[0] == '#')
				{
					this.Fragment = value.Substring(1);
					return;
				}
				if (value[0] == '?')
				{
					int num = value.IndexOf('#');
					if (num == -1)
					{
						num = value.Length;
					}
					else
					{
						this.Fragment = value.Substring(num + 1);
					}
					this.Query = value.Substring(1, num - 1);
					return;
				}
				throw new ArgumentException("Extra portion of URI not valid.", "value");
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00020300 File Offset: 0x0001E500
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x00020308 File Offset: 0x0001E508
		public string Fragment
		{
			get
			{
				return this._fragment;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length > 0 && value[0] != '#')
				{
					value = "#" + value;
				}
				this._fragment = value;
				this._changed = true;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00020343 File Offset: 0x0001E543
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0002034C File Offset: 0x0001E54C
		public string Host
		{
			get
			{
				return this._host;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._host = value;
				if (this._host.IndexOf(':') >= 0 && this._host[0] != '[')
				{
					this._host = "[" + this._host + "]";
				}
				this._changed = true;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x000203AC File Offset: 0x0001E5AC
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x000203B4 File Offset: 0x0001E5B4
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._password = value;
				this._changed = true;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x000203CE File Offset: 0x0001E5CE
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x000203D6 File Offset: 0x0001E5D6
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					value = "/";
				}
				this._path = Uri.InternalEscapeString(value.Replace('\\', '/'));
				this._changed = true;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00020406 File Offset: 0x0001E606
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x0002040E File Offset: 0x0001E60E
		public int Port
		{
			get
			{
				return this._port;
			}
			set
			{
				if (value < -1 || value > 65535)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._port = value;
				this._changed = true;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00020435 File Offset: 0x0001E635
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x0002043D File Offset: 0x0001E63D
		public string Query
		{
			get
			{
				return this._query;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value.Length > 0 && value[0] != '?')
				{
					value = "?" + value;
				}
				this._query = value;
				this._changed = true;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x00020478 File Offset: 0x0001E678
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x00020480 File Offset: 0x0001E680
		public string Scheme
		{
			get
			{
				return this._scheme;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				int num = value.IndexOf(':');
				if (num != -1)
				{
					value = value.Substring(0, num);
				}
				if (value.Length != 0)
				{
					if (!Uri.CheckSchemeName(value))
					{
						throw new ArgumentException("Invalid URI: The URI scheme is not valid.", "value");
					}
					value = value.ToLowerInvariant();
				}
				this._scheme = value;
				this._changed = true;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x000204E4 File Offset: 0x0001E6E4
		public Uri Uri
		{
			get
			{
				if (this._changed)
				{
					this._uri = new Uri(this.ToString());
					this.SetFieldsFromUri(this._uri);
					this._changed = false;
				}
				return this._uri;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00020518 File Offset: 0x0001E718
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x00020520 File Offset: 0x0001E720
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._username = value;
				this._changed = true;
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0002053A File Offset: 0x0001E73A
		public override bool Equals(object rparam)
		{
			return rparam != null && this.Uri.Equals(rparam.ToString());
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00020552 File Offset: 0x0001E752
		public override int GetHashCode()
		{
			return this.Uri.GetHashCode();
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00020560 File Offset: 0x0001E760
		private void SetFieldsFromUri(Uri uri)
		{
			this._fragment = uri.Fragment;
			this._query = uri.Query;
			this._host = uri.Host;
			this._path = uri.AbsolutePath;
			this._port = uri.Port;
			this._scheme = uri.Scheme;
			this._schemeDelimiter = (uri.HasAuthority ? Uri.SchemeDelimiter : ":");
			string userInfo = uri.UserInfo;
			if (userInfo.Length > 0)
			{
				int num = userInfo.IndexOf(':');
				if (num != -1)
				{
					this._password = userInfo.Substring(num + 1);
					this._username = userInfo.Substring(0, num);
					return;
				}
				this._username = userInfo;
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00020614 File Offset: 0x0001E814
		public override string ToString()
		{
			if (this._username.Length == 0 && this._password.Length > 0)
			{
				throw new UriFormatException("Invalid URI: The username:password construct is badly formed.");
			}
			if (this._scheme.Length != 0)
			{
				UriParser syntax = UriParser.GetSyntax(this._scheme);
				if (syntax != null)
				{
					this._schemeDelimiter = ((syntax.InFact(UriSyntaxFlags.MustHaveAuthority) || (this._host.Length != 0 && syntax.NotAny(UriSyntaxFlags.MailToLikeUri) && syntax.InFact(UriSyntaxFlags.OptionalAuthority))) ? Uri.SchemeDelimiter : ":");
				}
				else
				{
					this._schemeDelimiter = ((this._host.Length != 0) ? Uri.SchemeDelimiter : ":");
				}
			}
			string text = ((this._scheme.Length != 0) ? (this._scheme + this._schemeDelimiter) : string.Empty);
			return string.Concat(new string[]
			{
				text,
				this._username,
				(this._password.Length > 0) ? (":" + this._password) : string.Empty,
				(this._username.Length > 0) ? "@" : string.Empty,
				this._host,
				(this._port != -1 && this._host.Length > 0) ? (":" + this._port.ToString()) : string.Empty,
				(this._host.Length > 0 && this._path.Length != 0 && this._path[0] != '/') ? "/" : string.Empty,
				this._path,
				this._query,
				this._fragment
			});
		}

		// Token: 0x04000548 RID: 1352
		private bool _changed = true;

		// Token: 0x04000549 RID: 1353
		private string _fragment = string.Empty;

		// Token: 0x0400054A RID: 1354
		private string _host = "localhost";

		// Token: 0x0400054B RID: 1355
		private string _password = string.Empty;

		// Token: 0x0400054C RID: 1356
		private string _path = "/";

		// Token: 0x0400054D RID: 1357
		private int _port = -1;

		// Token: 0x0400054E RID: 1358
		private string _query = string.Empty;

		// Token: 0x0400054F RID: 1359
		private string _scheme = "http";

		// Token: 0x04000550 RID: 1360
		private string _schemeDelimiter = Uri.SchemeDelimiter;

		// Token: 0x04000551 RID: 1361
		private Uri _uri;

		// Token: 0x04000552 RID: 1362
		private string _username = string.Empty;
	}
}
