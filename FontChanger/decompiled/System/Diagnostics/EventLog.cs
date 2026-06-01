using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000259 RID: 601
	[InstallerType(typeof(EventLogInstaller))]
	[MonitoringDescription("Represents an event log")]
	[DefaultEvent("EntryWritten")]
	public class EventLog : Component, ISupportInitialize
	{
		// Token: 0x06001280 RID: 4736 RVA: 0x0004FCB8 File Offset: 0x0004DEB8
		public EventLog()
			: this(string.Empty)
		{
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0004FCC5 File Offset: 0x0004DEC5
		public EventLog(string logName)
			: this(logName, ".")
		{
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0004FCD3 File Offset: 0x0004DED3
		public EventLog(string logName, string machineName)
			: this(logName, machineName, string.Empty)
		{
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0004FCE4 File Offset: 0x0004DEE4
		public EventLog(string logName, string machineName, string source)
		{
			if (logName == null)
			{
				throw new ArgumentNullException("logName");
			}
			if (machineName == null || machineName.Trim().Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for parameter 'machineName'.", machineName));
			}
			this.source = source;
			this.machineName = machineName;
			this.logName = logName;
			this.Impl = EventLog.CreateEventLogImpl(this);
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x0004FD4C File Offset: 0x0004DF4C
		// (set) Token: 0x06001285 RID: 4741 RVA: 0x0004FD54 File Offset: 0x0004DF54
		[Browsable(false)]
		[DefaultValue(false)]
		[MonitoringDescription("If enabled raises event when a log is written.")]
		public bool EnableRaisingEvents
		{
			get
			{
				return this.doRaiseEvents;
			}
			set
			{
				if (value == this.doRaiseEvents)
				{
					return;
				}
				if (value)
				{
					this.Impl.EnableNotification();
				}
				else
				{
					this.Impl.DisableNotification();
				}
				this.doRaiseEvents = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x0004FD82 File Offset: 0x0004DF82
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[MonitoringDescription("The entries in the log.")]
		public EventLogEntryCollection Entries
		{
			get
			{
				return new EventLogEntryCollection(this.Impl);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0004FD8F File Offset: 0x0004DF8F
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x0004FDB4 File Offset: 0x0004DFB4
		[ReadOnly(true)]
		[DefaultValue("")]
		[RecommendedAsConfigurable(true)]
		[TypeConverter("System.Diagnostics.Design.LogConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[MonitoringDescription("Name of the log that is read and written.")]
		public string Log
		{
			get
			{
				if (this.source != null && this.source.Length > 0)
				{
					return this.GetLogName();
				}
				return this.logName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.Compare(this.logName, value, true) != 0)
				{
					this.logName = value;
					this.Reset();
				}
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0004FDE0 File Offset: 0x0004DFE0
		[Browsable(false)]
		public string LogDisplayName
		{
			get
			{
				return this.Impl.LogDisplayName;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0004FDED File Offset: 0x0004DFED
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x0004FDF8 File Offset: 0x0004DFF8
		[RecommendedAsConfigurable(true)]
		[DefaultValue(".")]
		[ReadOnly(true)]
		[MonitoringDescription("Name of the machine that this log get written to.")]
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
			set
			{
				if (value == null || value.Trim().Length == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid value {0} for property MachineName.", value));
				}
				if (string.Compare(this.machineName, value, true) != 0)
				{
					this.Close();
					this.machineName = value;
				}
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x0004FE47 File Offset: 0x0004E047
		// (set) Token: 0x0600128D RID: 4749 RVA: 0x0004FE50 File Offset: 0x0004E050
		[ReadOnly(true)]
		[DefaultValue("")]
		[MonitoringDescription("The application name that writes the log.")]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[RecommendedAsConfigurable(true)]
		public string Source
		{
			get
			{
				return this.source;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (this.source == null || (this.source.Length == 0 && (this.logName == null || this.logName.Length == 0)))
				{
					this.source = value;
					return;
				}
				if (string.Compare(this.source, value, true) != 0)
				{
					this.source = value;
					this.Reset();
				}
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x0004FEB5 File Offset: 0x0004E0B5
		// (set) Token: 0x0600128F RID: 4751 RVA: 0x0004FEBD File Offset: 0x0004E0BD
		[MonitoringDescription("An object that synchronizes event handler calls.")]
		[Browsable(false)]
		[DefaultValue(null)]
		public ISynchronizeInvoke SynchronizingObject
		{
			get
			{
				return this.synchronizingObject;
			}
			set
			{
				this.synchronizingObject = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x0004FEC6 File Offset: 0x0004E0C6
		[MonoTODO]
		[Browsable(false)]
		[ComVisible(false)]
		public OverflowAction OverflowAction
		{
			get
			{
				return this.Impl.OverflowAction;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0004FED3 File Offset: 0x0004E0D3
		[ComVisible(false)]
		[MonoTODO]
		[Browsable(false)]
		public int MinimumRetentionDays
		{
			get
			{
				return this.Impl.MinimumRetentionDays;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x0004FEE0 File Offset: 0x0004E0E0
		// (set) Token: 0x06001293 RID: 4755 RVA: 0x0004FEED File Offset: 0x0004E0ED
		[MonoTODO]
		[ComVisible(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public long MaximumKilobytes
		{
			get
			{
				return this.Impl.MaximumKilobytes;
			}
			set
			{
				this.Impl.MaximumKilobytes = value;
			}
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x0004FEFB File Offset: 0x0004E0FB
		[MonoTODO]
		[ComVisible(false)]
		public void ModifyOverflowPolicy(OverflowAction action, int retentionDays)
		{
			this.Impl.ModifyOverflowPolicy(action, retentionDays);
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x0004FF0A File Offset: 0x0004E10A
		[ComVisible(false)]
		[MonoTODO]
		public void RegisterDisplayName(string resourceFile, long resourceId)
		{
			this.Impl.RegisterDisplayName(resourceFile, resourceId);
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x0004FF19 File Offset: 0x0004E119
		public void BeginInit()
		{
			this.Impl.BeginInit();
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x0004FF28 File Offset: 0x0004E128
		public void Clear()
		{
			string log = this.Log;
			if (log == null || log.Length == 0)
			{
				throw new ArgumentException("Log property value has not been specified.");
			}
			if (!EventLog.Exists(log, this.MachineName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Event Log '{0}' does not exist on computer '{1}'.", log, this.machineName));
			}
			this.Impl.Clear();
			this.Reset();
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0004FF8D File Offset: 0x0004E18D
		public void Close()
		{
			this.Impl.Close();
			this.EnableRaisingEvents = false;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x0004FFA4 File Offset: 0x0004E1A4
		internal void Reset()
		{
			bool enableRaisingEvents = this.EnableRaisingEvents;
			this.Close();
			this.EnableRaisingEvents = enableRaisingEvents;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x0004FFC5 File Offset: 0x0004E1C5
		public static void CreateEventSource(string source, string logName)
		{
			EventLog.CreateEventSource(source, logName, ".");
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x0004FFD3 File Offset: 0x0004E1D3
		[Obsolete("use CreateEventSource(EventSourceCreationData) instead")]
		public static void CreateEventSource(string source, string logName, string machineName)
		{
			EventLog.CreateEventSource(new EventSourceCreationData(source, logName, machineName));
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x0004FFE4 File Offset: 0x0004E1E4
		[MonoNotSupported("remote machine is not supported")]
		public static void CreateEventSource(EventSourceCreationData sourceData)
		{
			if (sourceData.Source == null || sourceData.Source.Length == 0)
			{
				throw new ArgumentException("Source property value has not been specified.");
			}
			if (sourceData.LogName == null || sourceData.LogName.Length == 0)
			{
				throw new ArgumentException("Log property value has not been specified.");
			}
			if (EventLog.SourceExists(sourceData.Source, sourceData.MachineName))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Source '{0}' already exists on '{1}'.", sourceData.Source, sourceData.MachineName));
			}
			EventLog.CreateEventLogImpl(sourceData.LogName, sourceData.MachineName, sourceData.Source).CreateEventSource(sourceData);
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x00050082 File Offset: 0x0004E282
		public static void Delete(string logName)
		{
			EventLog.Delete(logName, ".");
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00050090 File Offset: 0x0004E290
		[MonoNotSupported("remote machine is not supported")]
		public static void Delete(string logName, string machineName)
		{
			if (machineName == null || machineName.Trim().Length == 0)
			{
				throw new ArgumentException("Invalid format for argument machineName.");
			}
			if (logName == null || logName.Length == 0)
			{
				throw new ArgumentException("Log to delete was not specified.");
			}
			EventLog.CreateEventLogImpl(logName, machineName, string.Empty).Delete(logName, machineName);
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000500E1 File Offset: 0x0004E2E1
		public static void DeleteEventSource(string source)
		{
			EventLog.DeleteEventSource(source, ".");
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000500EE File Offset: 0x0004E2EE
		[MonoNotSupported("remote machine is not supported")]
		public static void DeleteEventSource(string source, string machineName)
		{
			if (machineName == null || machineName.Trim().Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for parameter 'machineName'.", machineName));
			}
			EventLog.CreateEventLogImpl(string.Empty, machineName, source).DeleteEventSource(source, machineName);
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00050129 File Offset: 0x0004E329
		protected override void Dispose(bool disposing)
		{
			if (this.Impl != null)
			{
				this.Impl.Dispose(disposing);
			}
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0005013F File Offset: 0x0004E33F
		public void EndInit()
		{
			this.Impl.EndInit();
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0005014C File Offset: 0x0004E34C
		public static bool Exists(string logName)
		{
			return EventLog.Exists(logName, ".");
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00050159 File Offset: 0x0004E359
		[MonoNotSupported("remote machine is not supported")]
		public static bool Exists(string logName, string machineName)
		{
			if (machineName == null || machineName.Trim().Length == 0)
			{
				throw new ArgumentException("Invalid format for argument machineName.");
			}
			return logName != null && logName.Length != 0 && EventLog.CreateEventLogImpl(logName, machineName, string.Empty).Exists(logName, machineName);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00050196 File Offset: 0x0004E396
		public static EventLog[] GetEventLogs()
		{
			return EventLog.GetEventLogs(".");
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000501A2 File Offset: 0x0004E3A2
		[MonoNotSupported("remote machine is not supported")]
		public static EventLog[] GetEventLogs(string machineName)
		{
			return EventLog.CreateEventLogImpl(new EventLog()).GetEventLogs(machineName);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000501B4 File Offset: 0x0004E3B4
		[MonoNotSupported("remote machine is not supported")]
		public static string LogNameFromSourceName(string source, string machineName)
		{
			if (machineName == null || machineName.Trim().Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for parameter 'MachineName'.", machineName));
			}
			return EventLog.CreateEventLogImpl(string.Empty, machineName, source).LogNameFromSourceName(source, machineName);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000501EF File Offset: 0x0004E3EF
		public static bool SourceExists(string source)
		{
			return EventLog.SourceExists(source, ".");
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000501FC File Offset: 0x0004E3FC
		[MonoNotSupported("remote machine is not supported")]
		public static bool SourceExists(string source, string machineName)
		{
			if (machineName == null || machineName.Trim().Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for parameter 'machineName'.", machineName));
			}
			return EventLog.CreateEventLogImpl(string.Empty, machineName, source).SourceExists(source, machineName);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00050237 File Offset: 0x0004E437
		public void WriteEntry(string message)
		{
			this.WriteEntry(message, EventLogEntryType.Information);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00050241 File Offset: 0x0004E441
		public void WriteEntry(string message, EventLogEntryType type)
		{
			this.WriteEntry(message, type, 0);
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0005024C File Offset: 0x0004E44C
		public void WriteEntry(string message, EventLogEntryType type, int eventID)
		{
			this.WriteEntry(message, type, eventID, 0);
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00050258 File Offset: 0x0004E458
		public void WriteEntry(string message, EventLogEntryType type, int eventID, short category)
		{
			this.WriteEntry(message, type, eventID, category, null);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00050266 File Offset: 0x0004E466
		public void WriteEntry(string message, EventLogEntryType type, int eventID, short category, byte[] rawData)
		{
			this.WriteEntry(new string[] { message }, type, (long)eventID, category, rawData);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0005027F File Offset: 0x0004E47F
		public static void WriteEntry(string source, string message)
		{
			EventLog.WriteEntry(source, message, EventLogEntryType.Information);
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00050289 File Offset: 0x0004E489
		public static void WriteEntry(string source, string message, EventLogEntryType type)
		{
			EventLog.WriteEntry(source, message, type, 0);
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00050294 File Offset: 0x0004E494
		public static void WriteEntry(string source, string message, EventLogEntryType type, int eventID)
		{
			EventLog.WriteEntry(source, message, type, eventID, 0);
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x000502A0 File Offset: 0x0004E4A0
		public static void WriteEntry(string source, string message, EventLogEntryType type, int eventID, short category)
		{
			EventLog.WriteEntry(source, message, type, eventID, category, null);
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000502B0 File Offset: 0x0004E4B0
		public static void WriteEntry(string source, string message, EventLogEntryType type, int eventID, short category, byte[] rawData)
		{
			using (EventLog eventLog = new EventLog())
			{
				eventLog.Source = source;
				eventLog.WriteEntry(message, type, eventID, category, rawData);
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x000502F4 File Offset: 0x0004E4F4
		[ComVisible(false)]
		public void WriteEvent(EventInstance instance, params object[] values)
		{
			this.WriteEvent(instance, null, values);
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00050300 File Offset: 0x0004E500
		[ComVisible(false)]
		public void WriteEvent(EventInstance instance, byte[] data, params object[] values)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			string[] array;
			if (values != null)
			{
				array = new string[values.Length];
				for (int i = 0; i < values.Length; i++)
				{
					if (values[i] == null)
					{
						array[i] = string.Empty;
					}
					else
					{
						array[i] = values[i].ToString();
					}
				}
			}
			else
			{
				array = new string[0];
			}
			this.WriteEntry(array, instance.EntryType, instance.InstanceId, (short)instance.CategoryId, data);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00050375 File Offset: 0x0004E575
		public static void WriteEvent(string source, EventInstance instance, params object[] values)
		{
			EventLog.WriteEvent(source, instance, null, values);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00050380 File Offset: 0x0004E580
		public static void WriteEvent(string source, EventInstance instance, byte[] data, params object[] values)
		{
			using (EventLog eventLog = new EventLog())
			{
				eventLog.Source = source;
				eventLog.WriteEvent(instance, data, values);
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000503C0 File Offset: 0x0004E5C0
		internal void OnEntryWritten(EventLogEntry newEntry)
		{
			if (this.doRaiseEvents && this.EntryWritten != null)
			{
				this.EntryWritten(this, new EntryWrittenEventArgs(newEntry));
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060012B9 RID: 4793 RVA: 0x000503E4 File Offset: 0x0004E5E4
		// (remove) Token: 0x060012BA RID: 4794 RVA: 0x0005041C File Offset: 0x0004E61C
		[MonitoringDescription("Raised for each EventLog entry written.")]
		public event EntryWrittenEventHandler EntryWritten;

		// Token: 0x060012BB RID: 4795 RVA: 0x00050451 File Offset: 0x0004E651
		internal string GetLogName()
		{
			if (this.logName != null && this.logName.Length > 0)
			{
				return this.logName;
			}
			this.logName = EventLog.LogNameFromSourceName(this.source, this.machineName);
			return this.logName;
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0005048D File Offset: 0x0004E68D
		private static EventLogImpl CreateEventLogImpl(string logName, string machineName, string source)
		{
			return EventLog.CreateEventLogImpl(new EventLog(logName, machineName, source));
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0005049C File Offset: 0x0004E69C
		private static EventLogImpl CreateEventLogImpl(EventLog eventLog)
		{
			string eventLogImplType = EventLog.EventLogImplType;
			if (eventLogImplType == "local")
			{
				return new LocalFileEventLog(eventLog);
			}
			if (eventLogImplType == "win32")
			{
				return new Win32EventLog(eventLog);
			}
			if (!(eventLogImplType == "null"))
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Eventlog implementation '{0}' is not supported.", EventLog.EventLogImplType));
			}
			return new NullEventLog(eventLog);
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x00050506 File Offset: 0x0004E706
		private static bool Win32EventLogEnabled
		{
			get
			{
				return Environment.OSVersion.Platform == PlatformID.Win32NT;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x00050518 File Offset: 0x0004E718
		private static string EventLogImplType
		{
			get
			{
				string text = Environment.GetEnvironmentVariable("MONO_EVENTLOG_TYPE");
				if (text == null)
				{
					if (EventLog.Win32EventLogEnabled)
					{
						return "win32";
					}
					text = "null";
				}
				else if (EventLog.Win32EventLogEnabled && string.Compare(text, "win32", true) == 0)
				{
					text = "win32";
				}
				else if (string.Compare(text, "null", true) == 0)
				{
					text = "null";
				}
				else
				{
					if (string.Compare(text, 0, "local", 0, "local".Length, true) != 0)
					{
						throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Eventlog implementation '{0}' is not supported.", text));
					}
					text = "local";
				}
				return text;
			}
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x000505B4 File Offset: 0x0004E7B4
		private void WriteEntry(string[] replacementStrings, EventLogEntryType type, long instanceID, short category, byte[] rawData)
		{
			if (this.Source.Length == 0)
			{
				throw new ArgumentException("Source property was not setbefore writing to the event log.");
			}
			if (!Enum.IsDefined(typeof(EventLogEntryType), type))
			{
				throw new InvalidEnumArgumentException("type", (int)type, typeof(EventLogEntryType));
			}
			this.ValidateEventID(instanceID);
			if (!EventLog.SourceExists(this.Source, this.MachineName))
			{
				if (this.Log == null || this.Log.Length == 0)
				{
					this.Log = "Application";
				}
				EventLog.CreateEventSource(this.Source, this.Log, this.MachineName);
			}
			else if (this.logName != null && this.logName.Length != 0)
			{
				string text = EventLog.LogNameFromSourceName(this.Source, this.MachineName);
				if (string.Compare(this.logName, text, true, CultureInfo.InvariantCulture) != 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The source '{0}' is not registered in log '{1}' (it is registered in log '{2}'). The Source and Log properties must be matched, or you may set Log to the empty string, and it will automatically be matched to the Source property.", this.Source, this.logName, text));
				}
			}
			if (rawData == null)
			{
				rawData = new byte[0];
			}
			this.Impl.WriteEntry(replacementStrings, type, (uint)instanceID, category, rawData);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x000506D8 File Offset: 0x0004E8D8
		private void ValidateEventID(long instanceID)
		{
			int eventID = EventLog.GetEventID(instanceID);
			if (eventID < 0 || eventID > 65535)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid eventID value '{0}'. It must be in the range between '{1}' and '{2}'.", instanceID, 0, ushort.MaxValue));
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00050724 File Offset: 0x0004E924
		internal static int GetEventID(long instanceID)
		{
			int num = (int)(((instanceID < 0L) ? (-instanceID) : instanceID) & 1073741823L);
			if (instanceID >= 0L)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x04000AAB RID: 2731
		private string source;

		// Token: 0x04000AAC RID: 2732
		private string logName;

		// Token: 0x04000AAD RID: 2733
		private string machineName;

		// Token: 0x04000AAE RID: 2734
		private bool doRaiseEvents;

		// Token: 0x04000AAF RID: 2735
		private ISynchronizeInvoke synchronizingObject;

		// Token: 0x04000AB0 RID: 2736
		internal const string LOCAL_FILE_IMPL = "local";

		// Token: 0x04000AB1 RID: 2737
		private const string WIN32_IMPL = "win32";

		// Token: 0x04000AB2 RID: 2738
		private const string NULL_IMPL = "null";

		// Token: 0x04000AB3 RID: 2739
		internal const string EVENTLOG_TYPE_VAR = "MONO_EVENTLOG_TYPE";

		// Token: 0x04000AB4 RID: 2740
		private EventLogImpl Impl;
	}
}
