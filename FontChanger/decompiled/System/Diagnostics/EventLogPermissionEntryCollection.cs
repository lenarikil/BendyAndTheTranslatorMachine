using System;
using System.Collections;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	public class EventLogPermissionEntryCollection : CollectionBase
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x00050FC4 File Offset: 0x0004F1C4
		internal EventLogPermissionEntryCollection(EventLogPermission owner)
		{
			this.owner = owner;
			ResourcePermissionBaseEntry[] entries = owner.GetEntries();
			if (entries.Length != 0)
			{
				foreach (ResourcePermissionBaseEntry resourcePermissionBaseEntry in entries)
				{
					EventLogPermissionEntry eventLogPermissionEntry = new EventLogPermissionEntry((EventLogPermissionAccess)resourcePermissionBaseEntry.PermissionAccess, resourcePermissionBaseEntry.PermissionAccessPath[0]);
					base.InnerList.Add(eventLogPermissionEntry);
				}
			}
		}

		// Token: 0x1700037A RID: 890
		public EventLogPermissionEntry this[int index]
		{
			get
			{
				return (EventLogPermissionEntry)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(EventLogPermissionEntry value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00051050 File Offset: 0x0004F250
		public void AddRange(EventLogPermissionEntry[] value)
		{
			foreach (EventLogPermissionEntry eventLogPermissionEntry in value)
			{
				base.List.Add(eventLogPermissionEntry);
			}
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00051080 File Offset: 0x0004F280
		public void AddRange(EventLogPermissionEntryCollection value)
		{
			foreach (object obj in value)
			{
				EventLogPermissionEntry eventLogPermissionEntry = (EventLogPermissionEntry)obj;
				base.List.Add(eventLogPermissionEntry);
			}
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(EventLogPermissionEntry value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(EventLogPermissionEntry[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(EventLogPermissionEntry value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, EventLogPermissionEntry value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x00051116 File Offset: 0x0004F316
		protected override void OnClear()
		{
			this.owner.ClearEntries();
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x00051123 File Offset: 0x0004F323
		protected override void OnInsert(int index, object value)
		{
			this.owner.Add(value);
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x00051131 File Offset: 0x0004F331
		protected override void OnRemove(int index, object value)
		{
			this.owner.Remove(value);
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0005113F File Offset: 0x0004F33F
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.owner.Remove(oldValue);
			this.owner.Add(newValue);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(EventLogPermissionEntry value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal EventLogPermissionEntryCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000ADB RID: 2779
		private EventLogPermission owner;
	}
}
