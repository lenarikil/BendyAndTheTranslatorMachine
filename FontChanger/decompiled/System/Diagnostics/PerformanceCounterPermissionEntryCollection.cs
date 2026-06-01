using System;
using System.Collections;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics
{
	// Token: 0x0200027A RID: 634
	[Serializable]
	public class PerformanceCounterPermissionEntryCollection : CollectionBase
	{
		// Token: 0x0600142E RID: 5166 RVA: 0x00052F18 File Offset: 0x00051118
		internal PerformanceCounterPermissionEntryCollection(PerformanceCounterPermission owner)
		{
			this.owner = owner;
			ResourcePermissionBaseEntry[] entries = owner.GetEntries();
			if (entries.Length != 0)
			{
				foreach (ResourcePermissionBaseEntry resourcePermissionBaseEntry in entries)
				{
					PerformanceCounterPermissionAccess permissionAccess = (PerformanceCounterPermissionAccess)resourcePermissionBaseEntry.PermissionAccess;
					string text = resourcePermissionBaseEntry.PermissionAccessPath[0];
					string text2 = resourcePermissionBaseEntry.PermissionAccessPath[1];
					PerformanceCounterPermissionEntry performanceCounterPermissionEntry = new PerformanceCounterPermissionEntry(permissionAccess, text, text2);
					base.InnerList.Add(performanceCounterPermissionEntry);
				}
			}
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00052F84 File Offset: 0x00051184
		internal PerformanceCounterPermissionEntryCollection(ResourcePermissionBaseEntry[] entries)
		{
			foreach (ResourcePermissionBaseEntry resourcePermissionBaseEntry in entries)
			{
				base.List.Add(new PerformanceCounterPermissionEntry((PerformanceCounterPermissionAccess)resourcePermissionBaseEntry.PermissionAccess, resourcePermissionBaseEntry.PermissionAccessPath[0], resourcePermissionBaseEntry.PermissionAccessPath[1]));
			}
		}

		// Token: 0x170003C6 RID: 966
		public PerformanceCounterPermissionEntry this[int index]
		{
			get
			{
				return (PerformanceCounterPermissionEntry)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(PerformanceCounterPermissionEntry value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00052FE8 File Offset: 0x000511E8
		public void AddRange(PerformanceCounterPermissionEntry[] value)
		{
			foreach (PerformanceCounterPermissionEntry performanceCounterPermissionEntry in value)
			{
				base.List.Add(performanceCounterPermissionEntry);
			}
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00053018 File Offset: 0x00051218
		public void AddRange(PerformanceCounterPermissionEntryCollection value)
		{
			foreach (object obj in value)
			{
				PerformanceCounterPermissionEntry performanceCounterPermissionEntry = (PerformanceCounterPermissionEntry)obj;
				base.List.Add(performanceCounterPermissionEntry);
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(PerformanceCounterPermissionEntry value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(PerformanceCounterPermissionEntry[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(PerformanceCounterPermissionEntry value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, PerformanceCounterPermissionEntry value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00053074 File Offset: 0x00051274
		protected override void OnClear()
		{
			this.owner.ClearEntries();
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x00053081 File Offset: 0x00051281
		protected override void OnInsert(int index, object value)
		{
			this.owner.Add(value);
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0005308F File Offset: 0x0005128F
		protected override void OnRemove(int index, object value)
		{
			this.owner.Remove(value);
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x0005309D File Offset: 0x0005129D
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.owner.Remove(oldValue);
			this.owner.Add(newValue);
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(PerformanceCounterPermissionEntry value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal PerformanceCounterPermissionEntryCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000B32 RID: 2866
		private PerformanceCounterPermission owner;
	}
}
