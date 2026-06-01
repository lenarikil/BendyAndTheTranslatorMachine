using System;

namespace System.Diagnostics
{
	// Token: 0x0200022E RID: 558
	public abstract class TraceFilter
	{
		// Token: 0x06001068 RID: 4200
		public abstract bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data);

		// Token: 0x06001069 RID: 4201 RVA: 0x0004745C File Offset: 0x0004565C
		internal bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage)
		{
			return this.ShouldTrace(cache, source, eventType, id, formatOrMessage, null, null, null);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0004747C File Offset: 0x0004567C
		internal bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args)
		{
			return this.ShouldTrace(cache, source, eventType, id, formatOrMessage, args, null, null);
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0004749C File Offset: 0x0004569C
		internal bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1)
		{
			return this.ShouldTrace(cache, source, eventType, id, formatOrMessage, args, data1, null);
		}

		// Token: 0x040009E3 RID: 2531
		internal string initializeData;
	}
}
