using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace InControl
{
	// Token: 0x0200032B RID: 811
	public class TouchPool
	{
		// Token: 0x06002399 RID: 9113 RVA: 0x000BFCC4 File Offset: 0x000BDEC4
		public TouchPool(int capacity)
		{
			this.freeTouches = new List<Touch>(capacity);
			for (int i = 0; i < capacity; i++)
			{
				this.freeTouches.Add(new Touch());
			}
			this.usedTouches = new List<Touch>(capacity);
			this.Touches = new ReadOnlyCollection<Touch>(this.usedTouches);
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x000BFD1C File Offset: 0x000BDF1C
		public TouchPool()
			: this(16)
		{
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x000BFD28 File Offset: 0x000BDF28
		public Touch FindOrCreateTouch(int fingerId)
		{
			int count = this.usedTouches.Count;
			Touch touch;
			for (int i = 0; i < count; i++)
			{
				touch = this.usedTouches[i];
				if (touch.fingerId == fingerId)
				{
					return touch;
				}
			}
			touch = this.NewTouch();
			touch.fingerId = fingerId;
			this.usedTouches.Add(touch);
			return touch;
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000BFD80 File Offset: 0x000BDF80
		public Touch FindTouch(int fingerId)
		{
			int count = this.usedTouches.Count;
			for (int i = 0; i < count; i++)
			{
				Touch touch = this.usedTouches[i];
				if (touch.fingerId == fingerId)
				{
					return touch;
				}
			}
			return null;
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x000BFDC0 File Offset: 0x000BDFC0
		private Touch NewTouch()
		{
			int count = this.freeTouches.Count;
			if (count > 0)
			{
				Touch touch = this.freeTouches[count - 1];
				this.freeTouches.RemoveAt(count - 1);
				return touch;
			}
			return new Touch();
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x000BFDFF File Offset: 0x000BDFFF
		public void FreeTouch(Touch touch)
		{
			touch.Reset();
			this.freeTouches.Add(touch);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000BFE14 File Offset: 0x000BE014
		public void FreeEndedTouches()
		{
			for (int i = this.usedTouches.Count - 1; i >= 0; i--)
			{
				if (this.usedTouches[i].phase == TouchPhase.Ended)
				{
					this.usedTouches.RemoveAt(i);
				}
			}
		}

		// Token: 0x04001E1D RID: 7709
		public readonly ReadOnlyCollection<Touch> Touches;

		// Token: 0x04001E1E RID: 7710
		private List<Touch> usedTouches;

		// Token: 0x04001E1F RID: 7711
		private List<Touch> freeTouches;
	}
}
