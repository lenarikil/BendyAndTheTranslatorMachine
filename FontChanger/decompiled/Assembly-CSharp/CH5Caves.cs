using System;
using UnityEngine;

// Token: 0x020000E6 RID: 230
public class CH5Caves : BaseController
{
	// Token: 0x06000AE0 RID: 2784 RVA: 0x000445EE File Offset: 0x000427EE
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ExitTrigger.SetActive(false);
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x00044602 File Offset: 0x00042802
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.CavesObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x00044631 File Offset: 0x00042831
	private void InternalActivate()
	{
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
		this.m_ExitTrigger.SetActive(true);
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x00044656 File Offset: 0x00042856
	private void ForceComplete()
	{
		this.m_ExitTrigger.Dispose();
		this.m_Searchers.SetActive(false);
		base.SendOnComplete();
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x00044678 File Offset: 0x00042878
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.CavesObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x000446D2 File Offset: 0x000428D2
	protected override void OnDisposed()
	{
		if (this.m_ExitTrigger)
		{
			this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x040009A2 RID: 2466
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x040009A3 RID: 2467
	[SerializeField]
	private GameObject m_Searchers;
}
