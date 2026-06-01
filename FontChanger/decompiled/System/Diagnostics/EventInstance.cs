using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x02000258 RID: 600
	public class EventInstance
	{
		// Token: 0x06001278 RID: 4728 RVA: 0x0004FC04 File Offset: 0x0004DE04
		public EventInstance(long instanceId, int categoryId)
			: this(instanceId, categoryId, EventLogEntryType.Information)
		{
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0004FC0F File Offset: 0x0004DE0F
		public EventInstance(long instanceId, int categoryId, EventLogEntryType entryType)
		{
			this.InstanceId = instanceId;
			this.CategoryId = categoryId;
			this.EntryType = entryType;
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x0004FC2C File Offset: 0x0004DE2C
		// (set) Token: 0x0600127B RID: 4731 RVA: 0x0004FC34 File Offset: 0x0004DE34
		public int CategoryId
		{
			get
			{
				return this._categoryId;
			}
			set
			{
				if (value < 0 || value > 65535)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._categoryId = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x0004FC54 File Offset: 0x0004DE54
		// (set) Token: 0x0600127D RID: 4733 RVA: 0x0004FC5C File Offset: 0x0004DE5C
		public EventLogEntryType EntryType
		{
			get
			{
				return this._entryType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(EventLogEntryType), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(EventLogEntryType));
				}
				this._entryType = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x0004FC92 File Offset: 0x0004DE92
		// (set) Token: 0x0600127F RID: 4735 RVA: 0x0004FC9A File Offset: 0x0004DE9A
		public long InstanceId
		{
			get
			{
				return this._instanceId;
			}
			set
			{
				if (value < 0L || value > (long)((ulong)(-1)))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._instanceId = value;
			}
		}

		// Token: 0x04000AA8 RID: 2728
		private int _categoryId;

		// Token: 0x04000AA9 RID: 2729
		private EventLogEntryType _entryType;

		// Token: 0x04000AAA RID: 2730
		private long _instanceId;
	}
}
