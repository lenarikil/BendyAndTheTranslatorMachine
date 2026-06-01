using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001D6 RID: 470
public class SeasonalInitializer : TMGMonoBehaviour
{
	// Token: 0x06001415 RID: 5141 RVA: 0x0006D9F0 File Offset: 0x0006BBF0
	public override void Init()
	{
		SeasonalType seasonalType = SeasonalType.None;
		if (SeasonalCheck.IsSeasonal(out seasonalType))
		{
			this.CheckSeason(seasonalType);
		}
		if (this.m_Seasonal != null)
		{
			this.m_Seasonal.Initialize();
		}
		base.Dispose();
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x0006DA2E File Offset: 0x0006BC2E
	private void CheckSeason(SeasonalType seasonalType)
	{
		if (seasonalType == SeasonalType.InkDemonsEve)
		{
			this.InitializeInkDemonsEve();
		}
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0006DA3A File Offset: 0x0006BC3A
	private void InitializeInkDemonsEve()
	{
		if (this.Seasonal_InkDemonsEve != null)
		{
			this.m_Seasonal = Object.Instantiate<GameObject>(this.Seasonal_InkDemonsEve).GetComponent<SeasonalController>();
		}
	}

	// Token: 0x040012D3 RID: 4819
	public GameObject Seasonal_InkDemonsEve;

	// Token: 0x040012D4 RID: 4820
	private SeasonalController m_Seasonal;
}
