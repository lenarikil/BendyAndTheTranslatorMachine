using System;

namespace System.Diagnostics
{
	// Token: 0x0200021E RID: 542
	public class EventTypeFilter : TraceFilter
	{
		// Token: 0x06000FC3 RID: 4035 RVA: 0x000460BC File Offset: 0x000442BC
		public EventTypeFilter(SourceLevels level)
		{
			this.level = level;
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x000460CB File Offset: 0x000442CB
		public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
		{
			return (eventType & (TraceEventType)this.level) > (TraceEventType)0;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x000460D8 File Offset: 0x000442D8
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x000460E0 File Offset: 0x000442E0
		public SourceLevels EventType
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
			}
		}

		// Token: 0x040009A3 RID: 2467
		private SourceLevels level;
	}
}
