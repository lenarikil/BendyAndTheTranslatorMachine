using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x0200024D RID: 589
	[Serializable]
	public class CounterCreationDataCollection : CollectionBase
	{
		// Token: 0x0600121D RID: 4637 RVA: 0x0004E358 File Offset: 0x0004C558
		public CounterCreationDataCollection()
		{
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0004E360 File Offset: 0x0004C560
		public CounterCreationDataCollection(CounterCreationData[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0004E36F File Offset: 0x0004C56F
		public CounterCreationDataCollection(CounterCreationDataCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x1700033E RID: 830
		public CounterCreationData this[int index]
		{
			get
			{
				return (CounterCreationData)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0004E3A0 File Offset: 0x0004C5A0
		public int Add(CounterCreationData value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0004E3B0 File Offset: 0x0004C5B0
		public void AddRange(CounterCreationData[] value)
		{
			foreach (CounterCreationData counterCreationData in value)
			{
				this.Add(counterCreationData);
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0004E3DC File Offset: 0x0004C5DC
		public void AddRange(CounterCreationDataCollection value)
		{
			foreach (object obj in value)
			{
				CounterCreationData counterCreationData = (CounterCreationData)obj;
				this.Add(counterCreationData);
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x0004E434 File Offset: 0x0004C634
		public bool Contains(CounterCreationData value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0004E442 File Offset: 0x0004C642
		public void CopyTo(CounterCreationData[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0004E451 File Offset: 0x0004C651
		public int IndexOf(CounterCreationData value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x0004E45F File Offset: 0x0004C65F
		public void Insert(int index, CounterCreationData value)
		{
			base.InnerList.Insert(index, value);
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x0004E46E File Offset: 0x0004C66E
		protected override void OnValidate(object value)
		{
			if (!(value is CounterCreationData))
			{
				throw new NotSupportedException(global::Locale.GetText("You can only insert CounterCreationData objects into the collection"));
			}
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0004E488 File Offset: 0x0004C688
		public virtual void Remove(CounterCreationData value)
		{
			base.InnerList.Remove(value);
		}
	}
}
