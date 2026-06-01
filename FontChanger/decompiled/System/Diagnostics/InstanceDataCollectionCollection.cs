using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x0200026B RID: 619
	public class InstanceDataCollectionCollection : DictionaryBase
	{
		// Token: 0x06001378 RID: 4984 RVA: 0x000517FF File Offset: 0x0004F9FF
		private static void CheckNull(object value, string name)
		{
			if (value == null)
			{
				throw new ArgumentNullException(name);
			}
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0005188D File Offset: 0x0004FA8D
		[Obsolete("Use PerformanceCounterCategory.ReadCategory()")]
		public InstanceDataCollectionCollection()
		{
		}

		// Token: 0x170003A6 RID: 934
		public InstanceDataCollection this[string counterName]
		{
			get
			{
				InstanceDataCollectionCollection.CheckNull(counterName, "counterName");
				return (InstanceDataCollection)base.Dictionary[counterName];
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x0005184B File Offset: 0x0004FA4B
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x00051858 File Offset: 0x0004FA58
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x000518B3 File Offset: 0x0004FAB3
		public bool Contains(string counterName)
		{
			InstanceDataCollectionCollection.CheckNull(counterName, "counterName");
			return base.Dictionary.Contains(counterName);
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0005187E File Offset: 0x0004FA7E
		public void CopyTo(InstanceDataCollection[] counters, int index)
		{
			base.Dictionary.CopyTo(counters, index);
		}
	}
}
