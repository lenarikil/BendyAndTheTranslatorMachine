using System;
using System.Collections;

namespace ProBuilder2.Common
{
	// Token: 0x0200005C RID: 92
	public class pb_WingedEdgeEnumerator : IEnumerator
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x00021055 File Offset: 0x0001F455
		public pb_WingedEdgeEnumerator(pb_WingedEdge start)
		{
			this._start = start;
			this._current = null;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0002106C File Offset: 0x0001F46C
		public bool MoveNext()
		{
			if (this._current == null)
			{
				this._current = this._start;
				return this._current != null;
			}
			this._current = this._current.next;
			return this._current != null && this._current != this._start;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000210CD File Offset: 0x0001F4CD
		public void Reset()
		{
			this._current = null;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000210D6 File Offset: 0x0001F4D6
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x000210E0 File Offset: 0x0001F4E0
		public pb_WingedEdge Current
		{
			get
			{
				pb_WingedEdge current;
				try
				{
					current = this._current;
				}
				catch (IndexOutOfRangeException)
				{
					throw new InvalidOperationException();
				}
				return current;
			}
		}

		// Token: 0x040001E9 RID: 489
		private pb_WingedEdge _start;

		// Token: 0x040001EA RID: 490
		private pb_WingedEdge _current;
	}
}
