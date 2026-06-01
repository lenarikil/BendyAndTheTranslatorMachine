using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x0200026A RID: 618
	public class InstanceDataCollection : DictionaryBase
	{
		// Token: 0x06001370 RID: 4976 RVA: 0x000517FF File Offset: 0x0004F9FF
		private static void CheckNull(object value, string name)
		{
			if (value == null)
			{
				throw new ArgumentNullException(name);
			}
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0005180B File Offset: 0x0004FA0B
		[Obsolete("Use InstanceDataCollectionCollection indexer instead.")]
		public InstanceDataCollection(string counterName)
		{
			InstanceDataCollection.CheckNull(counterName, "counterName");
			this.counterName = counterName;
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x00051825 File Offset: 0x0004FA25
		public string CounterName
		{
			get
			{
				return this.counterName;
			}
		}

		// Token: 0x170003A3 RID: 931
		public InstanceData this[string instanceName]
		{
			get
			{
				InstanceDataCollection.CheckNull(instanceName, "instanceName");
				return (InstanceData)base.Dictionary[instanceName];
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x0005184B File Offset: 0x0004FA4B
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x00051858 File Offset: 0x0004FA58
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00051865 File Offset: 0x0004FA65
		public bool Contains(string instanceName)
		{
			InstanceDataCollection.CheckNull(instanceName, "instanceName");
			return base.Dictionary.Contains(instanceName);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0005187E File Offset: 0x0004FA7E
		public void CopyTo(InstanceData[] instances, int index)
		{
			base.Dictionary.CopyTo(instances, index);
		}

		// Token: 0x04000B02 RID: 2818
		private string counterName;
	}
}
