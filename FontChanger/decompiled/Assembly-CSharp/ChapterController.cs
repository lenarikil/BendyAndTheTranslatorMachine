using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000110 RID: 272
public class ChapterController : AbstractChapterController
{
	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00050D75 File Offset: 0x0004EF75
	public Chapters Chapter
	{
		get
		{
			return this.m_Chapter;
		}
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00050D7D File Offset: 0x0004EF7D
	// (set) Token: 0x06000D12 RID: 3346 RVA: 0x00050D85 File Offset: 0x0004EF85
	public DeathController DeathController { get; private set; }

	// Token: 0x06000D13 RID: 3347 RVA: 0x00050D90 File Offset: 0x0004EF90
	public override void Init()
	{
		base.Init();
		AudioListener.volume = 0f;
		GameManager.Instance.InitChapter(this.m_Chapter, this.m_ChapterStartPoint, this);
		if (this.m_Chapter != Chapters.ONE)
		{
			this.DeathController = GameManager.Instance.AssetManager.CreateAsset<DeathController>("GamePlay/Scenes/DeathController");
		}
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x00050DE8 File Offset: 0x0004EFE8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		GameManager.Instance.ChapterInitOnComplete();
		if (GameManager.Instance.GameData.CurrentSaveFile.IsNewGamePlus)
		{
			GameManager.Instance.Player.AllowSeeingTool(true);
			GameManager.Instance.Player.EnableSeeingTool(true);
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.Internecions[0] == 1)
		{
			GameManager.Instance.GameCamera.WeaponCamera.GetComponent<AmplifyPostProcess>().enabled = true;
		}
		base.StartChapter();
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x00050E74 File Offset: 0x0004F074
	public override void InitializeChapter()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create(string.Empty, string.Empty, string.Empty, 0f, false, 0f));
		if (this.DeathController)
		{
			this.DeathController.OnDeath += this.HandleDeathControllerOnDeath;
			this.DeathController.Activate();
		}
		BaseController baseController = this.m_Controllers[this.m_CurrentController];
		if (baseController)
		{
			baseController.OnComplete += this.HandleControllerOnComplete;
			baseController.Activate();
		}
		DOTweenUtil.DOAudioListenerVolume(1f, 1f, null).SetDelay(1f).SetEase(Ease.InQuad);
		this.m_IsActive = true;
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x00050F2F File Offset: 0x0004F12F
	private void Update()
	{
		if (this.m_IsActive && GameManager.Instance.GameData.CurrentSaveFile != null)
		{
			GameManager.Instance.GameData.CurrentSaveFile.PlayTime += Time.deltaTime;
		}
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x00050F6C File Offset: 0x0004F16C
	private void HandleControllerOnComplete(object sender, EventArgs e)
	{
		this.m_Controllers[this.m_CurrentController].Dispose();
		this.m_CurrentController++;
		if (this.m_CurrentController >= this.m_Controllers.Length)
		{
			this.CompleteChapter();
			return;
		}
		BaseController baseController = this.m_Controllers[this.m_CurrentController];
		if (baseController)
		{
			baseController.OnComplete += this.HandleControllerOnComplete;
			baseController.Activate();
		}
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x00050FE0 File Offset: 0x0004F1E0
	private void CompleteChapter()
	{
		this.m_IsActive = false;
		switch (this.m_Chapter)
		{
		case Chapters.ONE:
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH2Data = new CH2DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CurrentChapter = 2;
			this.LoadChapter("CH2");
			return;
		case Chapters.TWO:
			GameManager.Instance.GameData.CurrentSaveFile.CH2Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data = new CH3DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CurrentChapter = 3;
			this.LoadChapter("CH3");
			return;
		case Chapters.THREE:
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data = new CH4DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CurrentChapter = 4;
			this.LoadChapter("CH4");
			return;
		case Chapters.FOUR:
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH5Data = new CH5DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CurrentChapter = 5;
			this.LoadChapter("CH5");
			return;
		case Chapters.FIVE:
			SceneManager.LoadScene("Apartment");
			base.Dispose();
			return;
		default:
			return;
		}
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x00051178 File Offset: 0x0004F378
	private void LoadChapter(string chapter)
	{
		GameManager.Instance.GameDataManager.Save(true, false);
		GameManager.Instance.ClearObjective();
		GameManager.Instance.LoadScene(new GenericLoaderDataVO(chapter));
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x000511A8 File Offset: 0x0004F3A8
	private void HandleDeathControllerOnDeath(object sender, EventArgs e)
	{
		GameManager.Instance.GameData.CurrentSaveFile.HasDied = true;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data != null)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InternecionValue = -1;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data != null)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.InternecionValue = -1;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null)
		{
			for (int i = 0; i < GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools.Length; i++)
			{
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[i] = -1;
			}
		}
		switch (this.m_Chapter)
		{
		case Chapters.ONE:
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.HasDied = true;
			RenderSettings.skybox.color = AmbienceColors.CH1_Base;
			break;
		case Chapters.TWO:
			GameManager.Instance.GameData.CurrentSaveFile.CH2Data.HasDied = true;
			RenderSettings.skybox.color = AmbienceColors.CH2_Base;
			break;
		case Chapters.THREE:
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasDied = true;
			RenderSettings.skybox.color = AmbienceColors.CH3_Base;
			break;
		case Chapters.FOUR:
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.HasDied = true;
			RenderSettings.skybox.color = AmbienceColors.CH4_Base;
			break;
		case Chapters.FIVE:
			GameManager.Instance.GameData.CurrentSaveFile.CH5Data.HasDied = true;
			RenderSettings.skybox.color = AmbienceColors.CH5_Base;
			break;
		}
		DynamicGI.UpdateEnvironment();
		GameManager.Instance.GameDataManager.Save(true, true);
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x00051398 File Offset: 0x0004F598
	protected override void OnDisposed()
	{
		if (this.DeathController)
		{
			this.DeathController.Dispose();
		}
		for (int i = 0; i < this.m_Controllers.Length; i++)
		{
			BaseController baseController = this.m_Controllers[i];
			if (baseController)
			{
				baseController.Dispose();
			}
		}
		base.OnDisposed();
	}

	// Token: 0x04000B6E RID: 2926
	[Header("< General >")]
	[SerializeField]
	private Chapters m_Chapter;

	// Token: 0x04000B6F RID: 2927
	[SerializeField]
	private Transform m_ChapterStartPoint;

	// Token: 0x04000B70 RID: 2928
	[Header("< Controllers >")]
	[SerializeField]
	private BaseController[] m_Controllers;

	// Token: 0x04000B72 RID: 2930
	private int m_CurrentController;

	// Token: 0x04000B73 RID: 2931
	private bool m_IsActive;
}
