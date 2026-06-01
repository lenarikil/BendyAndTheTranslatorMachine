using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000014 RID: 20
	public abstract class DelegatingHandler : HttpMessageHandler
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00003BC4 File Offset: 0x00001DC4
		protected DelegatingHandler()
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003BCC File Offset: 0x00001DCC
		protected DelegatingHandler(HttpMessageHandler innerHandler)
		{
			if (innerHandler == null)
			{
				throw new ArgumentNullException("innerHandler");
			}
			this.InnerHandler = innerHandler;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00003BE9 File Offset: 0x00001DE9
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00003BF1 File Offset: 0x00001DF1
		public HttpMessageHandler InnerHandler
		{
			get
			{
				return this.handler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("InnerHandler");
				}
				this.handler = value;
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003C08 File Offset: 0x00001E08
		protected override void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.InnerHandler != null)
				{
					this.InnerHandler.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003C36 File Offset: 0x00001E36
		protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (this.InnerHandler == null)
			{
				throw new InvalidOperationException("The inner handler has not been assigned.");
			}
			return this.InnerHandler.SendAsync(request, cancellationToken);
		}

		// Token: 0x04000051 RID: 81
		private bool disposed;

		// Token: 0x04000052 RID: 82
		private HttpMessageHandler handler;
	}
}
