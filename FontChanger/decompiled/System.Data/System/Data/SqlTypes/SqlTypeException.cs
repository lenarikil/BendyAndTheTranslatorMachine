using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x0200031A RID: 794
	[Serializable]
	public class SqlTypeException : SystemException
	{
		// Token: 0x060025D9 RID: 9689 RVA: 0x000A953B File Offset: 0x000A773B
		public SqlTypeException()
			: this("SqlType error.", null)
		{
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x000A9549 File Offset: 0x000A7749
		public SqlTypeException(string message)
			: this(message, null)
		{
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000A9553 File Offset: 0x000A7753
		public SqlTypeException(string message, Exception e)
			: base(message, e)
		{
			base.HResult = -2146232016;
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000A9568 File Offset: 0x000A7768
		protected SqlTypeException(SerializationInfo si, StreamingContext sc)
			: base(SqlTypeException.SqlTypeExceptionSerialization(si, sc), sc)
		{
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000A9578 File Offset: 0x000A7778
		private static SerializationInfo SqlTypeExceptionSerialization(SerializationInfo si, StreamingContext sc)
		{
			if (si != null && 1 == si.MemberCount)
			{
				new SqlTypeException(si.GetString("SqlTypeExceptionMessage")).GetObjectData(si, sc);
			}
			return si;
		}
	}
}
