using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000B3 RID: 179
public class CH3WorkbenchPiper : TMGMonoBehaviour
{
	// Token: 0x06000857 RID: 2135 RVA: 0x00035074 File Offset: 0x00033274
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.PowerCoreTask.Object[0].IsComplete)
		{
			this.m_Door.ForceOpen(145f);
			this.m_Piper.SetActive(false);
			return;
		}
		this.m_Door.OnInteracted += this.HandleDoorOnInteracted;
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x000350E2 File Offset: 0x000332E2
	private void HandleDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		this.m_Piper.SetActive(false);
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x00035107 File Offset: 0x00033307
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000752 RID: 1874
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x04000753 RID: 1875
	[SerializeField]
	private GameObject m_Piper;
}
