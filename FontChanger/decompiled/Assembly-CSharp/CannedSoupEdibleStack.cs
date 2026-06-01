using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000195 RID: 405
public class CannedSoupEdibleStack : CannedSoupEdible
{
	// Token: 0x06001172 RID: 4466 RVA: 0x0006333C File Offset: 0x0006153C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_StackedCan != null)
		{
			this.m_Active = false;
			this.m_StackedCan.OnInteracted += this.HandleStackedCanOnInteracted;
		}
		base.StartCoroutine(this.DelayStackCheck());
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x00063388 File Offset: 0x00061588
	private IEnumerator DelayStackCheck()
	{
		yield return new WaitForSeconds(1f);
		yield return new WaitForEndOfFrame();
		if (this.m_StackedCan == null)
		{
			this.m_Active = true;
		}
		yield break;
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00063397 File Offset: 0x00061597
	private void HandleStackedCanOnInteracted(object sender, EventArgs e)
	{
		this.m_StackedCan.OnInteracted += this.HandleStackedCanOnInteracted;
		this.m_Active = true;
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x000633B7 File Offset: 0x000615B7
	public override void OnInteract()
	{
		if (this.m_StackedCan != null)
		{
			this.m_StackedCan.OnInteracted += this.HandleStackedCanOnInteracted;
		}
		base.PlayEatSound();
		base.Dispose();
	}

	// Token: 0x04001128 RID: 4392
	[Header("Stacked Options")]
	[SerializeField]
	private CannedSoupEdible m_StackedCan;
}
