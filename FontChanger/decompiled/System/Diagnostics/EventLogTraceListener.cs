using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000265 RID: 613
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class EventLogTraceListener : TraceListener
	{
		// Token: 0x0600132A RID: 4906 RVA: 0x00046FA4 File Offset: 0x000451A4
		public EventLogTraceListener()
		{
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x00051167 File Offset: 0x0004F367
		public EventLogTraceListener(EventLog eventLog)
		{
			if (eventLog == null)
			{
				throw new ArgumentNullException("eventLog");
			}
			this.event_log = eventLog;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x00051184 File Offset: 0x0004F384
		public EventLogTraceListener(string source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			this.event_log = new EventLog();
			this.event_log.Source = source;
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x000511B1 File Offset: 0x0004F3B1
		// (set) Token: 0x0600132E RID: 4910 RVA: 0x000511B9 File Offset: 0x0004F3B9
		public EventLog EventLog
		{
			get
			{
				return this.event_log;
			}
			set
			{
				this.event_log = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x000511C2 File Offset: 0x0004F3C2
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x000511DE File Offset: 0x0004F3DE
		public override string Name
		{
			get
			{
				if (this.name == null)
				{
					return this.event_log.Source;
				}
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x000511E7 File Offset: 0x0004F3E7
		public override void Close()
		{
			this.event_log.Close();
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000511F4 File Offset: 0x0004F3F4
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.event_log.Dispose();
			}
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00051204 File Offset: 0x0004F404
		public override void Write(string message)
		{
			this.TraceData(new TraceEventCache(), this.event_log.Source, TraceEventType.Information, 0, message);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0005121F File Offset: 0x0004F41F
		public override void WriteLine(string message)
		{
			this.Write(message);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00051228 File Offset: 0x0004F428
		[ComVisible(false)]
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType severity, int id, object data)
		{
			EventLogEntryType eventLogEntryType;
			if (severity - TraceEventType.Critical > 1)
			{
				if (severity != TraceEventType.Warning)
				{
					eventLogEntryType = EventLogEntryType.Information;
				}
				else
				{
					eventLogEntryType = EventLogEntryType.Warning;
				}
			}
			else
			{
				eventLogEntryType = EventLogEntryType.Error;
			}
			this.event_log.WriteEntry((data != null) ? data.ToString() : string.Empty, eventLogEntryType, id, 0);
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0005126C File Offset: 0x0004F46C
		[ComVisible(false)]
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType severity, int id, params object[] data)
		{
			string text = string.Empty;
			if (data != null)
			{
				string[] array = new string[data.Length];
				for (int i = 0; i < data.Length; i++)
				{
					array[i] = ((data[i] != null) ? data[i].ToString() : string.Empty);
				}
				text = string.Join(", ", array);
			}
			this.TraceData(eventCache, source, severity, id, text);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x000512CD File Offset: 0x0004F4CD
		[ComVisible(false)]
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string message)
		{
			this.TraceData(eventCache, source, severity, id, message);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x000512DC File Offset: 0x0004F4DC
		[ComVisible(false)]
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType severity, int id, string format, params object[] args)
		{
			this.TraceEvent(eventCache, source, severity, id, (format != null) ? string.Format(format, args) : null);
		}

		// Token: 0x04000ADC RID: 2780
		private EventLog event_log;

		// Token: 0x04000ADD RID: 2781
		private string name;
	}
}
