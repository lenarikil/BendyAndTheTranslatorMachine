using System;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x02000519 RID: 1305
	[Serializable]
	public sealed class InvalidDataException : SystemException
	{
		// Token: 0x06002A50 RID: 10832 RVA: 0x000918E2 File Offset: 0x0008FAE2
		public InvalidDataException()
			: base(global::Locale.GetText("Invalid data format."))
		{
			base.HResult = -2146233085;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000918FF File Offset: 0x0008FAFF
		public InvalidDataException(string message)
			: base(message)
		{
			base.HResult = -2146233085;
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x00091913 File Offset: 0x0008FB13
		public InvalidDataException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146233085;
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x0005573F File Offset: 0x0005393F
		private InvalidDataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0400167A RID: 5754
		private const int Result = -2146233085;
	}
}
