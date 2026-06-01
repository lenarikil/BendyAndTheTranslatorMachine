using System;
using UnityEngine;

// Token: 0x0200020A RID: 522
public static class AspectRatioUtil
{
	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06001616 RID: 5654 RVA: 0x00077895 File Offset: 0x00075A95
	public static float AspectRatio
	{
		get
		{
			return (float)Screen.width / (float)Screen.height;
		}
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x000778A4 File Offset: 0x00075AA4
	public static float GetPercent()
	{
		return (AspectRatioUtil.AspectRatio - 1.6f) / 0.17699993f;
	}

	// Token: 0x06001618 RID: 5656 RVA: 0x000778B7 File Offset: 0x00075AB7
	public static float GetScale()
	{
		return 0.9f + AspectRatioUtil.GetPercent() * 0.100000024f;
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x000778CA File Offset: 0x00075ACA
	public static float GetScaledScreenHeight(float max, float min)
	{
		return min + (1f - AspectRatioUtil.GetPercent()) * (max - min);
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x000778DD File Offset: 0x00075ADD
	public static Vector3 GetFullScale()
	{
		float scale = AspectRatioUtil.GetScale();
		return new Vector3(scale, scale, scale);
	}

	// Token: 0x04001473 RID: 5235
	private const float ASPECT_RATIO_MAX = 1.777f;

	// Token: 0x04001474 RID: 5236
	private const float ASPECT_RATIO_MIN = 1.6f;

	// Token: 0x04001475 RID: 5237
	private const float SCALE_MAX = 1f;

	// Token: 0x04001476 RID: 5238
	private const float SCALE_MIN = 0.9f;
}
