using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x02000656 RID: 1622
	[Serializable]
	public class CookieException : FormatException, ISerializable
	{
		// Token: 0x06003318 RID: 13080 RVA: 0x00029735 File Offset: 0x00027935
		public CookieException()
		{
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x0002973D File Offset: 0x0002793D
		internal CookieException(string message)
			: base(message)
		{
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x00029746 File Offset: 0x00027946
		internal CookieException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x00029750 File Offset: 0x00027950
		protected CookieException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x0002975A File Offset: 0x0002795A
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x0002975A File Offset: 0x0002795A
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}
	}
}
