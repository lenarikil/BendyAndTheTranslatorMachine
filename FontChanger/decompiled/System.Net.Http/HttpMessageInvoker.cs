using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000027 RID: 39
	public class HttpMessageInvoker : IDisposable
	{
		// Token: 0x06000134 RID: 308 RVA: 0x000057F1 File Offset: 0x000039F1
		public HttpMessageInvoker(HttpMessageHandler handler)
			: this(handler, true)
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000057FB File Offset: 0x000039FB
		public HttpMessageInvoker(HttpMessageHandler handler, bool disposeHandler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.handler = handler;
			this.disposeHandler = disposeHandler;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000581F File Offset: 0x00003A1F
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005828 File Offset: 0x00003A28
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.disposeHandler && this.handler != null)
			{
				this.handler.Dispose();
				this.handler = null;
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000584F File Offset: 0x00003A4F
		public virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return this.handler.SendAsync(request, cancellationToken);
		}

		// Token: 0x040000A9 RID: 169
		private protected HttpMessageHandler handler;

		// Token: 0x040000AA RID: 170
		private readonly bool disposeHandler;
	}
}
