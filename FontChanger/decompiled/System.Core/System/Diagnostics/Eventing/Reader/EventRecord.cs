using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003AB RID: 939
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class EventRecord : IDisposable
	{
		// Token: 0x06001BE3 RID: 7139 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventRecord()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001BE4 RID: 7140
		public abstract Guid? ActivityId { get; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001BE5 RID: 7141
		public abstract EventBookmark Bookmark { get; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001BE6 RID: 7142
		public abstract int Id { get; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001BE7 RID: 7143
		public abstract long? Keywords { get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001BE8 RID: 7144
		public abstract IEnumerable<string> KeywordsDisplayNames { get; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001BE9 RID: 7145
		public abstract byte? Level { get; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001BEA RID: 7146
		public abstract string LevelDisplayName { get; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001BEB RID: 7147
		public abstract string LogName { get; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001BEC RID: 7148
		public abstract string MachineName { get; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001BED RID: 7149
		public abstract short? Opcode { get; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001BEE RID: 7150
		public abstract string OpcodeDisplayName { get; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001BEF RID: 7151
		public abstract int? ProcessId { get; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001BF0 RID: 7152
		public abstract IList<EventProperty> Properties { get; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001BF1 RID: 7153
		public abstract Guid? ProviderId { get; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001BF2 RID: 7154
		public abstract string ProviderName { get; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001BF3 RID: 7155
		public abstract int? Qualifiers { get; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001BF4 RID: 7156
		public abstract long? RecordId { get; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001BF5 RID: 7157
		public abstract Guid? RelatedActivityId { get; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001BF6 RID: 7158
		public abstract int? Task { get; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001BF7 RID: 7159
		public abstract string TaskDisplayName { get; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001BF8 RID: 7160
		public abstract int? ThreadId { get; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001BF9 RID: 7161
		public abstract DateTime? TimeCreated { get; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001BFA RID: 7162
		public abstract SecurityIdentifier UserId { get; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001BFB RID: 7163
		public abstract byte? Version { get; }

		// Token: 0x06001BFC RID: 7164 RVA: 0x0000235B File Offset: 0x0000055B
		public void Dispose()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0000235B File Offset: 0x0000055B
		protected virtual void Dispose(bool disposing)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BFE RID: 7166
		public abstract string FormatDescription();

		// Token: 0x06001BFF RID: 7167
		public abstract string FormatDescription(IEnumerable<object> values);

		// Token: 0x06001C00 RID: 7168
		public abstract string ToXml();
	}
}
