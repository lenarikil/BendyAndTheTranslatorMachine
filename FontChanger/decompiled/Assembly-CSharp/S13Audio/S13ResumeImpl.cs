using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200024E RID: 590
	public class S13ResumeImpl
	{
		// Token: 0x06001877 RID: 6263 RVA: 0x0007FB14 File Offset: 0x0007DD14
		public S13ResumeImpl(int count)
		{
			this._positions = new int[count];
			for (int i = 0; i < this._positions.Length; i++)
			{
				this._positions[i] = 0;
			}
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0007FB4F File Offset: 0x0007DD4F
		public void ResumePosition(AudioSource audioSource, int soundIndex)
		{
			audioSource.timeSamples = this._positions[soundIndex];
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0007FB5F File Offset: 0x0007DD5F
		public void SavePosition(AudioSource audioSource, int soundIndex)
		{
			this._positions[soundIndex] = audioSource.timeSamples;
		}

		// Token: 0x04001604 RID: 5636
		private int[] _positions;
	}
}
