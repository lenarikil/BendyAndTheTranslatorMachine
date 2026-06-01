using System;
using Unity;

namespace System.Text.RegularExpressions
{
	// Token: 0x020001ED RID: 493
	[Serializable]
	public class Group : Capture
	{
		// Token: 0x06000CF4 RID: 3316 RVA: 0x00035986 File Offset: 0x00033B86
		internal Group(string text, int[] caps, int capcount, string name)
			: base(text, (capcount == 0) ? 0 : caps[(capcount - 1) * 2], (capcount == 0) ? 0 : caps[capcount * 2 - 1])
		{
			this._caps = caps;
			this._capcount = capcount;
			this.Name = name;
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x000359BF File Offset: 0x00033BBF
		public bool Success
		{
			get
			{
				return this._capcount != 0;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x000359CA File Offset: 0x00033BCA
		public string Name { get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x000359D2 File Offset: 0x00033BD2
		public CaptureCollection Captures
		{
			get
			{
				if (this._capcoll == null)
				{
					this._capcoll = new CaptureCollection(this);
				}
				return this._capcoll;
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000359F0 File Offset: 0x00033BF0
		public static Group Synchronized(Group inner)
		{
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			CaptureCollection captures = inner.Captures;
			if (inner.Success)
			{
				captures.ForceInitialized();
			}
			return inner;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal Group()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040007E1 RID: 2017
		internal static readonly Group s_emptyGroup = new Group(string.Empty, Array.Empty<int>(), 0, string.Empty);

		// Token: 0x040007E2 RID: 2018
		internal readonly int[] _caps;

		// Token: 0x040007E3 RID: 2019
		internal int _capcount;

		// Token: 0x040007E4 RID: 2020
		internal CaptureCollection _capcoll;
	}
}
