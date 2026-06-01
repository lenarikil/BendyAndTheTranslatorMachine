using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.ComponentModel.Design
{
	// Token: 0x0200043E RID: 1086
	[Serializable]
	public class CheckoutException : ExternalException
	{
		// Token: 0x06002381 RID: 9089 RVA: 0x00080FE3 File Offset: 0x0007F1E3
		public CheckoutException()
		{
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x00080FEB File Offset: 0x0007F1EB
		public CheckoutException(string message)
			: base(message)
		{
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x00080FF4 File Offset: 0x0007F1F4
		public CheckoutException(string message, int errorCode)
			: base(message, errorCode)
		{
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x00080FFE File Offset: 0x0007F1FE
		protected CheckoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x00081008 File Offset: 0x0007F208
		public CheckoutException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x040010AC RID: 4268
		private const int E_ABORT = -2147467260;

		// Token: 0x040010AD RID: 4269
		public static readonly CheckoutException Canceled = new CheckoutException("The checkout was canceled by the user.", -2147467260);
	}
}
