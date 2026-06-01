using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000026 RID: 38
	public abstract class HttpMessageHandler : IDisposable
	{
		// Token: 0x06000130 RID: 304 RVA: 0x000057E6 File Offset: 0x000039E6
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000057EF File Offset: 0x000039EF
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000132 RID: 306
		protected internal abstract Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);
	}
}
