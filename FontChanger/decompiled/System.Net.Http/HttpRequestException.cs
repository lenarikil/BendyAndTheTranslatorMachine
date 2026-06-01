using System;

namespace System.Net.Http
{
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class HttpRequestException : Exception
	{
		// Token: 0x0600014A RID: 330 RVA: 0x0000599A File Offset: 0x00003B9A
		public HttpRequestException()
		{
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000059A2 File Offset: 0x00003BA2
		public HttpRequestException(string message)
			: base(message)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000059AB File Offset: 0x00003BAB
		public HttpRequestException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
