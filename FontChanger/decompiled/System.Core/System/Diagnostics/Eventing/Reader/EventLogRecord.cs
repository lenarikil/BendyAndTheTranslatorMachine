using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003AE RID: 942
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class EventLogRecord : EventRecord
	{
		// Token: 0x06001C07 RID: 7175 RVA: 0x0000235B File Offset: 0x0000055B
		internal EventLogRecord()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0005A84C File Offset: 0x00058A4C
		public override Guid? ActivityId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x0005A05A File Offset: 0x0005825A
		public override EventBookmark Bookmark
		{
			[SecuritySafeCritical]
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001C0A RID: 7178 RVA: 0x0005A05A File Offset: 0x0005825A
		public string ContainerLog
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001C0B RID: 7179 RVA: 0x0005A868 File Offset: 0x00058A68
		public override int Id
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001C0C RID: 7180 RVA: 0x0005A884 File Offset: 0x00058A84
		public override long? Keywords
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001C0D RID: 7181 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public override IEnumerable<string> KeywordsDisplayNames
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001C0E RID: 7182 RVA: 0x0005A8A0 File Offset: 0x00058AA0
		public override byte? Level
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001C0F RID: 7183 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string LevelDisplayName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string LogName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string MachineName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IEnumerable<int> MatchedQueryIds
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x0005A8BC File Offset: 0x00058ABC
		public override short? Opcode
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string OpcodeDisplayName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001C15 RID: 7189 RVA: 0x0005A8D8 File Offset: 0x00058AD8
		public override int? ProcessId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public override IList<EventProperty> Properties
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x0005A8F4 File Offset: 0x00058AF4
		public override Guid? ProviderId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string ProviderName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x0005A910 File Offset: 0x00058B10
		public override int? Qualifiers
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x0005A92C File Offset: 0x00058B2C
		public override long? RecordId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x0005A948 File Offset: 0x00058B48
		public override Guid? RelatedActivityId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x0005A964 File Offset: 0x00058B64
		public override int? Task
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string TaskDisplayName
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x0005A980 File Offset: 0x00058B80
		public override int? ThreadId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x0005A99C File Offset: 0x00058B9C
		public override DateTime? TimeCreated
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x0005A05A File Offset: 0x0005825A
		public override SecurityIdentifier UserId
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x0005A9B8 File Offset: 0x00058BB8
		public override byte? Version
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x0000235B File Offset: 0x0000055B
		[SecuritySafeCritical]
		protected override void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string FormatDescription()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x0005A05A File Offset: 0x0005825A
		public override string FormatDescription(IEnumerable<object> values)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x0005A6D7 File Offset: 0x000588D7
		public IList<object> GetPropertyValues(EventLogPropertySelector propertySelector)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return 0;
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0005A05A File Offset: 0x0005825A
		[SecuritySafeCritical]
		public override string ToXml()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
