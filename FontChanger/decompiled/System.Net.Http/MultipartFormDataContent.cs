using System;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	// Token: 0x02000030 RID: 48
	public class MultipartFormDataContent : MultipartContent
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00006846 File Offset: 0x00004A46
		public MultipartFormDataContent()
			: base("form-data")
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006853 File Offset: 0x00004A53
		public MultipartFormDataContent(string boundary)
			: base("form-data", boundary)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006861 File Offset: 0x00004A61
		public override void Add(HttpContent content)
		{
			base.Add(content);
			this.AddContentDisposition(content, null, null);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006873 File Offset: 0x00004A73
		public void Add(HttpContent content, string name)
		{
			base.Add(content);
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException("name");
			}
			this.AddContentDisposition(content, name, null);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006898 File Offset: 0x00004A98
		public void Add(HttpContent content, string name, string fileName)
		{
			base.Add(content);
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException("name");
			}
			if (string.IsNullOrWhiteSpace(fileName))
			{
				throw new ArgumentException("fileName");
			}
			this.AddContentDisposition(content, name, fileName);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000068D0 File Offset: 0x00004AD0
		private void AddContentDisposition(HttpContent content, string name, string fileName)
		{
			HttpContentHeaders headers = content.Headers;
			if (headers.ContentDisposition != null)
			{
				return;
			}
			headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
			{
				Name = name,
				FileName = fileName,
				FileNameStar = fileName
			};
		}
	}
}
