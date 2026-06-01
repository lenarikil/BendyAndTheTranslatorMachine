using System;

namespace System.Transactions
{
	// Token: 0x02000024 RID: 36
	[MonoTODO]
	public static class TransactionInterop
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static IDtcTransaction GetDtcTransaction(Transaction transaction)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static byte[] GetExportCookie(Transaction transaction, byte[] whereabouts)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static Transaction GetTransactionFromDtcTransaction(IDtcTransaction transactionNative)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static Transaction GetTransactionFromExportCookie(byte[] cookie)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static Transaction GetTransactionFromTransmitterPropagationToken(byte[] propagationToken)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static byte[] GetTransmitterPropagationToken(Transaction transaction)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000216A File Offset: 0x0000036A
		[MonoTODO]
		public static byte[] GetWhereabouts()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400005F RID: 95
		public static readonly Guid PromoterTypeDtc = new Guid("14229753-FFE1-428D-82B7-DF73045CB8DA");
	}
}
