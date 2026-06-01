using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x0200031E RID: 798
	[Serializable]
	public sealed class SqlAlreadyFilledException : SqlTypeException
	{
		// Token: 0x060025EC RID: 9708 RVA: 0x000A9686 File Offset: 0x000A7886
		public SqlAlreadyFilledException()
			: this(SQLResource.AlreadyFilledMessage, null)
		{
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000A9694 File Offset: 0x000A7894
		public SqlAlreadyFilledException(string message)
			: this(message, null)
		{
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x000A95B6 File Offset: 0x000A77B6
		public SqlAlreadyFilledException(string message, Exception e)
			: base(message, e)
		{
			base.HResult = -2146232015;
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000A967C File Offset: 0x000A787C
		private SqlAlreadyFilledException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}
	}
}
