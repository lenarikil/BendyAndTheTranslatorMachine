using System;
using System.IO;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200003F RID: 63
	public interface IRelDecryptor
	{
		// Token: 0x060001A1 RID: 417
		Stream Decrypt(EncryptionMethod encryptionMethod, KeyInfo keyInfo, Stream toDecrypt);
	}
}
