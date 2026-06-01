using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000154 RID: 340
	[Serializable]
	public class UriFormatException : FormatException, ISerializable
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00029735 File Offset: 0x00027935
		public UriFormatException()
		{
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002973D File Offset: 0x0002793D
		public UriFormatException(string textString)
			: base(textString)
		{
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00029746 File Offset: 0x00027946
		public UriFormatException(string textString, Exception e)
			: base(textString, e)
		{
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00029750 File Offset: 0x00027950
		protected UriFormatException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0002975A File Offset: 0x0002795A
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}
	}
}
