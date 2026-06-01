using System;
using System.Security.Cryptography.X509Certificates;

namespace System.Net
{
	// Token: 0x020005D5 RID: 1493
	public interface ICertificatePolicy
	{
		// Token: 0x06003028 RID: 12328
		bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem);
	}
}
