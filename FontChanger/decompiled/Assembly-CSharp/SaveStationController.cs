using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000162 RID: 354
public class SaveStationController : BaseController
{
	// Token: 0x060010F9 RID: 4345 RVA: 0x00060AD8 File Offset: 0x0005ECD8
	public override void Init()
	{
		base.Init();
		foreach (SaveStation saveStation in Resources.FindObjectsOfTypeAll<SaveStation>())
		{
			if (!this.m_SaveStations.Contains(saveStation) && saveStation.gameObject.activeInHierarchy)
			{
				this.m_SaveStations.Add(saveStation);
			}
		}
		for (int j = 0; j < this.m_SaveStations.Count; j++)
		{
			this.m_SaveStations[j].OnSaving += this.HandleSaveStationOnSaving;
		}
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x00060B60 File Offset: 0x0005ED60
	private void HandleSaveStationOnSaving(object sender, EventArgs e)
	{
		ChapterDataVO chapterDataVO = null;
		if (this.m_Chapter == Chapters.ONE)
		{
			chapterDataVO = GameManager.Instance.GameData.CurrentSaveFile.CH1Data;
		}
		else if (this.m_Chapter == Chapters.TWO)
		{
			chapterDataVO = GameManager.Instance.GameData.CurrentSaveFile.CH2Data;
		}
		else if (this.m_Chapter == Chapters.THREE)
		{
			chapterDataVO = GameManager.Instance.GameData.CurrentSaveFile.CH3Data;
		}
		else if (this.m_Chapter == Chapters.FOUR)
		{
			chapterDataVO = GameManager.Instance.GameData.CurrentSaveFile.CH4Data;
		}
		else if (this.m_Chapter == Chapters.FIVE)
		{
			chapterDataVO = GameManager.Instance.GameData.CurrentSaveFile.CH5Data;
		}
		chapterDataVO.PlayerPosition = new Vector3DataVO(GameManager.Instance.Player.transform.position);
		chapterDataVO.PlayerRotation = new Vector3DataVO(GameManager.Instance.Player.transform.eulerAngles);
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00060C4B File Offset: 0x0005EE4B
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000E1F RID: 3615
	[SerializeField]
	private Chapters m_Chapter;

	// Token: 0x04000E20 RID: 3616
	[SerializeField]
	private List<SaveStation> m_SaveStations;
}
