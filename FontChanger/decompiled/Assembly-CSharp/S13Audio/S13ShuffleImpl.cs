using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200024F RID: 591
	public class S13ShuffleImpl
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x0007FB70 File Offset: 0x0007DD70
		public S13ShuffleImpl(S13Range range, bool shuffleOnInit = true, bool avoidLastPlayed = true)
		{
			this._avoidLastPlayed = avoidLastPlayed;
			if (range.Length == 0)
			{
				Debug.LogWarning("ShuffleImpl: Invalid range length.");
			}
			this._randomOrder = new int[range.Length];
			for (int i = 0; i < range.Length; i++)
			{
				this._randomOrder[i] = range.Start + i;
			}
			this._index = 0;
			if (shuffleOnInit)
			{
				this.Shuffle();
			}
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0007FBE8 File Offset: 0x0007DDE8
		public void Shuffle()
		{
			float[] array = new float[this._randomOrder.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Random.value;
			}
			int num = this._randomOrder[this._randomOrder.Length - 1];
			Array.Sort<float, int>(array, this._randomOrder);
			if (this._avoidLastPlayed && num.Equals(this._randomOrder[0]))
			{
				Array.Reverse<int>(this._randomOrder);
			}
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0007FC5C File Offset: 0x0007DE5C
		public int Next(bool reshuffle = true)
		{
			if (this._randomOrder.Length == 0)
			{
				return 0;
			}
			int num = this._randomOrder[this._index];
			int num2 = this._index + 1;
			this._index = num2;
			if (num2 >= this._randomOrder.Length)
			{
				this._index = 0;
				if (reshuffle)
				{
					this.Shuffle();
				}
			}
			return num;
		}

		// Token: 0x04001605 RID: 5637
		private int[] _randomOrder;

		// Token: 0x04001606 RID: 5638
		private int _index;

		// Token: 0x04001607 RID: 5639
		private bool _avoidLastPlayed = true;
	}
}
