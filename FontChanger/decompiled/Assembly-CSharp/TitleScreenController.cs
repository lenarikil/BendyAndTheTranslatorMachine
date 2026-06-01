using System;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using InControl;
using S13Audio;
using Steamworks;
using TMG.Controls;
using TMG.Data;
using TMG.UI;
using TMG.UI.Controls;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001F6 RID: 502
public class TitleScreenController : BaseUIController
{
	// Token: 0x17000175 RID: 373
	// (get) Token: 0x0600153D RID: 5437 RVA: 0x00073148 File Offset: 0x00071348
	// (set) Token: 0x0600153E RID: 5438 RVA: 0x00073150 File Offset: 0x00071350
	public AudioObject TitleMusicAudioObject { get; private set; }

	// Token: 0x0600153F RID: 5439 RVA: 0x0007315C File Offset: 0x0007135C
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Visuals.localScale = AspectRatioUtil.GetFullScale();
		GameManager.Instance.LockPause();
		GameManager.Instance.AudioManager.ListenerSetActive(true);
		this.m_WhooshClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Whoosh");
		this.m_SketchesMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH1/MUS_Title_Music_Sketches");
		GameManager.Instance.GameData.NoSaveFile = null;
		this.SetupMenus();
		this.InitializeChapterImages();
		this.ShowMainMenu();
		this.CheckForController();
		this.CheckInitialInput();
		this.m_SelectNav.Init(NavInputDataVO.Create("A", "MENU/CONTROL_SELECT"));
		this.m_BackNav.Init(NavInputDataVO.Create("B", "MENU/CONTROL_BACK"));
		this.m_ActiveMenuItemButtons = this.m_MainMenuItemButtons;
		this.m_BlackOutImage.color = new Color(0f, 0f, 0f, 1f);
		this.m_FullFlickerImage.color = new Color(0f, 0f, 0f, 0f);
		this.m_LightFlickerImage.color = new Color(1f, 1f, 1f, 0f);
		this.m_CircleImage.color = new Color(0f, 0f, 0f, 1f);
		this.m_CircleImageColor.enabled = false;
		string text = "MENU/CHAPTER_COPY";
		if (LocalizationManager.TryGetTranslation("MENU/CHAPTER_COPY", out text, true, 0, true, true, null, null))
		{
			this.m_ChapterLbl.GetComponent<TextMeshProUGUI>().text = text.ToUpper();
		}
		this.m_VersionLabel.text = GameManager.Instance.GetProjectVersion();
		InputManager.OnDeviceAttached += this.HandleInputManagerOnDeviceAttached;
		InputManager.OnDeviceDetached += this.HandleInputManagerOnDeviceDetached;
		this.m_ChapterArrows.OnLeft += this.HandleChapterArrowOnLeft;
		this.m_ChapterArrows.OnRight += this.HandleChapterArrowOnRight;
		this.m_CircleBtn.OnEnter += this.HandleCircleBtnOnEnter;
		this.m_CircleBtn.OnExit += this.HandleCircleBtnOnExit;
		this.m_CircleBtn.OnClick += this.HandleCircleBtnOnClick;
		this.m_KBBackBtn.OnClick += this.HandleKBBackBtnOnClick;
		this.m_StoreBtn.gameObject.SetActive(false);
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x000733D0 File Offset: 0x000715D0
	private void SetupMenus()
	{
		this.GetButtonData(ref this.m_BeginBtn, ref this.m_MainMenuItemButtons, "MENU/MENU_BEGIN", new Action(this.CheckMainMenuItem));
		this.GetButtonData(ref this.m_OptionsBtn, ref this.m_MainMenuItemButtons, "MENU/MENU_OPTIONS", new Action(this.CheckMainMenuItem));
		this.GetButtonData(ref this.m_QuitBtn, ref this.m_MainMenuItemButtons, "MENU/MENU_QUIT", new Action(this.CheckMainMenuItem));
		this.GetButtonData(ref this.m_Slot01Btn, ref this.m_SelectSlotMenuItemButtons, "SAVE 1", new Action(this.CheckSelectedSlotItem));
		this.GetButtonData(ref this.m_Slot02Btn, ref this.m_SelectSlotMenuItemButtons, "SAVE 2", new Action(this.CheckSelectedSlotItem));
		this.GetButtonData(ref this.m_Slot03Btn, ref this.m_SelectSlotMenuItemButtons, "SAVE 3", new Action(this.CheckSelectedSlotItem));
		this.m_Slot01Label.text = this.GetCurrentChapter(0);
		this.m_Slot02Label.text = this.GetCurrentChapter(1);
		this.m_Slot03Label.text = this.GetCurrentChapter(2);
		this.GetButtonData(ref this.m_ContinueBtn, ref this.m_BeginMenuItemButtons, "MENU/BEGIN_CONTINUE", new Action(this.CheckSelectedBeginMenu));
		this.GetButtonData(ref this.m_LoadGameBtn, ref this.m_BeginMenuItemButtons, "MENU/BEGIN_NEW_GAME", new Action(this.CheckSelectedBeginMenu));
		this.GetButtonData(ref this.m_ChaptersBtn, ref this.m_BeginMenuItemButtons, "MENU/BEGIN_SELECT_CHAPTER", new Action(this.CheckSelectedBeginMenu));
		this.GetButtonData(ref this.m_WarningYesBtn, ref this.m_WarningMenuItemButtons, "YES", new Action(this.WarningYes));
		this.GetButtonData(ref this.m_WarningNoBtn, ref this.m_WarningMenuItemButtons, "NO", new Action(this.WarningNo));
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x00073594 File Offset: 0x00071794
	private void GetButtonData(ref MenuItemButton button, ref List<MenuItemButton> buttonList, string title, Action callback)
	{
		button.Init(MenuItemButtonDataVO.Create(title, callback));
		button.OnSelected += this.HandleMenuItemOnSelected;
		buttonList.Add(button);
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x000735C4 File Offset: 0x000717C4
	private string GetCurrentChapter(int index)
	{
		SaveFileData saveFileData = GameManager.Instance.GameData.SaveFiles[index];
		string text = "- EMPTY -";
		if (saveFileData != null && saveFileData.PlayTime > 0f)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)saveFileData.PlayTime);
			text = "CHAPTER " + saveFileData.CurrentChapter.ToString() + "  -  " + string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
		}
		return text;
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x00073650 File Offset: 0x00071850
	private void HandleKBBackBtnOnClick(object sender, EventArgs e)
	{
		this.GetBackFromCurrentMenuItem();
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x00073658 File Offset: 0x00071858
	private void WarningYes()
	{
		this.HideWarningMenu();
		this.NewGame();
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x00073666 File Offset: 0x00071866
	private void WarningNo()
	{
		this.HideWarningMenu();
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x0007366E File Offset: 0x0007186E
	private void HandleCircleBtnOnEnter(object sender, EventArgs e)
	{
		this.m_CircleImage.color = this.m_CircleImageColor.color;
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x00073686 File Offset: 0x00071886
	private void HandleCircleBtnOnExit(object sender, EventArgs e)
	{
		this.m_CircleImage.color = new Color(0f, 0f, 0f, 1f);
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x000736AC File Offset: 0x000718AC
	private void HandleCircleBtnOnClick(object sender, EventArgs e)
	{
		this.CheckSelectedChapter();
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x000736B4 File Offset: 0x000718B4
	private void HandleChapterArrowOnLeft(object sender, EventArgs e)
	{
		this.m_SelectedChapter--;
		if (this.m_SelectedChapter < 0)
		{
			this.m_SelectedChapter = this.m_MaxChapters - 1;
		}
		this.CheckChapterSelected();
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x000736E1 File Offset: 0x000718E1
	private void HandleChapterArrowOnRight(object sender, EventArgs e)
	{
		this.m_SelectedChapter++;
		if (this.m_SelectedChapter >= this.m_MaxChapters)
		{
			this.m_SelectedChapter = 0;
		}
		this.CheckChapterSelected();
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x0007370C File Offset: 0x0007190C
	private void InitializeChapterImages()
	{
		this.m_ChapterLbl.SetTerm("MENU/CHAPTER_COPY");
		this.m_ChapterNumberLbl.SetTerm("MENU/CH1");
		this.m_ChapterTitleLbl.SetTerm("MENU/CH1_TITLE");
		this.DisableAllChapterImages();
		this.m_CH1Image.gameObject.SetActive(true);
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x00073760 File Offset: 0x00071960
	private void DisableAllChapterImages()
	{
		this.m_CH1Image.gameObject.SetActive(false);
		this.m_CH2Image.gameObject.SetActive(false);
		this.m_CH3Image.gameObject.SetActive(false);
		this.m_CH4Image.gameObject.SetActive(false);
		this.m_CH5Image.gameObject.SetActive(false);
		this.m_ArchivesImage.gameObject.SetActive(false);
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x000737D3 File Offset: 0x000719D3
	private void HandleInputManagerOnDeviceAttached(InputDevice obj)
	{
		this.CheckForController();
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x000737DC File Offset: 0x000719DC
	private void HandleInputManagerOnDeviceDetached(InputDevice obj)
	{
		this.CheckForController();
		for (int i = 0; i < this.m_ActiveMenuItemButtons.Count; i++)
		{
			this.m_ActiveMenuItemButtons[i].Button.OnPointerExit(null);
		}
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x0007381C File Offset: 0x00071A1C
	private void CheckForController()
	{
		this.m_NavigationInput.SetActive(GameManager.Instance.HasController);
		this.m_NavicationKB.SetActive(!GameManager.Instance.HasController);
		this.m_WarningControllerNav.SetActive(GameManager.Instance.HasController);
		this.m_WarningKBNav.SetActive(!GameManager.Instance.HasController);
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x00073883 File Offset: 0x00071A83
	public void SetNavigationInput(bool hasSelect, bool hasBack)
	{
		this.m_SelectNav.gameObject.SetActive(hasSelect);
		this.m_BackNav.gameObject.SetActive(hasBack);
		this.m_KBBackBtn.gameObject.SetActive(hasBack);
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x000738B8 File Offset: 0x00071AB8
	public override void PlayIn()
	{
		GameManager.Instance.AudioManager.Play(this.m_WhooshClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.TitleMusicAudioObject = GameManager.Instance.AudioManager.Play(this.m_SketchesMusicClip, AudioObjectType.MUSIC, -1, false);
		this.m_LightFlickerImage.DOFade(0.075f, 0.2f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
		this.m_FullFlickerImage.DOFade(0.05f, 0.1f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		GameManager.Instance.HideScreenBlocker(0f, 0f, null);
		this.m_BlackOutImage.DOFade(0f, 0.5f).OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0007397F File Offset: 0x00071B7F
	public override void PlayInComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_game_at_main_menu", 0f);
		base.PlayInComplete();
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x0007399B File Offset: 0x00071B9B
	private void CheckInitialInput()
	{
		if (GameManager.Instance.HasController)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			return;
		}
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x000739C4 File Offset: 0x00071BC4
	private void Update()
	{
		if (!GameManager.Instance.HasController || this.m_CurrentMenuItem == TitleScreenController.MenuItem.OPTIONS)
		{
			return;
		}
		if (InputUtil.GetInputY(out this.m_ActiveAxisY) && Time.unscaledTime > this.m_SelectYTimeNext)
		{
			this.m_SelectYTimeNext = Time.unscaledTime + this.m_SelectYTimeRate;
			if (this.m_ActiveAxisY > this.m_AxisThreshold)
			{
				this.m_SelectedIndex--;
			}
			else if (this.m_ActiveAxisY < -this.m_AxisThreshold)
			{
				this.m_SelectedIndex++;
			}
			if (this.m_SelectedIndex >= this.m_IndexMax)
			{
				this.m_SelectedIndex = 0;
			}
			else if (this.m_SelectedIndex < 0)
			{
				this.m_SelectedIndex = this.m_IndexMax - 1;
			}
			this.CheckActiveMenuItemButtons();
		}
		if (this.m_CurrentMenuItem == TitleScreenController.MenuItem.CHAPTERS)
		{
			if (InputUtil.GetInputX(out this.m_ActiveAxisX) && Time.unscaledTime > this.m_SelectXTimeNext)
			{
				this.m_SelectXTimeNext = Time.unscaledTime + this.m_SelectXTimeRate;
				if (this.m_ActiveAxisX > this.m_AxisThreshold)
				{
					this.m_ChapterArrows.TriggerRight();
				}
				else if (this.m_ActiveAxisX < -this.m_AxisThreshold)
				{
					this.m_ChapterArrows.TriggerLeft();
				}
			}
			if (this.m_ActiveAxisX > -this.m_AxisThreshold && this.m_ActiveAxisX < this.m_AxisThreshold)
			{
				this.m_SelectXTimeNext = 0f;
			}
		}
		if (Input.GetAxis("Mouse Y") != 0f)
		{
			this.m_NavigationInput.SetActive(false);
			this.m_NavicationKB.SetActive(true);
			this.m_WarningControllerNav.SetActive(false);
			this.m_WarningKBNav.SetActive(true);
		}
		else if (GameManager.Instance.HasController && (InputManager.ActiveDevice.LeftStickY.Value != 0f || InputManager.ActiveDevice.DPadY.Value != 0f))
		{
			this.m_NavigationInput.SetActive(true);
			this.m_NavicationKB.SetActive(false);
			this.m_WarningControllerNav.SetActive(true);
			this.m_WarningKBNav.SetActive(false);
		}
		if (this.m_ActiveAxisY > -this.m_AxisThreshold && this.m_ActiveAxisY < this.m_AxisThreshold)
		{
			this.m_SelectYTimeNext = 0f;
		}
		if (!PlayerInput.Jump())
		{
			if (PlayerInput.BackOnPressed())
			{
				if (this.m_CurrentMenuItem == TitleScreenController.MenuItem.WARNING)
				{
					this.HideWarningMenu();
					return;
				}
				this.GetBackFromCurrentMenuItem();
			}
			return;
		}
		if (this.m_CurrentMenuItem == TitleScreenController.MenuItem.WARNING)
		{
			this.HideWarningMenu();
			this.NewGame();
			return;
		}
		this.CheckSelectedItem();
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x00073C34 File Offset: 0x00071E34
	private void GetBackFromCurrentMenuItem()
	{
		switch (this.m_CurrentMenuItem)
		{
		case TitleScreenController.MenuItem.BEGIN:
			this.ShowSelectSlotMenu();
			return;
		case TitleScreenController.MenuItem.CHAPTERS:
			this.ShowBeginMenu();
			return;
		case TitleScreenController.MenuItem.SLOT:
			this.ShowMainMenu();
			return;
		default:
			return;
		}
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x00073C74 File Offset: 0x00071E74
	private void CheckSelectedItem()
	{
		switch (this.m_CurrentMenuItem)
		{
		case TitleScreenController.MenuItem.MAIN:
			this.CheckMainMenuItem();
			return;
		case TitleScreenController.MenuItem.BEGIN:
			this.CheckSelectedBeginMenu();
			return;
		case TitleScreenController.MenuItem.CHAPTERS:
			this.CheckSelectedChapter();
			return;
		case TitleScreenController.MenuItem.SLOT:
			this.CheckSelectedSlotItem();
			return;
		default:
			return;
		}
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x00073CBC File Offset: 0x00071EBC
	private void CheckActiveMenuItemButtons()
	{
		if (this.m_ActiveMenuItemButtons != null)
		{
			for (int i = 0; i < this.m_ActiveMenuItemButtons.Count; i++)
			{
				if (i == this.m_SelectedIndex)
				{
					this.m_ActiveMenuItemButtons[i].Button.OnPointerEnter(null);
				}
				else
				{
					this.m_ActiveMenuItemButtons[i].Button.OnPointerExit(null);
				}
			}
		}
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x00073D20 File Offset: 0x00071F20
	private void HideMenus()
	{
		this.HideMainMenu();
		this.HideSelectSlotMenu();
		this.HideBeginMenu();
		this.HideChapterSelectMenu();
		this.HideWarningMenu();
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x00073D40 File Offset: 0x00071F40
	private void ShowMainMenu()
	{
		this.HideMenus();
		this.SetNavigationInput(true, false);
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.MAIN;
		this.m_MainMenu.SetActive(true);
		this.m_ActiveMenuItemButtons = this.m_MainMenuItemButtons;
		this.m_SelectedIndex = 0;
		this.CheckActiveMenuItemButtons();
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x00073D7C File Offset: 0x00071F7C
	private void HideMainMenu()
	{
		this.m_MainMenu.SetActive(false);
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x00073D8C File Offset: 0x00071F8C
	private void CheckMainMenuItem()
	{
		switch (this.m_SelectedIndex)
		{
		case 0:
			this.ShowSelectSlotMenu();
			this.SetNavigationInput(true, true);
			return;
		case 1:
			this.ShowOptionsMenu();
			return;
		case 2:
			GameManager.Instance.Quit();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x00073DD4 File Offset: 0x00071FD4
	private void ShowOptionsMenu()
	{
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.OPTIONS;
		this.m_OptionsMenuController = GameManager.Instance.UIManager.Show<OptionsMenuController>("UI/Menus/OptionsMenuController", "PAUSE", null);
		this.m_OptionsMenuController.OnPlayOutComplete += this.HandleOptionsMenuControllerOnPlayOutComplete;
		this.m_Visuals.gameObject.SetActive(false);
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x00073E30 File Offset: 0x00072030
	private void HandleOptionsMenuControllerOnPlayOutComplete(object sender, EventArgs e)
	{
		this.m_OptionsMenuController.OnPlayOutComplete -= this.HandleOptionsMenuControllerOnPlayOutComplete;
		this.m_OptionsMenuController = null;
		this.m_Visuals.gameObject.SetActive(true);
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.MAIN;
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x00073E68 File Offset: 0x00072068
	private void ShowSelectSlotMenu()
	{
		this.HideMenus();
		this.SetNavigationInput(true, true);
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.SLOT;
		this.m_SelectSlotMenu.SetActive(true);
		this.m_ActiveMenuItemButtons = this.m_SelectSlotMenuItemButtons;
		this.m_SelectedIndex = 0;
		this.CheckActiveMenuItemButtons();
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x00073EA4 File Offset: 0x000720A4
	private void HideSelectSlotMenu()
	{
		this.m_SelectSlotMenu.SetActive(false);
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x00073EB2 File Offset: 0x000720B2
	private void CheckSelectedSlotItem()
	{
		this.SelectSlot(this.m_SelectedIndex);
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x00073EC0 File Offset: 0x000720C0
	private void SelectSlot(int index)
	{
		if (GameManager.Instance.GameData.SaveFiles[index] == null)
		{
			GameManager.Instance.GameData.SaveFiles[index] = new SaveFileData(index);
		}
		GameManager.Instance.GameData.CurrentSaveFile = GameManager.Instance.GameData.SaveFiles[index];
		this.m_SelectedSlot = GameManager.Instance.GameData.CurrentSaveFile;
		this.m_CH1Image.Init(true);
		this.m_CH2Image.Init((this.m_SelectedSlot.CH1Data != null && this.m_SelectedSlot.CH1Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus);
		this.m_CH3Image.Init((this.m_SelectedSlot.CH2Data != null && this.m_SelectedSlot.CH2Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus);
		this.m_CH4Image.Init((this.m_SelectedSlot.CH3Data != null && this.m_SelectedSlot.CH3Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus);
		this.m_CH5Image.Init((this.m_SelectedSlot.CH4Data != null && this.m_SelectedSlot.CH4Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus);
		this.m_ArchivesImage.Init(this.m_SelectedSlot.IsNewGamePlus);
		if (this.m_SelectedSlot.PlayTime <= 0.001f)
		{
			this.m_ContinueBtn.gameObject.SetActive(false);
			if (this.m_BeginMenuItemButtons.Contains(this.m_ContinueBtn))
			{
				this.m_BeginMenuItemButtons.Remove(this.m_ContinueBtn);
			}
		}
		else
		{
			this.m_ContinueBtn.gameObject.SetActive(true);
			if (!this.m_BeginMenuItemButtons.Contains(this.m_ContinueBtn))
			{
				this.m_BeginMenuItemButtons.Insert(0, this.m_ContinueBtn);
			}
		}
		this.ShowBeginMenu();
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x000740B4 File Offset: 0x000722B4
	private void ShowBeginMenu()
	{
		this.HideMenus();
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.BEGIN;
		this.m_BeginMenu.SetActive(true);
		this.m_ActiveMenuItemButtons = this.m_BeginMenuItemButtons;
		this.m_SelectedIndex = 0;
		this.CheckActiveMenuItemButtons();
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x000740E8 File Offset: 0x000722E8
	private void HideBeginMenu()
	{
		this.m_BeginMenu.SetActive(false);
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x000740F8 File Offset: 0x000722F8
	private void CheckSelectedBeginMenu()
	{
		bool flag = this.m_SelectedSlot.PlayTime > 0.001f;
		switch (this.m_SelectedIndex)
		{
		case 0:
			if (flag)
			{
				this.Continue();
				return;
			}
			this.NewGame();
			return;
		case 1:
			if (flag)
			{
				this.ShowWarningMenu();
				return;
			}
			this.ShowChapterSelectMenu();
			return;
		case 2:
			this.ShowChapterSelectMenu();
			return;
		default:
			return;
		}
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x0007415C File Offset: 0x0007235C
	private void Continue()
	{
		switch (this.m_SelectedSlot.CurrentChapter)
		{
		case 1:
			this.LaunchChapter("CH1");
			return;
		case 2:
			this.LaunchChapter("CH2");
			return;
		case 3:
			this.LaunchChapter("CH3");
			return;
		case 4:
			this.LaunchChapter("CH4");
			return;
		case 5:
			this.LaunchChapter("CH5");
			return;
		default:
			return;
		}
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x000741D0 File Offset: 0x000723D0
	private void NewGame()
	{
		int id = this.m_SelectedSlot.ID;
		this.m_SelectedSlot = new SaveFileData(id);
		this.m_SelectedSlot.CH1Data = new CH1DataVO();
		GameManager.Instance.GameData.CurrentSaveFile = this.m_SelectedSlot;
		GameManager.Instance.GameDataManager.Save(true, false);
		this.StartNewGame();
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x00074231 File Offset: 0x00072431
	private void StartNewGame()
	{
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.LAUNCHING;
		this.m_BlackOutImage.DOFade(1f, 0.5f).OnComplete(delegate
		{
			GameManager.Instance.UIManager.Show<CH1IntroModalController>("UI/Modals/CH1IntroModalController", "MODAL", this).OnPlayOutComplete += this.HandleStartNewGameOnPlayOutComplete;
		});
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x00074261 File Offset: 0x00072461
	private void HandleStartNewGameOnPlayOutComplete(object sender, EventArgs e)
	{
		(sender as CH1IntroModalController).OnPlayOutComplete += this.HandleStartNewGameOnPlayOutComplete;
		this.LaunchChapter("CH1");
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x00074285 File Offset: 0x00072485
	private void ShowWarningMenu()
	{
		this.m_PreviousMenuItem = this.m_CurrentMenuItem;
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.WARNING;
		this.m_WarningMenu.SetActive(true);
		this.m_ActiveMenuItemButtons = this.m_WarningMenuItemButtons;
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x000742B4 File Offset: 0x000724B4
	private void HideWarningMenu()
	{
		this.m_CurrentMenuItem = this.m_PreviousMenuItem;
		this.m_WarningMenu.SetActive(false);
		this.m_WarningNoBtn.Deselect();
		this.m_WarningYesBtn.Deselect();
		this.m_ActiveMenuItemButtons = this.m_BeginMenuItemButtons;
		this.CheckActiveMenuItemButtons();
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x00074304 File Offset: 0x00072504
	private void ShowChapterSelectMenu()
	{
		this.HideMenus();
		string text = "MENU/CHAPTER_COPY";
		if (LocalizationManager.TryGetTranslation("MENU/CHAPTER_COPY", out text, true, 0, true, true, null, null))
		{
			this.m_ChapterLbl.GetComponent<TextMeshProUGUI>().text = text.ToUpper();
		}
		this.UpdateChapterDetails("MENU/CH1", "MENU/CH1_TITLE");
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.CHAPTERS;
		this.m_ChapterSelectMenu.SetActive(true);
		this.m_SelectedChapter = 0;
		this.DisableAllChapterImages();
		this.m_CH1Image.gameObject.SetActive(true);
		this.m_CircleBtn.Button.interactable = true;
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x00074399 File Offset: 0x00072599
	private void HideChapterSelectMenu()
	{
		this.m_ChapterSelectMenu.SetActive(false);
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x000743A8 File Offset: 0x000725A8
	private void CheckChapterSelected()
	{
		this.DisableAllChapterImages();
		switch (this.m_SelectedChapter)
		{
		case 0:
			this.m_CH1Image.gameObject.SetActive(true);
			this.UpdateChapterDetails("MENU/CH1", "MENU/CH1_TITLE");
			return;
		case 1:
			this.m_CH2Image.gameObject.SetActive(true);
			this.UpdateChapterDetails("MENU/CH2", "MENU/CH2_TITLE");
			return;
		case 2:
			this.m_CH3Image.gameObject.SetActive(true);
			this.UpdateChapterDetails("MENU/CH3", "MENU/CH3_TITLE");
			return;
		case 3:
			this.m_CH4Image.gameObject.SetActive(true);
			this.UpdateChapterDetails("MENU/CH4", "MENU/CH4_TITLE");
			return;
		case 4:
			this.m_CH5Image.gameObject.SetActive(true);
			this.UpdateChapterDetails("MENU/CH5", "MENU/CH5_TITLE");
			return;
		case 5:
			this.m_ArchivesImage.gameObject.SetActive(true);
			this.m_ChapterNumberLbl.GetComponent<TextMeshProUGUI>().text = "?";
			this.m_ChapterTitleLbl.GetComponent<TextMeshProUGUI>().text = "ARCHIVES";
			this.UpdateChapterDetails("?", "MENU/MENU_ARCHIVES");
			return;
		default:
			return;
		}
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x000744D8 File Offset: 0x000726D8
	private void UpdateChapterDetails(string number, string title)
	{
		string text = number;
		if (LocalizationManager.TryGetTranslation(number, out text, true, 0, true, true, null, null))
		{
			this.m_ChapterNumberLbl.GetComponent<TextMeshProUGUI>().text = text.ToUpper();
		}
		string text2 = title;
		if (LocalizationManager.TryGetTranslation(title, out text2, true, 0, true, true, null, null))
		{
			this.m_ChapterTitleLbl.GetComponent<TextMeshProUGUI>().text = text2.ToUpper();
		}
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x00074538 File Offset: 0x00072738
	private void CheckSelectedChapter()
	{
		switch (this.m_SelectedChapter)
		{
		case 0:
			this.ResetChapterSelectDate();
			this.StartNewGame();
			return;
		case 1:
			if ((this.m_SelectedSlot.CH1Data != null && this.m_SelectedSlot.CH1Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus)
			{
				this.ResetChapterSelectDate();
				this.LaunchChapter("CH2");
				return;
			}
			break;
		case 2:
			if ((this.m_SelectedSlot.CH2Data != null && this.m_SelectedSlot.CH2Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus)
			{
				this.ResetChapterSelectDate();
				this.LaunchChapter("CH3");
				return;
			}
			break;
		case 3:
			if ((this.m_SelectedSlot.CH3Data != null && this.m_SelectedSlot.CH3Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus)
			{
				this.ResetChapterSelectDate();
				this.LaunchChapter("CH4");
				return;
			}
			break;
		case 4:
			if ((this.m_SelectedSlot.CH4Data != null && this.m_SelectedSlot.CH4Data.IsChapterComplete) || this.m_SelectedSlot.IsNewGamePlus)
			{
				this.ResetChapterSelectDate();
				this.LaunchChapter("CH5");
				return;
			}
			break;
		case 5:
			if (this.m_SelectedSlot.IsNewGamePlus)
			{
				this.ResetChapterSelectDate();
				this.LaunchChapter("Archives");
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x00074694 File Offset: 0x00072894
	private void ResetChapterSelectDate()
	{
		bool isNewGamePlus = this.m_SelectedSlot.IsNewGamePlus;
		GameManager.Instance.GameData.NoSaveFile = new SaveFileData(-1);
		this.m_SelectedSlot = GameManager.Instance.GameData.NoSaveFile;
		this.m_SelectedSlot.IsNewGamePlus = isNewGamePlus;
		this.m_SelectedSlot.HasDied = false;
		this.m_SelectedSlot.PlayTime = 0f;
		this.m_SelectedSlot.CH1Data = new CH1DataVO();
		this.m_SelectedSlot.CH2Data = new CH2DataVO();
		this.m_SelectedSlot.CH3Data = new CH3DataVO();
		this.m_SelectedSlot.CH4Data = new CH4DataVO();
		this.m_SelectedSlot.CH5Data = new CH5DataVO();
		GameManager.Instance.GameDataManager.Save(true, false);
		GameManager.Instance.GameData.CurrentSaveFile = this.m_SelectedSlot;
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x00074778 File Offset: 0x00072978
	private void LaunchChapter(string chapterName)
	{
		this.m_CurrentMenuItem = TitleScreenController.MenuItem.LAUNCHING;
		this.m_BlackOutImage.DOFade(1f, 0.49f);
		this.TitleMusicAudioObject.AudioSource.DOFade(0f, 0.5f).OnComplete(delegate
		{
			this.TitleMusicAudioObject.Clear();
			this.TitleMusicAudioObject = null;
			GameManager.Instance.AudioManager.ListenerSetActive(false);
			GameManager.Instance.LoadScene(new GenericLoaderDataVO(chapterName));
			this.Kill();
		});
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x000747E2 File Offset: 0x000729E2
	private void ShowURL(string url)
	{
		if (GameManager.Instance.SteamManager != null && SteamUser.BLoggedOn())
		{
			SteamFriends.ActivateGameOverlayToWebPage(url);
			return;
		}
		Application.OpenURL(url);
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x0007480C File Offset: 0x00072A0C
	private void HandleMenuItemOnSelected(object sender, EventArgs e)
	{
		for (int i = 0; i < this.m_ActiveMenuItemButtons.Count; i++)
		{
			MenuItemButton menuItemButton = this.m_ActiveMenuItemButtons[i];
			if (menuItemButton.gameObject.activeSelf)
			{
				if (menuItemButton.Equals(sender))
				{
					this.m_SelectedIndex = i;
				}
				else
				{
					menuItemButton.Deselect();
				}
			}
		}
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x00074864 File Offset: 0x00072A64
	protected override void OnDisposed()
	{
		this.m_LightFlickerImage.DOKill(false);
		this.m_WhooshClip = null;
		this.m_SketchesMusicClip = null;
		if (this.TitleMusicAudioObject != null)
		{
			this.TitleMusicAudioObject.Clear();
			this.TitleMusicAudioObject = null;
		}
		if (this.m_ActiveMenuItemButtons != null)
		{
			for (int i = 0; i < this.m_ActiveMenuItemButtons.Count; i++)
			{
				this.m_ActiveMenuItemButtons[i].OnSelected -= this.HandleMenuItemOnSelected;
			}
			this.m_ActiveMenuItemButtons.Clear();
			this.m_ActiveMenuItemButtons = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040013BD RID: 5053
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x040013BE RID: 5054
	[Header("Navigation")]
	[SerializeField]
	private GameObject m_NavigationInput;

	// Token: 0x040013BF RID: 5055
	[SerializeField]
	private MenuItemNavInput m_SelectNav;

	// Token: 0x040013C0 RID: 5056
	[SerializeField]
	private MenuItemNavInput m_BackNav;

	// Token: 0x040013C1 RID: 5057
	[SerializeField]
	private GameObject m_NavicationKB;

	// Token: 0x040013C2 RID: 5058
	[SerializeField]
	private BaseUIButton m_KBBackBtn;

	// Token: 0x040013C3 RID: 5059
	[Header("TextMeshProUGUI")]
	[SerializeField]
	private TextMeshProUGUI m_VersionLabel;

	// Token: 0x040013C4 RID: 5060
	[Header("< Images >")]
	[SerializeField]
	private Image m_BlackOutImage;

	// Token: 0x040013C5 RID: 5061
	[SerializeField]
	private Image m_LightFlickerImage;

	// Token: 0x040013C6 RID: 5062
	[SerializeField]
	private Image m_FullFlickerImage;

	// Token: 0x040013C7 RID: 5063
	[Header("[MAIN MENU]")]
	[SerializeField]
	private GameObject m_MainMenu;

	// Token: 0x040013C8 RID: 5064
	[SerializeField]
	private MenuItemButton m_BeginBtn;

	// Token: 0x040013C9 RID: 5065
	[SerializeField]
	private MenuItemButton m_OptionsBtn;

	// Token: 0x040013CA RID: 5066
	[SerializeField]
	private MenuItemButton m_QuitBtn;

	// Token: 0x040013CB RID: 5067
	[Header("[BEGIN MENU]")]
	[SerializeField]
	private GameObject m_BeginMenu;

	// Token: 0x040013CC RID: 5068
	[SerializeField]
	private MenuItemButton m_ContinueBtn;

	// Token: 0x040013CD RID: 5069
	[SerializeField]
	private MenuItemButton m_ChaptersBtn;

	// Token: 0x040013CE RID: 5070
	[SerializeField]
	private MenuItemButton m_LoadGameBtn;

	// Token: 0x040013CF RID: 5071
	[Header("[SLOT MENU]")]
	[SerializeField]
	private GameObject m_SelectSlotMenu;

	// Token: 0x040013D0 RID: 5072
	[SerializeField]
	private MenuItemButton m_Slot01Btn;

	// Token: 0x040013D1 RID: 5073
	[SerializeField]
	private MenuItemButton m_Slot02Btn;

	// Token: 0x040013D2 RID: 5074
	[SerializeField]
	private MenuItemButton m_Slot03Btn;

	// Token: 0x040013D3 RID: 5075
	[SerializeField]
	private TextMeshProUGUI m_Slot01Label;

	// Token: 0x040013D4 RID: 5076
	[SerializeField]
	private TextMeshProUGUI m_Slot02Label;

	// Token: 0x040013D5 RID: 5077
	[SerializeField]
	private TextMeshProUGUI m_Slot03Label;

	// Token: 0x040013D6 RID: 5078
	[Header("[ARE YOU SURE]")]
	[SerializeField]
	private GameObject m_WarningMenu;

	// Token: 0x040013D7 RID: 5079
	[SerializeField]
	private TextMeshProUGUI m_AreYouSureWarningLbl;

	// Token: 0x040013D8 RID: 5080
	[SerializeField]
	private GameObject m_WarningControllerNav;

	// Token: 0x040013D9 RID: 5081
	[SerializeField]
	private GameObject m_WarningKBNav;

	// Token: 0x040013DA RID: 5082
	[SerializeField]
	private MenuItemButton m_WarningYesBtn;

	// Token: 0x040013DB RID: 5083
	[SerializeField]
	private MenuItemButton m_WarningNoBtn;

	// Token: 0x040013DC RID: 5084
	[Header("CHAPTER SELECT MENU")]
	[SerializeField]
	private GameObject m_ChapterSelectMenu;

	// Token: 0x040013DD RID: 5085
	[SerializeField]
	private Image m_CircleImage;

	// Token: 0x040013DE RID: 5086
	[SerializeField]
	private Image m_CircleImageColor;

	// Token: 0x040013DF RID: 5087
	[SerializeField]
	private BaseUIButton m_CircleBtn;

	// Token: 0x040013E0 RID: 5088
	[SerializeField]
	private Localize m_ChapterLbl;

	// Token: 0x040013E1 RID: 5089
	[SerializeField]
	private Localize m_ChapterNumberLbl;

	// Token: 0x040013E2 RID: 5090
	[SerializeField]
	private Localize m_ChapterTitleLbl;

	// Token: 0x040013E3 RID: 5091
	[SerializeField]
	private MenuItemArrows m_ChapterArrows;

	// Token: 0x040013E4 RID: 5092
	[SerializeField]
	private MenuItemChapterImage m_CH1Image;

	// Token: 0x040013E5 RID: 5093
	[SerializeField]
	private MenuItemChapterImage m_CH2Image;

	// Token: 0x040013E6 RID: 5094
	[SerializeField]
	private MenuItemChapterImage m_CH3Image;

	// Token: 0x040013E7 RID: 5095
	[SerializeField]
	private MenuItemChapterImage m_CH4Image;

	// Token: 0x040013E8 RID: 5096
	[SerializeField]
	private MenuItemChapterImage m_CH5Image;

	// Token: 0x040013E9 RID: 5097
	[SerializeField]
	private MenuItemChapterImage m_ArchivesImage;

	// Token: 0x040013EA RID: 5098
	[Header("Store")]
	[SerializeField]
	private BaseUIButton m_StoreBtn;

	// Token: 0x040013EB RID: 5099
	private SaveFileData m_SelectedSlot;

	// Token: 0x040013EC RID: 5100
	private OptionsMenuController m_OptionsMenuController;

	// Token: 0x040013ED RID: 5101
	private TitleScreenController.MenuItem m_CurrentMenuItem;

	// Token: 0x040013EE RID: 5102
	private TitleScreenController.MenuItem m_PreviousMenuItem;

	// Token: 0x040013EF RID: 5103
	private List<MenuItemButton> m_ActiveMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x040013F0 RID: 5104
	private List<MenuItemButton> m_MainMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x040013F1 RID: 5105
	private List<MenuItemButton> m_BeginMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x040013F2 RID: 5106
	private List<MenuItemButton> m_SelectSlotMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x040013F3 RID: 5107
	private List<MenuItemButton> m_WarningMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x040013F4 RID: 5108
	private List<Image> m_BackgroundImages;

	// Token: 0x040013F5 RID: 5109
	private List<Image> m_ForegroundImages;

	// Token: 0x040013F7 RID: 5111
	private AudioClip m_WhooshClip;

	// Token: 0x040013F8 RID: 5112
	private AudioClip m_SketchesMusicClip;

	// Token: 0x040013F9 RID: 5113
	private int m_SelectedChapter;

	// Token: 0x040013FA RID: 5114
	private int m_MaxChapters = 6;

	// Token: 0x040013FB RID: 5115
	private int m_SelectedIndex;

	// Token: 0x040013FC RID: 5116
	private int m_IndexMax = 3;

	// Token: 0x040013FD RID: 5117
	private float m_SelectYTimeNext;

	// Token: 0x040013FE RID: 5118
	private float m_SelectYTimeRate = 0.2f;

	// Token: 0x040013FF RID: 5119
	private float m_SelectXTimeNext;

	// Token: 0x04001400 RID: 5120
	private float m_SelectXTimeRate = 0.2f;

	// Token: 0x04001401 RID: 5121
	private float m_ActiveAxisX;

	// Token: 0x04001402 RID: 5122
	private float m_ActiveAxisY;

	// Token: 0x04001403 RID: 5123
	private float m_AxisThreshold = 0.8f;

	// Token: 0x020005A7 RID: 1447
	private enum MenuItem
	{
		// Token: 0x04002288 RID: 8840
		MAIN,
		// Token: 0x04002289 RID: 8841
		BEGIN,
		// Token: 0x0400228A RID: 8842
		CHAPTERS,
		// Token: 0x0400228B RID: 8843
		SLOT,
		// Token: 0x0400228C RID: 8844
		OPTIONS,
		// Token: 0x0400228D RID: 8845
		WARNING,
		// Token: 0x0400228E RID: 8846
		LAUNCHING
	}
}
