using System;
using System.Globalization;
using System.IO;
using System.Text;
using Unity;

namespace System.Net
{
	// Token: 0x02000690 RID: 1680
	public sealed class HttpListenerResponse : IDisposable
	{
		// Token: 0x0600352E RID: 13614 RVA: 0x000B9FB0 File Offset: 0x000B81B0
		internal HttpListenerResponse(HttpListenerContext context)
		{
			this.headers = new WebHeaderCollection();
			this.keep_alive = true;
			this.version = HttpVersion.Version11;
			this.status_code = 200;
			this.status_description = "OK";
			this.headers_lock = new object();
			base..ctor();
			this.context = context;
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x0600352F RID: 13615 RVA: 0x000BA008 File Offset: 0x000B8208
		internal bool ForceCloseChunked
		{
			get
			{
				return this.force_close_chunked;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x000BA010 File Offset: 0x000B8210
		// (set) Token: 0x06003531 RID: 13617 RVA: 0x000BA02B File Offset: 0x000B822B
		public Encoding ContentEncoding
		{
			get
			{
				if (this.content_encoding == null)
				{
					this.content_encoding = Encoding.Default;
				}
				return this.content_encoding;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				this.content_encoding = value;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06003532 RID: 13618 RVA: 0x000BA060 File Offset: 0x000B8260
		// (set) Token: 0x06003533 RID: 13619 RVA: 0x000BA068 File Offset: 0x000B8268
		public long ContentLength64
		{
			get
			{
				return this.content_length;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("Must be >= 0", "value");
				}
				this.cl_set = true;
				this.content_length = value;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06003534 RID: 13620 RVA: 0x000BA0C4 File Offset: 0x000B82C4
		// (set) Token: 0x06003535 RID: 13621 RVA: 0x000BA0CC File Offset: 0x000B82CC
		public string ContentType
		{
			get
			{
				return this.content_type;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				this.content_type = value;
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06003536 RID: 13622 RVA: 0x000BA101 File Offset: 0x000B8301
		// (set) Token: 0x06003537 RID: 13623 RVA: 0x000BA11C File Offset: 0x000B831C
		public CookieCollection Cookies
		{
			get
			{
				if (this.cookies == null)
				{
					this.cookies = new CookieCollection();
				}
				return this.cookies;
			}
			set
			{
				this.cookies = value;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06003538 RID: 13624 RVA: 0x000BA125 File Offset: 0x000B8325
		// (set) Token: 0x06003539 RID: 13625 RVA: 0x000BA12D File Offset: 0x000B832D
		public WebHeaderCollection Headers
		{
			get
			{
				return this.headers;
			}
			set
			{
				this.headers = value;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x000BA136 File Offset: 0x000B8336
		// (set) Token: 0x0600353B RID: 13627 RVA: 0x000BA13E File Offset: 0x000B833E
		public bool KeepAlive
		{
			get
			{
				return this.keep_alive;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				this.keep_alive = value;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x000BA173 File Offset: 0x000B8373
		public Stream OutputStream
		{
			get
			{
				if (this.output_stream == null)
				{
					this.output_stream = this.context.Connection.GetResponseStream();
				}
				return this.output_stream;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600353D RID: 13629 RVA: 0x000BA199 File Offset: 0x000B8399
		// (set) Token: 0x0600353E RID: 13630 RVA: 0x000BA1A4 File Offset: 0x000B83A4
		public Version ProtocolVersion
		{
			get
			{
				return this.version;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Major != 1 || (value.Minor != 0 && value.Minor != 1))
				{
					throw new ArgumentException("Must be 1.0 or 1.1", "value");
				}
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				this.version = value;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600353F RID: 13631 RVA: 0x000BA23B File Offset: 0x000B843B
		// (set) Token: 0x06003540 RID: 13632 RVA: 0x000BA243 File Offset: 0x000B8443
		public string RedirectLocation
		{
			get
			{
				return this.location;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				this.location = value;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x000BA278 File Offset: 0x000B8478
		// (set) Token: 0x06003542 RID: 13634 RVA: 0x000BA280 File Offset: 0x000B8480
		public bool SendChunked
		{
			get
			{
				return this.chunked;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				this.chunked = value;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x000BA2B5 File Offset: 0x000B84B5
		// (set) Token: 0x06003544 RID: 13636 RVA: 0x000BA2C0 File Offset: 0x000B84C0
		public int StatusCode
		{
			get
			{
				return this.status_code;
			}
			set
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				if (this.HeadersSent)
				{
					throw new InvalidOperationException("Cannot be changed after headers are sent.");
				}
				if (value < 100 || value > 999)
				{
					throw new ProtocolViolationException("StatusCode must be between 100 and 999.");
				}
				this.status_code = value;
				this.status_description = HttpStatusDescription.Get(value);
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x000BA324 File Offset: 0x000B8524
		// (set) Token: 0x06003546 RID: 13638 RVA: 0x000BA32C File Offset: 0x000B852C
		public string StatusDescription
		{
			get
			{
				return this.status_description;
			}
			set
			{
				this.status_description = value;
			}
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x000BA335 File Offset: 0x000B8535
		void IDisposable.Dispose()
		{
			this.Close(true);
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x000BA33E File Offset: 0x000B853E
		public void Abort()
		{
			if (this.disposed)
			{
				return;
			}
			this.Close(true);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000BA350 File Offset: 0x000B8550
		public void AddHeader(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name == "")
			{
				throw new ArgumentException("'name' cannot be empty", "name");
			}
			if (value.Length > 65535)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			this.headers.Set(name, value);
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000BA3AD File Offset: 0x000B85AD
		public void AppendCookie(Cookie cookie)
		{
			if (cookie == null)
			{
				throw new ArgumentNullException("cookie");
			}
			this.Cookies.Add(cookie);
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x000BA3CC File Offset: 0x000B85CC
		public void AppendHeader(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name == "")
			{
				throw new ArgumentException("'name' cannot be empty", "name");
			}
			if (value.Length > 65535)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			this.headers.Add(name, value);
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x000BA429 File Offset: 0x000B8629
		private void Close(bool force)
		{
			this.disposed = true;
			this.context.Connection.Close(force);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000BA443 File Offset: 0x000B8643
		public void Close()
		{
			if (this.disposed)
			{
				return;
			}
			this.Close(false);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000BA455 File Offset: 0x000B8655
		public void Close(byte[] responseEntity, bool willBlock)
		{
			if (this.disposed)
			{
				return;
			}
			if (responseEntity == null)
			{
				throw new ArgumentNullException("responseEntity");
			}
			this.ContentLength64 = (long)responseEntity.Length;
			this.OutputStream.Write(responseEntity, 0, (int)this.content_length);
			this.Close(false);
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x000BA494 File Offset: 0x000B8694
		public void CopyFrom(HttpListenerResponse templateResponse)
		{
			this.headers.Clear();
			this.headers.Add(templateResponse.headers);
			this.content_length = templateResponse.content_length;
			this.status_code = templateResponse.status_code;
			this.status_description = templateResponse.status_description;
			this.keep_alive = templateResponse.keep_alive;
			this.version = templateResponse.version;
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x000BA4F9 File Offset: 0x000B86F9
		public void Redirect(string url)
		{
			this.StatusCode = 302;
			this.location = url;
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x000BA510 File Offset: 0x000B8710
		private bool FindCookie(Cookie cookie)
		{
			string name = cookie.Name;
			string domain = cookie.Domain;
			string path = cookie.Path;
			foreach (object obj in this.cookies)
			{
				Cookie cookie2 = (Cookie)obj;
				if (!(name != cookie2.Name) && !(domain != cookie2.Domain) && path == cookie2.Path)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x000BA5B4 File Offset: 0x000B87B4
		internal void SendHeaders(bool closing, MemoryStream ms)
		{
			Encoding @default = this.content_encoding;
			if (@default == null)
			{
				@default = Encoding.Default;
			}
			if (this.content_type != null)
			{
				if (this.content_encoding != null && this.content_type.IndexOf("charset=", StringComparison.Ordinal) == -1)
				{
					string webName = this.content_encoding.WebName;
					this.headers.SetInternal("Content-Type", this.content_type + "; charset=" + webName);
				}
				else
				{
					this.headers.SetInternal("Content-Type", this.content_type);
				}
			}
			if (this.headers["Server"] == null)
			{
				this.headers.SetInternal("Server", "Mono-HTTPAPI/1.0");
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (this.headers["Date"] == null)
			{
				this.headers.SetInternal("Date", DateTime.UtcNow.ToString("r", invariantCulture));
			}
			if (!this.chunked)
			{
				if (!this.cl_set && closing)
				{
					this.cl_set = true;
					this.content_length = 0L;
				}
				if (this.cl_set)
				{
					this.headers.SetInternal("Content-Length", this.content_length.ToString(invariantCulture));
				}
			}
			Version protocolVersion = this.context.Request.ProtocolVersion;
			if (!this.cl_set && !this.chunked && protocolVersion >= HttpVersion.Version11)
			{
				this.chunked = true;
			}
			bool flag = this.status_code == 400 || this.status_code == 408 || this.status_code == 411 || this.status_code == 413 || this.status_code == 414 || this.status_code == 500 || this.status_code == 503;
			if (!flag)
			{
				flag = !this.context.Request.KeepAlive;
			}
			if (!this.keep_alive || flag)
			{
				this.headers.SetInternal("Connection", "close");
				flag = true;
			}
			if (this.chunked)
			{
				this.headers.SetInternal("Transfer-Encoding", "chunked");
			}
			int reuses = this.context.Connection.Reuses;
			if (reuses >= 100)
			{
				this.force_close_chunked = true;
				if (!flag)
				{
					this.headers.SetInternal("Connection", "close");
					flag = true;
				}
			}
			if (!flag)
			{
				this.headers.SetInternal("Keep-Alive", string.Format("timeout=15,max={0}", 100 - reuses));
				if (this.context.Request.ProtocolVersion <= HttpVersion.Version10)
				{
					this.headers.SetInternal("Connection", "keep-alive");
				}
			}
			if (this.location != null)
			{
				this.headers.SetInternal("Location", this.location);
			}
			if (this.cookies != null)
			{
				foreach (object obj in this.cookies)
				{
					Cookie cookie = (Cookie)obj;
					this.headers.SetInternal("Set-Cookie", HttpListenerResponse.CookieToClientString(cookie));
				}
			}
			StreamWriter streamWriter = new StreamWriter(ms, @default, 256);
			streamWriter.Write("HTTP/{0} {1} {2}\r\n", this.version, this.status_code, this.status_description);
			string text = HttpListenerResponse.FormatHeaders(this.headers);
			streamWriter.Write(text);
			streamWriter.Flush();
			int num = @default.GetPreamble().Length;
			if (this.output_stream == null)
			{
				this.output_stream = this.context.Connection.GetResponseStream();
			}
			ms.Position = (long)num;
			this.HeadersSent = true;
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x000BA970 File Offset: 0x000B8B70
		private static string FormatHeaders(WebHeaderCollection headers)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < headers.Count; i++)
			{
				string key = headers.GetKey(i);
				if (WebHeaderCollection.AllowMultiValues(key))
				{
					foreach (string text in headers.GetValues(i))
					{
						stringBuilder.Append(key).Append(": ").Append(text)
							.Append("\r\n");
					}
				}
				else
				{
					stringBuilder.Append(key).Append(": ").Append(headers.Get(i))
						.Append("\r\n");
				}
			}
			return stringBuilder.Append("\r\n").ToString();
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x000BAA28 File Offset: 0x000B8C28
		private static string CookieToClientString(Cookie cookie)
		{
			if (cookie.Name.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(64);
			if (cookie.Version > 0)
			{
				stringBuilder.Append("Version=").Append(cookie.Version).Append(";");
			}
			stringBuilder.Append(cookie.Name).Append("=").Append(cookie.Value);
			if (cookie.Path != null && cookie.Path.Length != 0)
			{
				stringBuilder.Append(";Path=").Append(HttpListenerResponse.QuotedString(cookie, cookie.Path));
			}
			if (cookie.Domain != null && cookie.Domain.Length != 0)
			{
				stringBuilder.Append(";Domain=").Append(HttpListenerResponse.QuotedString(cookie, cookie.Domain));
			}
			if (cookie.Port != null && cookie.Port.Length != 0)
			{
				stringBuilder.Append(";Port=").Append(cookie.Port);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x000BAB32 File Offset: 0x000B8D32
		private static string QuotedString(Cookie cookie, string value)
		{
			if (cookie.Version == 0 || HttpListenerResponse.IsToken(value))
			{
				return value;
			}
			return "\"" + value.Replace("\"", "\\\"") + "\"";
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x000BAB68 File Offset: 0x000B8D68
		private static bool IsToken(string value)
		{
			int length = value.Length;
			for (int i = 0; i < length; i++)
			{
				char c = value[i];
				if (c < ' ' || c >= '\u007f' || HttpListenerResponse.tspecials.IndexOf(c) != -1)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x000BABAC File Offset: 0x000B8DAC
		public void SetCookie(Cookie cookie)
		{
			if (cookie == null)
			{
				throw new ArgumentNullException("cookie");
			}
			if (this.cookies != null)
			{
				if (this.FindCookie(cookie))
				{
					throw new ArgumentException("The cookie already exists.");
				}
			}
			else
			{
				this.cookies = new CookieCollection();
			}
			this.cookies.Add(cookie);
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal HttpListenerResponse()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001EFE RID: 7934
		private bool disposed;

		// Token: 0x04001EFF RID: 7935
		private Encoding content_encoding;

		// Token: 0x04001F00 RID: 7936
		private long content_length;

		// Token: 0x04001F01 RID: 7937
		private bool cl_set;

		// Token: 0x04001F02 RID: 7938
		private string content_type;

		// Token: 0x04001F03 RID: 7939
		private CookieCollection cookies;

		// Token: 0x04001F04 RID: 7940
		private WebHeaderCollection headers;

		// Token: 0x04001F05 RID: 7941
		private bool keep_alive;

		// Token: 0x04001F06 RID: 7942
		private ResponseStream output_stream;

		// Token: 0x04001F07 RID: 7943
		private Version version;

		// Token: 0x04001F08 RID: 7944
		private string location;

		// Token: 0x04001F09 RID: 7945
		private int status_code;

		// Token: 0x04001F0A RID: 7946
		private string status_description;

		// Token: 0x04001F0B RID: 7947
		private bool chunked;

		// Token: 0x04001F0C RID: 7948
		private HttpListenerContext context;

		// Token: 0x04001F0D RID: 7949
		internal bool HeadersSent;

		// Token: 0x04001F0E RID: 7950
		internal object headers_lock;

		// Token: 0x04001F0F RID: 7951
		private bool force_close_chunked;

		// Token: 0x04001F10 RID: 7952
		private static string tspecials = "()<>@,;:\\\"/[]?={} \t";
	}
}
