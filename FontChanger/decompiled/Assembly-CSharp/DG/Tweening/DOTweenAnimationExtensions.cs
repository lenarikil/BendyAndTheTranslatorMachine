using System;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020004DF RID: 1247
	public static class DOTweenAnimationExtensions
	{
		// Token: 0x0600290B RID: 10507 RVA: 0x00101768 File Offset: 0x000FF968
		public static bool IsSameOrSubclassOf<T>(this Component t)
		{
			return t is T;
		}
	}
}
