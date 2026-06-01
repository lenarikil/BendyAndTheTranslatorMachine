using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000E4 RID: 228
public class CH5BoneController : TMGMonoBehaviour
{
	// Token: 0x06000AD9 RID: 2777 RVA: 0x000444D0 File Offset: 0x000426D0
	public override void Init()
	{
		base.Init();
		this.m_Bones = Resources.FindObjectsOfTypeAll<CH5Bone>();
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x000444E4 File Offset: 0x000426E4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_Bones.Length; i++)
		{
			if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data != null)
			{
				this.m_Bones[i].gameObject.SetActive(GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasBorisBone);
			}
			else
			{
				this.m_Bones[i].gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0400099F RID: 2463
	private CH5Bone[] m_Bones;
}
