using System;
using System.Runtime.Serialization;

namespace System.EnterpriseServices
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public sealed class RegistrationException : SystemException
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x000024D4 File Offset: 0x000006D4
		[MonoTODO]
		public RegistrationException(string msg)
			: base(msg)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000024DD File Offset: 0x000006DD
		public RegistrationException()
			: this("Registration error")
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000024EA File Offset: 0x000006EA
		public RegistrationException(string msg, Exception inner)
			: base(msg, inner)
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000024F4 File Offset: 0x000006F4
		public RegistrationErrorInfo[] ErrorInfo
		{
			get
			{
				return this.errorInfo;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002085 File Offset: 0x00000285
		[MonoTODO]
		public override void GetObjectData(SerializationInfo info, StreamingContext ctx)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000082 RID: 130
		private RegistrationErrorInfo[] errorInfo;
	}
}
