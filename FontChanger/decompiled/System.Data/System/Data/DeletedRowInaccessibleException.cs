using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x0200008A RID: 138
	[Serializable]
	public class DeletedRowInaccessibleException : DataException
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected DeletedRowInaccessibleException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001A60A File Offset: 0x0001880A
		public DeletedRowInaccessibleException()
			: base("Deleted rows inaccessible.")
		{
			base.HResult = -2146232031;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001A622 File Offset: 0x00018822
		public DeletedRowInaccessibleException(string s)
			: base(s)
		{
			base.HResult = -2146232031;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001A636 File Offset: 0x00018836
		public DeletedRowInaccessibleException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232031;
		}
	}
}
