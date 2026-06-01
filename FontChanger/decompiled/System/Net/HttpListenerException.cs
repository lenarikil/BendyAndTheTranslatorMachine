using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Net
{
	// Token: 0x020005CE RID: 1486
	[Serializable]
	public class HttpListenerException : Win32Exception
	{
		// Token: 0x0600300E RID: 12302 RVA: 0x0007B700 File Offset: 0x00079900
		public HttpListenerException()
			: base(Marshal.GetLastWin32Error())
		{
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000A5C91 File Offset: 0x000A3E91
		public HttpListenerException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000A5C9A File Offset: 0x000A3E9A
		public HttpListenerException(int errorCode, string message)
			: base(errorCode, message)
		{
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000A5CA4 File Offset: 0x000A3EA4
		protected HttpListenerException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x000A5CAE File Offset: 0x000A3EAE
		public override int ErrorCode
		{
			get
			{
				return base.NativeErrorCode;
			}
		}
	}
}
