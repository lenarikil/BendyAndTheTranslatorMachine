using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class pb_ColorPalette : ScriptableObject, pb_IHasDefault
	{
		// Token: 0x06000239 RID: 569 RVA: 0x0001E75C File Offset: 0x0001CB5C
		public void SetDefaultValues()
		{
			this.colors = new List<Color>
			{
				new Color(0f, 0.122f, 0.247f, 1f),
				new Color(0f, 0.455f, 0.851f, 1f),
				new Color(0.498f, 0.859f, 1f, 1f),
				new Color(0.224f, 0.8f, 0.8f, 1f),
				new Color(0.239f, 0.6f, 0.439f, 1f),
				new Color(0.18f, 0.8f, 0.251f, 1f),
				new Color(0.004f, 1f, 0.439f, 1f),
				new Color(1f, 0.863f, 0f, 1f),
				new Color(1f, 0.522f, 0.106f, 1f),
				new Color(1f, 0.255f, 0.212f, 1f),
				new Color(0.522f, 0.078f, 0.294f, 1f),
				new Color(0.941f, 0.071f, 0.745f, 1f),
				new Color(0.694f, 0.051f, 0.788f, 1f),
				new Color(0.067f, 0.067f, 0.067f, 1f),
				new Color(0.667f, 0.667f, 0.667f, 1f),
				new Color(0.867f, 0.867f, 0.867f, 1f)
			};
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0001E966 File Offset: 0x0001CD66
		public void CopyTo(pb_ColorPalette target)
		{
			target.colors = new List<Color>(this.colors);
		}

		// Token: 0x040001A6 RID: 422
		public Color current = Color.white;

		// Token: 0x040001A7 RID: 423
		public List<Color> colors;
	}
}
