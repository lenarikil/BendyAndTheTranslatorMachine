using System;

namespace System.Diagnostics
{
	// Token: 0x02000266 RID: 614
	public class EventSourceCreationData
	{
		// Token: 0x06001339 RID: 4921 RVA: 0x000512F9 File Offset: 0x0004F4F9
		public EventSourceCreationData(string source, string logName)
		{
			this._source = source;
			this._logName = logName;
			this._machineName = ".";
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0005131A File Offset: 0x0004F51A
		internal EventSourceCreationData(string source, string logName, string machineName)
		{
			this._source = source;
			if (logName == null || logName.Length == 0)
			{
				this._logName = "Application";
			}
			else
			{
				this._logName = logName;
			}
			this._machineName = machineName;
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x0005134F File Offset: 0x0004F54F
		// (set) Token: 0x0600133C RID: 4924 RVA: 0x00051357 File Offset: 0x0004F557
		public int CategoryCount
		{
			get
			{
				return this._categoryCount;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._categoryCount = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0005136F File Offset: 0x0004F56F
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x00051377 File Offset: 0x0004F577
		public string CategoryResourceFile
		{
			get
			{
				return this._categoryResourceFile;
			}
			set
			{
				this._categoryResourceFile = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x00051380 File Offset: 0x0004F580
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x00051388 File Offset: 0x0004F588
		public string LogName
		{
			get
			{
				return this._logName;
			}
			set
			{
				this._logName = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x00051391 File Offset: 0x0004F591
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x00051399 File Offset: 0x0004F599
		public string MachineName
		{
			get
			{
				return this._machineName;
			}
			set
			{
				this._machineName = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x000513A2 File Offset: 0x0004F5A2
		// (set) Token: 0x06001344 RID: 4932 RVA: 0x000513AA File Offset: 0x0004F5AA
		public string MessageResourceFile
		{
			get
			{
				return this._messageResourceFile;
			}
			set
			{
				this._messageResourceFile = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x000513B3 File Offset: 0x0004F5B3
		// (set) Token: 0x06001346 RID: 4934 RVA: 0x000513BB File Offset: 0x0004F5BB
		public string ParameterResourceFile
		{
			get
			{
				return this._parameterResourceFile;
			}
			set
			{
				this._parameterResourceFile = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x000513C4 File Offset: 0x0004F5C4
		// (set) Token: 0x06001348 RID: 4936 RVA: 0x000513CC File Offset: 0x0004F5CC
		public string Source
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		// Token: 0x04000ADE RID: 2782
		private string _source;

		// Token: 0x04000ADF RID: 2783
		private string _logName;

		// Token: 0x04000AE0 RID: 2784
		private string _machineName;

		// Token: 0x04000AE1 RID: 2785
		private string _messageResourceFile;

		// Token: 0x04000AE2 RID: 2786
		private string _parameterResourceFile;

		// Token: 0x04000AE3 RID: 2787
		private string _categoryResourceFile;

		// Token: 0x04000AE4 RID: 2788
		private int _categoryCount;
	}
}
