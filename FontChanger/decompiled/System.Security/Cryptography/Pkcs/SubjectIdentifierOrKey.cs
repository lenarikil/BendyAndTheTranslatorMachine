using System;
using Unity;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200008A RID: 138
	public sealed class SubjectIdentifierOrKey
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0001498F File Offset: 0x00012B8F
		internal SubjectIdentifierOrKey(SubjectIdentifierOrKeyType type, object value)
		{
			this.Type = type;
			this.Value = value;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x000149A5 File Offset: 0x00012BA5
		public SubjectIdentifierOrKeyType Type { get; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x000149AD File Offset: 0x00012BAD
		public object Value { get; }

		// Token: 0x0600049C RID: 1180 RVA: 0x000029A4 File Offset: 0x00000BA4
		internal SubjectIdentifierOrKey()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
