using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x0200039B RID: 923
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventLogSession : IDisposable
	{
		// Token: 0x06001B98 RID: 7064 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public EventLogSession()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogSession(string server)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x0000235B File Offset: 0x0000055B
		[SecurityCritical]
		public EventLogSession(string server, string domain, string user, SecureString password, SessionAuthentication logOnType)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x0005A05A File Offset: 0x0005825A
		public static EventLogSession GlobalSession
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x0000235B File Offset: 0x0000055B
		public void CancelCurrentOperations()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x0000235B File Offset: 0x0000055B
		public void ClearLog(string logName)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x0000235B File Offset: 0x0000055B
		public void ClearLog(string logName, string backupPath)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x0000235B File Offset: 0x0000055B
		public void ExportLog(string path, PathType pathType, string query, string targetFilePath)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x0000235B File Offset: 0x0000055B
		public void ExportLog(string path, PathType pathType, string query, string targetFilePath, bool tolerateQueryErrors)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x0000235B File Offset: 0x0000055B
		public void ExportLogAndMessages(string path, PathType pathType, string query, string targetFilePath)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x0000235B File Offset: 0x0000055B
		public void ExportLogAndMessages(string path, PathType pathType, string query, string targetFilePath, bool tolerateQueryErrors, CultureInfo targetCultureInfo)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x0005A05A File Offset: 0x0005825A
		public EventLogInformation GetLogInformation(string logName, PathType pathType)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x0005A6D7 File Offset: 0x000588D7
		[SecurityCritical]
		public IEnumerable<string> GetLogNames()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return 0;
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x0005A6D7 File Offset: 0x000588D7
		[SecurityCritical]
		public IEnumerable<string> GetProviderNames()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return 0;
		}
	}
}
