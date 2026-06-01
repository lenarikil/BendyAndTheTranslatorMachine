using System;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x020002AF RID: 687
	public interface ITextElement
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001DAE RID: 7598
		Material sharedMaterial { get; }

		// Token: 0x06001DAF RID: 7599
		void Rebuild(CanvasUpdate update);

		// Token: 0x06001DB0 RID: 7600
		int GetInstanceID();
	}
}
