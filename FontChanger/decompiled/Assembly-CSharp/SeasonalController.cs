using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001D5 RID: 469
public class SeasonalController : TMGMonoBehaviour
{
	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06001410 RID: 5136 RVA: 0x0006D8C4 File Offset: 0x0006BAC4
	public static SeasonalController Instance
	{
		get
		{
			return SeasonalController.m_Instance;
		}
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0006D8CB File Offset: 0x0006BACB
	public void Initialize()
	{
		SeasonalController.m_Instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x0006D8E0 File Offset: 0x0006BAE0
	public void Activate(Chapters chapter)
	{
		if (chapter == Chapters.ONE && this.Chapter1 != null)
		{
			this.InstantiateChapter(ref this.Chapter1);
			return;
		}
		if (chapter == Chapters.TWO && this.Chapter2 != null)
		{
			this.InstantiateChapter(ref this.Chapter2);
			return;
		}
		if (chapter == Chapters.THREE && this.Chapter3 != null)
		{
			this.InstantiateChapter(ref this.Chapter3);
			return;
		}
		if (chapter == Chapters.FOUR && this.Chapter4 != null)
		{
			this.InstantiateChapter(ref this.Chapter4);
			return;
		}
		if (chapter == Chapters.FIVE && this.Chapter5 != null)
		{
			this.InstantiateChapter(ref this.Chapter5);
		}
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x0006D988 File Offset: 0x0006BB88
	private void InstantiateChapter(ref GameObject chapterREF)
	{
		GameObject gameObject = Object.Instantiate<GameObject>(chapterREF);
		gameObject.transform.SetParent(GameManager.Instance.CurrentChapter.transform);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
	}

	// Token: 0x040012CD RID: 4813
	public GameObject Chapter1;

	// Token: 0x040012CE RID: 4814
	public GameObject Chapter2;

	// Token: 0x040012CF RID: 4815
	public GameObject Chapter3;

	// Token: 0x040012D0 RID: 4816
	public GameObject Chapter4;

	// Token: 0x040012D1 RID: 4817
	public GameObject Chapter5;

	// Token: 0x040012D2 RID: 4818
	private static SeasonalController m_Instance;
}
