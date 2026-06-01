using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using InControl;
using S13Audio;
using TMG.AssetBundles;
using TMG.Core;
using TMG.Data;
using TMG.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Token: 0x020001AE RID: 430
public class GameManager : TMGAbstractDisposable
{
	// Token: 0x1400009C RID: 156
	// (add) Token: 0x060012C5 RID: 4805 RVA: 0x000682E0 File Offset: 0x000664E0
	// (remove) Token: 0x060012C6 RID: 4806 RVA: 0x00068318 File Offset: 0x00066518
	public event EventHandler OnUnpaused;

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x060012C7 RID: 4807 RVA: 0x0006834D File Offset: 0x0006654D
	// (set) Token: 0x060012C8 RID: 4808 RVA: 0x00068354 File Offset: 0x00066554
	public S13AudioManager S13AudioManager
	{
		get
		{
			return S13AudioManager.Instance;
		}
		protected set
		{
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x060012C9 RID: 4809 RVA: 0x00068356 File Offset: 0x00066556
	// (set) Token: 0x060012CA RID: 4810 RVA: 0x0006835E File Offset: 0x0006655E
	public bool isPauseReady { get; private set; }

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x060012CB RID: 4811 RVA: 0x00068367 File Offset: 0x00066567
	// (set) Token: 0x060012CC RID: 4812 RVA: 0x0006836F File Offset: 0x0006656F
	public bool isPaused { get; private set; }

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x060012CD RID: 4813 RVA: 0x00068378 File Offset: 0x00066578
	public ObjectiveDataVO CurrentObjective
	{
		get
		{
			return this.m_CurrentObjective;
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x060012CE RID: 4814 RVA: 0x00068380 File Offset: 0x00066580
	public bool HasController
	{
		get
		{
			return InputManager.Devices != null && InputManager.Devices.Count > 0;
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x060012CF RID: 4815 RVA: 0x00068398 File Offset: 0x00066598
	public static GameManager Instance
	{
		get
		{
			if (GameManager.m_Instance == null)
			{
				GameManager.m_Instance = new GameManager();
			}
			return GameManager.m_Instance;
		}
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x000683B0 File Offset: 0x000665B0
	protected GameManager()
	{
		this.isPaused = false;
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x000683C0 File Offset: 0x000665C0
	public void InitChapter(Chapters chapter, Transform startPoint, ChapterController controller)
	{
		if (!this.m_WhooshClip)
		{
			this.m_WhooshClip = GameManager.m_Instance.GetAudioClip("Audio/SFX/SFX_HUD_whoosh_01");
		}
		if (!this.m_PauseClip)
		{
			this.m_PauseClip = GameManager.m_Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_inktoy");
		}
		this.ShowScreenBlocker(0f, 0f, null);
		this.Player = GameManager.Instance.AssetManager.CreateAsset<PlayerController>("GamePlay/Characters/Player/PlayerController");
		this.Player.transform.eulerAngles = startPoint.eulerAngles;
		this.Player.GoToAndLookAt(startPoint);
		this.ParticleManager.Initialize();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		switch (chapter)
		{
		case Chapters.ONE:
			this.InitChapter1(controller);
			return;
		case Chapters.TWO:
			this.InitChapter2(controller);
			return;
		case Chapters.THREE:
			this.InitChapter3(controller);
			return;
		case Chapters.FOUR:
			this.InitChapter4(controller);
			return;
		case Chapters.FIVE:
			this.InitChapter5(controller);
			return;
		default:
			return;
		}
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x000684BC File Offset: 0x000666BC
	private void InitChapter1(ChapterController controller)
	{
		this.CurrentChapter = controller;
		this.Player.SetCameraSway(true);
		this.Player.SetLock(true, false);
		this.CurrentAmbience = AmbienceColors.CH1_Base;
		this.S13AudioManager.InvokeEvent("evt_game_at_loading_chapter1", 0f);
		Object.Instantiate<GameObject>(this.AssetManager.GetAsset<GameObject>("GamePlay/Chapters/CH1_SecretMessage"), Vector3.zero, Quaternion.identity);
		this.BaseChapterInitializers(1);
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x00068530 File Offset: 0x00066730
	private void InitChapter2(ChapterController controller)
	{
		this.CurrentChapter = controller;
		this.Player.SetInteraction(false);
		this.Player.SetLock(true, false);
		this.CurrentAmbience = AmbienceColors.CH2_Base;
		this.S13AudioManager.InvokeEvent("evt_game_at_loading_chapter2", 0f);
		Object.Instantiate<GameObject>(this.AssetManager.GetAsset<GameObject>("GamePlay/Chapters/CH2_SecretMessage"), Vector3.zero, Quaternion.identity);
		this.BaseChapterInitializers(2);
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x000685A4 File Offset: 0x000667A4
	private void InitChapter3(ChapterController controller)
	{
		this.CurrentChapter = controller;
		this.Player.SetCameraSway(false);
		this.Player.SetLock(true, false);
		this.CurrentAmbience = AmbienceColors.CH3_Base;
		this.S13AudioManager.InvokeEvent("evt_game_at_loading_chapter3", 0f);
		Object.Instantiate<GameObject>(this.AssetManager.GetAsset<GameObject>("GamePlay/Chapters/CH3_SecretMessage"), Vector3.zero, Quaternion.identity);
		this.BaseChapterInitializers(3);
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x00068618 File Offset: 0x00066818
	private void InitChapter4(ChapterController controller)
	{
		this.CurrentChapter = controller;
		this.Player.SetCameraSway(true);
		this.Player.SetLock(true, false);
		this.CurrentAmbience = AmbienceColors.CH4_Base;
		this.S13AudioManager.InvokeEvent("evt_game_at_loading_chapter4", 0f);
		Object.Instantiate<GameObject>(this.AssetManager.GetAsset<GameObject>("GamePlay/Chapters/CH4_SecretMessage"), Vector3.zero, Quaternion.identity);
		this.BaseChapterInitializers(4);
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x0006868C File Offset: 0x0006688C
	private void InitChapter5(ChapterController controller)
	{
		this.CurrentChapter = controller;
		this.Player.SetCameraSway(true);
		this.Player.SetLock(true, false);
		this.CurrentAmbience = AmbienceColors.CH5_Base;
		this.S13AudioManager.InvokeEvent("evt_game_at_loading_chapter5", 0f);
		Object.Instantiate<GameObject>(this.AssetManager.GetAsset<GameObject>("GamePlay/Chapters/CH5_SecretMessage"), Vector3.zero, Quaternion.identity);
		this.BaseChapterInitializers(5);
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00068700 File Offset: 0x00066900
	private void BaseChapterInitializers(int currentChapter)
	{
		this.HideCrosshair();
		this.LockPause();
		RenderSettings.skybox = new Material(Shader.Find("Skybox/Skybox Color"));
		RenderSettings.ambientMode = AmbientMode.Skybox;
		RenderSettings.skybox.color = this.CurrentAmbience;
		DynamicGI.UpdateEnvironment();
		if (GameManager.Instance.GameCamera)
		{
			GameManager.Instance.GameCamera.Brightness.SetBrightness(GameManager.Instance.PlayerSettings.Brightness);
		}
		this.Player.SetSensitivity(GameManager.Instance.PlayerSettings.Sensitivity);
		if (this.AiGlobalNetwork != null)
		{
			this.AiGlobalNetwork.Dispose();
		}
		this.AiGlobalNetwork = AiGlobalNetwork.Create();
		this.GameData.CurrentSaveFile.CurrentChapter = currentChapter;
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x000687C8 File Offset: 0x000669C8
	public void ChapterInitOnComplete()
	{
		this.AiGlobalNetwork.BuildPathing();
		if (this.InkEffectManager == null)
		{
			this.InkEffectManager = new GlobalInkEffectManager();
		}
		this.InkEffectManager.GetEffects();
		this.InkEffectManager.SetActive(false, true);
		if (SeasonalController.Instance != null && this.CurrentChapter != null)
		{
			SeasonalController.Instance.Activate(this.CurrentChapter.Chapter);
		}
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x0006883B File Offset: 0x00066A3B
	public AudioClip GetAudioClip(string assetKey)
	{
		return GameManager.Instance.AssetManager.GetAsset<AudioClip>(assetKey);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x0006884D File Offset: 0x00066A4D
	public AudioClip[] GetAudioClips(string folderKey)
	{
		return GameManager.Instance.AssetManager.GetAssets<AudioClip>(folderKey);
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0006885F File Offset: 0x00066A5F
	private void CheckScreenBlocker()
	{
		if (!this.m_ScreenBlockerController)
		{
			this.m_ScreenBlockerController = GameManager.Instance.UIManager.Show<ScreenBlockerController>("UI/Blocker/ScreenBlockerController", "BLOCKER", null);
		}
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x0006888E File Offset: 0x00066A8E
	private void CheckWhiteScreenBlocker()
	{
		if (!this.m_ScreenWhiteBlockerController)
		{
			this.m_ScreenWhiteBlockerController = GameManager.Instance.UIManager.Show<ScreenBlockerController>("UI/Blocker/ScreenWhiteBlockerController", "BLOCKER", null);
		}
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x000688C0 File Offset: 0x00066AC0
	public void ShowScreenBlocker(float duration = 0.5f, float delay = 0f, Action onComplete = null)
	{
		this.CheckScreenBlocker();
		this.m_BlockerOnShow = onComplete;
		this.m_ScreenBlockerController.Show(duration, delay);
		this.m_ScreenBlockerController.OnShow -= this.HandleScreenBlockerOnShown;
		this.m_ScreenBlockerController.OnShow += this.HandleScreenBlockerOnShown;
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x00068918 File Offset: 0x00066B18
	public void HideScreenBlocker(float duration = 0.5f, float delay = 0f, Action onComplete = null)
	{
		this.CheckScreenBlocker();
		this.m_BlockerOnHide = onComplete;
		this.m_ScreenBlockerController.Hide(duration, delay);
		this.m_ScreenBlockerController.OnHide -= this.HandleScreenBlockerOnHide;
		this.m_ScreenBlockerController.OnHide += this.HandleScreenBlockerOnHide;
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x0006896D File Offset: 0x00066B6D
	public void KillScreenBlockerFadeTween()
	{
		this.m_ScreenBlockerController.KillFadeTween();
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x0006897C File Offset: 0x00066B7C
	public void ShowWhiteScreenBlocker(float duration = 0.5f, float delay = 0f, Action onComplete = null)
	{
		this.CheckWhiteScreenBlocker();
		this.m_BlockerOnShow = onComplete;
		this.m_ScreenWhiteBlockerController.Show(duration, delay);
		this.m_ScreenWhiteBlockerController.OnShow -= this.HandleScreenWhiteBlockerOnShown;
		this.m_ScreenWhiteBlockerController.OnShow += this.HandleScreenWhiteBlockerOnShown;
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x000689D4 File Offset: 0x00066BD4
	public void HideWhiteScreenBlocker(float duration = 0.5f, float delay = 0f, Action onComplete = null)
	{
		this.CheckWhiteScreenBlocker();
		this.m_BlockerOnHide = onComplete;
		this.m_ScreenWhiteBlockerController.Hide(duration, delay);
		this.m_ScreenWhiteBlockerController.OnHide -= this.HandleScreenWhiteBlockerOnHide;
		this.m_ScreenWhiteBlockerController.OnHide += this.HandleScreenWhiteBlockerOnHide;
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x00068A29 File Offset: 0x00066C29
	private void HandleScreenBlockerOnShown(object sender, EventArgs e)
	{
		if (this.m_ScreenBlockerController != null)
		{
			this.m_ScreenBlockerController.OnShow -= this.HandleScreenBlockerOnShown;
		}
		if (this.m_BlockerOnShow != null)
		{
			this.m_BlockerOnShow();
		}
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x00068A63 File Offset: 0x00066C63
	private void HandleScreenBlockerOnHide(object sender, EventArgs e)
	{
		this.m_ScreenBlockerController.OnHide -= this.HandleScreenBlockerOnHide;
		if (this.m_BlockerOnHide != null)
		{
			this.m_BlockerOnHide();
		}
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x00068A8F File Offset: 0x00066C8F
	private void HandleScreenWhiteBlockerOnShown(object sender, EventArgs e)
	{
		this.m_ScreenWhiteBlockerController.OnShow -= this.HandleScreenWhiteBlockerOnShown;
		if (this.m_BlockerOnShow != null)
		{
			this.m_BlockerOnShow();
		}
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x00068ABB File Offset: 0x00066CBB
	private void HandleScreenWhiteBlockerOnHide(object sender, EventArgs e)
	{
		this.m_ScreenWhiteBlockerController.OnHide -= this.HandleScreenWhiteBlockerOnHide;
		if (this.m_BlockerOnHide != null)
		{
			this.m_BlockerOnHide();
		}
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x00068AE8 File Offset: 0x00066CE8
	public void ShowChapterTitle(string chapter, string title, bool showBlocker = true)
	{
		S13AudioManager.Instance.InvokeEvent("evt_game_at_chapter_titles", 0f);
		ChapterTitleDataVO chapterTitleDataVO = ChapterTitleDataVO.Create(chapter, title, showBlocker);
		GameManager.Instance.UIManager.Show<ChapterTitleModalController>("UI/Modals/ChapterTitleModalController", "CHAPTERTITLE", chapterTitleDataVO);
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x00068B30 File Offset: 0x00066D30
	public void ShowHurtBorder(bool isSilent = false)
	{
		if (this.isDead)
		{
			return;
		}
		if (!this.m_HurtBordersController)
		{
			this.m_HurtBordersController = GameManager.Instance.UIManager.Show<HurtBordersController>("UI/Borders/HurtBordersController", "BORDERS", null);
		}
		this.m_HurtBordersController.OnMaxHit -= this.HandleHurtBordersOnHitMax;
		this.m_HurtBordersController.OnMaxHit += this.HandleHurtBordersOnHitMax;
		this.m_HurtBordersController.ShowBorder(isSilent);
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x00068BAD File Offset: 0x00066DAD
	public void Heal()
	{
		this.isDead = false;
		if (this.m_HurtBordersController)
		{
			this.m_HurtBordersController.OnMaxHit -= this.HandleHurtBordersOnHitMax;
			this.m_HurtBordersController.Kill();
			this.m_HurtBordersController = null;
		}
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x00068BEC File Offset: 0x00066DEC
	private void HandleHurtBordersOnHitMax(object sender, EventArgs e)
	{
		this.m_HurtBordersController.OnMaxHit -= this.HandleHurtBordersOnHitMax;
		this.ShowScreenBlocker(0f, 0f, null);
		this.m_HurtBordersController.Kill();
		this.m_HurtBordersController = null;
		this.isDead = false;
		this.Player.Die();
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x00068C48 File Offset: 0x00066E48
	public void ShowCrosshair()
	{
		if (!GameManager.Instance.PlayerSettings.Crosshair)
		{
			this.KillCrosshair();
			return;
		}
		if (!this.m_MainCrosshairController)
		{
			this.m_MainCrosshairController = GameManager.Instance.UIManager.Show<MainCrosshairController>("UI/Crosshairs/MainCrosshairController", "CROSSHAIR", null);
			return;
		}
		this.m_MainCrosshairController.Show();
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00068CA6 File Offset: 0x00066EA6
	public void HideCrosshair()
	{
		if (this.m_MainCrosshairController)
		{
			this.m_MainCrosshairController.Hide();
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x00068CC0 File Offset: 0x00066EC0
	public void KillCrosshair()
	{
		if (this.m_MainCrosshairController)
		{
			this.m_MainCrosshairController.Dispose();
			this.m_MainCrosshairController = null;
		}
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x00068CE1 File Offset: 0x00066EE1
	public void UnlockPause()
	{
		this.isPauseReady = true;
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x00068CEA File Offset: 0x00066EEA
	public void LockPause()
	{
		this.isPauseReady = false;
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x00068CF4 File Offset: 0x00066EF4
	public void PauseGame()
	{
		Time.timeScale = 0f;
		DOTween.PauseAll();
		this.AudioManager.PauseAll();
		if (this.m_PauseClip)
		{
			GameManager.Instance.AudioManager.Play(this.m_PauseClip, AudioObjectType.SOUND_EFFECT, 0, false);
		}
		this.S13AudioManager.InvokeEvent("evt_game_at_paused", 0f);
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00068D58 File Offset: 0x00066F58
	public void UnpauseGame()
	{
		Time.timeScale = 1f;
		List<Tween> list = DOTween.PausedTweens(null);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Tween tween = list[i];
				if (tween != null)
				{
					tween.Play<Tween>();
				}
			}
		}
		this.AudioManager.ResumeAll();
		this.OnUnpaused.Send(this);
		this.S13AudioManager.InvokeEvent("evt_game_at_resume", 0f);
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x00068DC8 File Offset: 0x00066FC8
	public void Pause()
	{
		if (!this.m_PauseMenu && !this.isPaused)
		{
			this.isPaused = true;
			this.m_PauseMenu = GameManager.Instance.UIManager.Show<GameMenuController>("UI/Menus/GameMenuController", "PAUSE", null);
			this.m_PauseMenu.OnPlayOutComplete -= this.HandlePauseMenuPlayOutComplete;
			this.m_PauseMenu.OnPlayOutComplete += this.HandlePauseMenuPlayOutComplete;
		}
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x00068E40 File Offset: 0x00067040
	public void Unpause()
	{
		if (this.m_PauseMenu && this.m_PauseMenu.IsQuitting)
		{
			return;
		}
		if (this.m_PauseMenu && this.isPaused)
		{
			this.isPaused = false;
			this.m_PauseMenu.CloseMenu();
		}
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x00068E90 File Offset: 0x00067090
	public AudioObject ShowDialogue(DialogueDataVO dataVO)
	{
		AudioObject audioObject;
		if (dataVO.DialogueClip != null)
		{
			audioObject = GameManager.Instance.AudioManager.Play(dataVO.DialogueClip, AudioObjectType.DIALOGUE, 0, true);
		}
		else
		{
			audioObject = GameManager.Instance.AudioManager.Play(dataVO.Dialogue, AudioObjectType.DIALOGUE, 0, true);
		}
		dataVO.Subtitles.Duration = audioObject.AudioClip.length;
		if (GameManager.Instance.PlayerSettings.Subtitles)
		{
			GameManager.Instance.ShowSubtitles(dataVO.Subtitles.Subtitles, dataVO.Subtitles.Duration, dataVO.Subtitles.IsTrimmed);
		}
		return audioObject;
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x00068F34 File Offset: 0x00067134
	public void ShowSubtitles(string subtitles, float duration, bool isTrimmed = false)
	{
		if (!GameManager.Instance.PlayerSettings.Subtitles)
		{
			return;
		}
		if (!this.m_MainSubtitlesController)
		{
			this.m_MainSubtitlesController = GameManager.Instance.UIManager.Show<MainSubtitlesController>("UI/Subtitles/MainSubtitlesController", "SUBTITLES", null);
		}
		this.m_MainSubtitlesController.ShowSubtitles(subtitles, duration, isTrimmed);
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x00068F8E File Offset: 0x0006718E
	public void KillSubtitles()
	{
		if (this.m_MainSubtitlesController != null)
		{
			this.m_MainSubtitlesController.Dispose();
			this.m_MainSubtitlesController = null;
		}
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x00068FB0 File Offset: 0x000671B0
	public void ShowCollectable(CollectableDataVO dataVO)
	{
		GameManager.Instance.UIManager.Show<CollectableModalController>("UI/Modals/CollectableModalController", "MODAL", dataVO);
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x00068FCD File Offset: 0x000671CD
	public void ShowTutorial(TutorialDataVO data)
	{
		if (!this.m_TutorialPopupController)
		{
			this.m_TutorialPopupController = this.UIManager.Show<TutorialPopupController>("UI/Crosshairs/TutorialPopupController", "CROSSHAIR", data);
			return;
		}
		this.m_TutorialPopupController.Show();
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x00069004 File Offset: 0x00067204
	public void HideTutorial()
	{
		if (this.m_TutorialPopupController)
		{
			this.m_TutorialPopupController.Hide();
		}
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x0006901E File Offset: 0x0006721E
	public void ClearObjective()
	{
		this.m_CurrentObjective = null;
		this.m_ObjectiveController = null;
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x0006902E File Offset: 0x0006722E
	public void UpdateObjective(ObjectiveDataVO data)
	{
		this.m_CurrentObjective = data;
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x00069038 File Offset: 0x00067238
	public void ShowObjective(ObjectiveDataVO data)
	{
		this.m_CurrentObjective = data;
		if (!GameManager.Instance.PlayerSettings.Tips)
		{
			this.UpdateObjective(data);
			return;
		}
		GameManager.Instance.AudioManager.Play(this.m_WhooshClip, AudioObjectType.SOUND_EFFECT, 0, false);
		if (this.m_ObjectiveController)
		{
			this.m_ObjectiveController.OnPlayOutComplete -= this.HandleShowAfterObjectivePlayOutComplete;
			this.m_ObjectiveController.OnPlayOutComplete += this.HandleShowAfterObjectivePlayOutComplete;
			this.m_ObjectiveController.Hide();
			return;
		}
		this.m_ObjectiveController = this.ActualShowObjective();
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x000690D1 File Offset: 0x000672D1
	private ObjectivesController ActualShowObjective()
	{
		return GameManager.Instance.UIManager.Show<ObjectivesController>("UI/Objectives/ObjectiveController", "OBJECTIVE", this.m_CurrentObjective);
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x000690F2 File Offset: 0x000672F2
	private void HandleObjectivePlayOutComplete(object sender, EventArgs e)
	{
		this.m_ObjectiveController.OnPlayOutComplete -= this.HandleObjectivePlayOutComplete;
		this.m_ObjectiveController = null;
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x00069112 File Offset: 0x00067312
	private void HandleShowAfterObjectivePlayOutComplete(object sender, EventArgs e)
	{
		this.m_ObjectiveController.OnPlayOutComplete -= this.HandleShowAfterObjectivePlayOutComplete;
		this.m_ObjectiveController = this.ActualShowObjective();
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x00069137 File Offset: 0x00067337
	private void HandlePauseMenuPlayOutComplete(object sender, EventArgs e)
	{
		this.m_PauseMenu.OnPlayOutComplete -= this.HandlePauseMenuPlayOutComplete;
		this.m_PauseMenu = null;
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x00069158 File Offset: 0x00067358
	public void LoadScene(GenericLoaderDataVO data)
	{
		this.isDead = false;
		this.Player = null;
		this.GameCamera = null;
		this.isPaused = false;
		if (!this.m_GenericLoader)
		{
			this.m_GenericLoader = GameManager.Instance.UIManager.Show<GenericLoaderController>("UI/Loaders/GenericLoaderController", "LOADER", data);
		}
		this.m_GenericLoader.OnLoaded -= this.HandleSceneOnLoaded;
		this.m_GenericLoader.OnLoaded += this.HandleSceneOnLoaded;
		this.m_GenericLoader.LoadScene(data);
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x000691E8 File Offset: 0x000673E8
	private void HandleSceneOnLoaded(object sender, EventArgs e)
	{
		this.m_GenericLoader.OnLoaded -= this.HandleSceneOnLoaded;
		this.m_GenericLoader.HideLoader();
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x0006920C File Offset: 0x0006740C
	public void ShowCredits()
	{
		SceneManager.sceneLoaded += this.HandleCreditsSceneLoaded;
		SceneManager.LoadScene("Empty");
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x00069229 File Offset: 0x00067429
	private void HandleCreditsSceneLoaded(Scene arg0, LoadSceneMode arg1)
	{
		SceneManager.sceneLoaded -= this.HandleCreditsSceneLoaded;
		GameManager.Instance.UIManager.Show<CreditsScreenController>("UI/Views/CreditsScreen", "VIEW", null);
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x00069258 File Offset: 0x00067458
	public void ClearAllGameUI()
	{
		this.KillCrosshair();
		if (this.m_CurrentObjective != null)
		{
			this.m_CurrentObjective.Dispose();
			this.m_CurrentObjective = null;
		}
		if (this.m_HurtBordersController)
		{
			this.m_HurtBordersController.Dispose();
			this.m_HurtBordersController = null;
		}
		if (this.m_ObjectiveController)
		{
			this.m_ObjectiveController.Dispose();
			this.m_ObjectiveController = null;
		}
		if (this.m_PauseMenu)
		{
			this.m_PauseMenu.Dispose();
			this.m_PauseMenu = null;
		}
		if (this.m_MainSubtitlesController)
		{
			this.m_MainSubtitlesController.Dispose();
			this.m_MainSubtitlesController = null;
		}
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x00069304 File Offset: 0x00067504
	public string GetProjectVersion()
	{
		VersionSettingsSO versionSettingsSO = Resources.Load<VersionSettingsSO>("VersionSettings");
		return string.Concat(new string[]
		{
			"v",
			versionSettingsSO.Major.ToString(),
			".",
			versionSettingsSO.Minor.ToString(),
			".",
			versionSettingsSO.Patch.ToString(),
			".",
			versionSettingsSO.Hotfix.ToString()
		});
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x0006937F File Offset: 0x0006757F
	public void Quit()
	{
		Application.Quit();
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x00069388 File Offset: 0x00067588
	protected override void OnDisposed()
	{
		this.isPaused = false;
		if (this.m_PauseMenu)
		{
			this.m_PauseMenu.OnPlayOutComplete -= this.HandlePauseMenuPlayOutComplete;
			this.m_PauseMenu = null;
		}
		if (this.AchievementManager != null)
		{
			this.AchievementManager.Dispose();
		}
		this.AchievementManager = null;
		if (this.InkEffectManager != null)
		{
			this.InkEffectManager.Dispose();
		}
		this.InkEffectManager = null;
		if (this.ParticleManager != null)
		{
			this.ParticleManager.Dispose();
		}
		this.ParticleManager = null;
		if (this.CurrentChapter != null)
		{
			this.CurrentChapter.Dispose();
		}
		this.CurrentChapter = null;
		if (this.AssetManager != null)
		{
			this.AssetManager.Dispose();
		}
		this.AssetManager = null;
		if (this.CharacterManager != null)
		{
			this.CharacterManager.Dispose();
		}
		this.CharacterManager = null;
		if (this.GameDataManager != null)
		{
			this.GameDataManager.Dispose();
		}
		this.GameDataManager = null;
		this.GameData = null;
		this.PlayerSettings.Dispose();
		this.PlayerSettings = null;
		this.Player = null;
		this.GameCamera = null;
		this.SteamManager = null;
		this.m_ScreenBlockerController = null;
		this.m_ScreenWhiteBlockerController = null;
		this.m_GenericLoader = null;
		this.m_MainCrosshairController = null;
		this.m_ObjectiveController = null;
		this.m_MainSubtitlesController = null;
		this.m_HurtBordersController = null;
		this.m_TutorialPopupController = null;
		this.isPaused = false;
		this.m_BlockerOnHide = null;
		this.m_BlockerOnShow = null;
		base.OnDisposed();
	}

	// Token: 0x040011E5 RID: 4581
	public bool isGameLoaded;

	// Token: 0x040011E6 RID: 4582
	public GameDataManager GameDataManager;

	// Token: 0x040011E7 RID: 4583
	public GameData GameData;

	// Token: 0x040011E8 RID: 4584
	public PlayerSettings PlayerSettings;

	// Token: 0x040011E9 RID: 4585
	public AssetBundleManager AssetBundleManager;

	// Token: 0x040011EA RID: 4586
	public AssetManager AssetManager;

	// Token: 0x040011EB RID: 4587
	public UIManager UIManager;

	// Token: 0x040011EC RID: 4588
	public AudioManager AudioManager;

	// Token: 0x040011ED RID: 4589
	public PoolingManager PoolingManager;

	// Token: 0x040011EE RID: 4590
	public AchievementManager AchievementManager;

	// Token: 0x040011EF RID: 4591
	public SteamManager SteamManager;

	// Token: 0x040011F0 RID: 4592
	public ParticleManager ParticleManager;

	// Token: 0x040011F1 RID: 4593
	public GameCamera GameCamera;

	// Token: 0x040011F2 RID: 4594
	public PlayerController Player;

	// Token: 0x040011F3 RID: 4595
	public ChapterController CurrentChapter;

	// Token: 0x040011F4 RID: 4596
	public GlobalInkEffectManager InkEffectManager;

	// Token: 0x040011F5 RID: 4597
	public AiGlobalNetwork AiGlobalNetwork;

	// Token: 0x040011F6 RID: 4598
	public CharacterManager CharacterManager;

	// Token: 0x040011F9 RID: 4601
	private ScreenBlockerController m_ScreenBlockerController;

	// Token: 0x040011FA RID: 4602
	private ScreenBlockerController m_ScreenWhiteBlockerController;

	// Token: 0x040011FB RID: 4603
	private GenericLoaderController m_GenericLoader;

	// Token: 0x040011FC RID: 4604
	private MainCrosshairController m_MainCrosshairController;

	// Token: 0x040011FD RID: 4605
	private GameMenuController m_PauseMenu;

	// Token: 0x040011FE RID: 4606
	private MainSubtitlesController m_MainSubtitlesController;

	// Token: 0x040011FF RID: 4607
	private ObjectivesController m_ObjectiveController;

	// Token: 0x04001200 RID: 4608
	private HurtBordersController m_HurtBordersController;

	// Token: 0x04001201 RID: 4609
	private TutorialPopupController m_TutorialPopupController;

	// Token: 0x04001202 RID: 4610
	private ObjectiveDataVO m_CurrentObjective;

	// Token: 0x04001203 RID: 4611
	private Action m_BlockerOnShow;

	// Token: 0x04001204 RID: 4612
	private Action m_BlockerOnHide;

	// Token: 0x04001205 RID: 4613
	public bool isDead;

	// Token: 0x04001206 RID: 4614
	public Color CurrentAmbience;

	// Token: 0x04001207 RID: 4615
	private GameState m_GameState;

	// Token: 0x04001208 RID: 4616
	private AudioClip m_WhooshClip;

	// Token: 0x04001209 RID: 4617
	private AudioClip m_PauseClip;

	// Token: 0x0400120A RID: 4618
	private static GameManager m_Instance;
}
