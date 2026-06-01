using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x0200002C RID: 44
	public abstract class MessageProcessingHandler : DelegatingHandler
	{
		// Token: 0x06000172 RID: 370 RVA: 0x00005E9A File Offset: 0x0000409A
		protected MessageProcessingHandler()
		{
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00005EA2 File Offset: 0x000040A2
		protected MessageProcessingHandler(HttpMessageHandler innerHandler)
			: base(innerHandler)
		{
		}

		// Token: 0x06000174 RID: 372
		protected abstract HttpRequestMessage ProcessRequest(HttpRequestMessage request, CancellationToken cancellationToken);

		// Token: 0x06000175 RID: 373
		protected abstract HttpResponseMessage ProcessResponse(HttpResponseMessage response, CancellationToken cancellationToken);

		// Token: 0x06000176 RID: 374 RVA: 0x00005EAC File Offset: 0x000040AC
		protected internal sealed override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			request = this.ProcessRequest(request, cancellationToken);
			HttpResponseMessage httpResponseMessage = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
			return this.ProcessResponse(httpResponseMessage, cancellationToken);
		}
	}
}
