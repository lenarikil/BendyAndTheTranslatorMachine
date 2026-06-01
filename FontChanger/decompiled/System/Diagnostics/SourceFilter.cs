using System;

namespace System.Diagnostics
{
	// Token: 0x02000221 RID: 545
	public class SourceFilter : TraceFilter
	{
		// Token: 0x06000FDC RID: 4060 RVA: 0x00046415 File Offset: 0x00044615
		public SourceFilter(string source)
		{
			this.Source = source;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00046424 File Offset: 0x00044624
		public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return string.Equals(this.src, source);
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00046440 File Offset: 0x00044640
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x00046448 File Offset: 0x00044648
		public string Source
		{
			get
			{
				return this.src;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("source");
				}
				this.src = value;
			}
		}

		// Token: 0x040009AB RID: 2475
		private string src;
	}
}
