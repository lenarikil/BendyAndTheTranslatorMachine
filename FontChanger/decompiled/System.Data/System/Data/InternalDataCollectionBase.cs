using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Data
{
	// Token: 0x020000A2 RID: 162
	public class InternalDataCollectionBase : ICollection, IEnumerable
	{
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0002AF4C File Offset: 0x0002914C
		[Browsable(false)]
		public virtual int Count
		{
			get
			{
				return this.List.Count;
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002AF59 File Offset: 0x00029159
		public virtual void CopyTo(Array ar, int index)
		{
			this.List.CopyTo(ar, index);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002AF68 File Offset: 0x00029168
		public virtual IEnumerator GetEnumerator()
		{
			return this.List.GetEnumerator();
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00006D64 File Offset: 0x00004F64
		[Browsable(false)]
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00006D64 File Offset: 0x00004F64
		[Browsable(false)]
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0002AF75 File Offset: 0x00029175
		internal int NamesEqual(string s1, string s2, bool fCaseSensitive, CultureInfo locale)
		{
			if (fCaseSensitive)
			{
				if (string.Compare(s1, s2, false, locale) != 0)
				{
					return 0;
				}
				return 1;
			}
			else
			{
				if (locale.CompareInfo.Compare(s1, s2, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth) != 0)
				{
					return 0;
				}
				if (string.Compare(s1, s2, false, locale) != 0)
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00005696 File Offset: 0x00003896
		[Browsable(false)]
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00003E32 File Offset: 0x00002032
		protected virtual ArrayList List
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400075E RID: 1886
		internal static readonly CollectionChangeEventArgs s_refreshEventArgs = new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null);
	}
}
