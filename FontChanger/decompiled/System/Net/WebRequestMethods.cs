using System;

namespace System.Net
{
	// Token: 0x02000618 RID: 1560
	public static class WebRequestMethods
	{
		// Token: 0x02000619 RID: 1561
		public static class Ftp
		{
			// Token: 0x04001CB2 RID: 7346
			public const string DownloadFile = "RETR";

			// Token: 0x04001CB3 RID: 7347
			public const string ListDirectory = "NLST";

			// Token: 0x04001CB4 RID: 7348
			public const string UploadFile = "STOR";

			// Token: 0x04001CB5 RID: 7349
			public const string DeleteFile = "DELE";

			// Token: 0x04001CB6 RID: 7350
			public const string AppendFile = "APPE";

			// Token: 0x04001CB7 RID: 7351
			public const string GetFileSize = "SIZE";

			// Token: 0x04001CB8 RID: 7352
			public const string UploadFileWithUniqueName = "STOU";

			// Token: 0x04001CB9 RID: 7353
			public const string MakeDirectory = "MKD";

			// Token: 0x04001CBA RID: 7354
			public const string RemoveDirectory = "RMD";

			// Token: 0x04001CBB RID: 7355
			public const string ListDirectoryDetails = "LIST";

			// Token: 0x04001CBC RID: 7356
			public const string GetDateTimestamp = "MDTM";

			// Token: 0x04001CBD RID: 7357
			public const string PrintWorkingDirectory = "PWD";

			// Token: 0x04001CBE RID: 7358
			public const string Rename = "RENAME";
		}

		// Token: 0x0200061A RID: 1562
		public static class Http
		{
			// Token: 0x04001CBF RID: 7359
			public const string Get = "GET";

			// Token: 0x04001CC0 RID: 7360
			public const string Connect = "CONNECT";

			// Token: 0x04001CC1 RID: 7361
			public const string Head = "HEAD";

			// Token: 0x04001CC2 RID: 7362
			public const string Put = "PUT";

			// Token: 0x04001CC3 RID: 7363
			public const string Post = "POST";

			// Token: 0x04001CC4 RID: 7364
			public const string MkCol = "MKCOL";
		}

		// Token: 0x0200061B RID: 1563
		public static class File
		{
			// Token: 0x04001CC5 RID: 7365
			public const string DownloadFile = "GET";

			// Token: 0x04001CC6 RID: 7366
			public const string UploadFile = "PUT";
		}
	}
}
