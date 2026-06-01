using System;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using InControl;
using TMG.Controls;
using TMG.UI;
using TMG.UI.Controls;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E6 RID: 486
public class OptionsMenuController : BaseUIController
{
	// Token: 0x060014A4 RID: 5284 RVA: 0x00070190 File Offset: 0x0006E390
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_OptionControls = new OptionsControls();
		this.m_OptionControls.Initialize();
		this.m_Visuals.localScale = AspectRatioUtil.GetFullScale();
		this.m_BlackOutImage.color = new Color(0f, 0f, 0f, 1f);
		this.m_FullFlickerImage.color = new Color(0f, 0f, 0f, 0f);
		this.m_LightFlickerImage.color = new Color(1f, 1f, 1f, 0f);
		this.GenerateOptionsMenu();
		this.GenerateSettingsMenu();
		this.GenerateAdvancedMenu();
		this.m_ActiveMenuItemButtons = this.m_OptionsMenuItemButtons;
		this.m_MenuItemOptionPrefab.gameObject.SetActive(false);
		this.m_MenuItemCategoryPrefab.gameObject.SetActive(false);
		this.m_MenuItemEmptyPrefab.gameObject.SetActive(false);
		this.ShowOptionsMenu();
		this.CheckForController();
		this.CheckInitialInput();
		this.m_SelectNav.Init(NavInputDataVO.Create("A", "MENU/CONTROL_SELECT"));
		this.m_BackNav.Init(NavInputDataVO.Create("B", "MENU/CONTROL_BACK"));
		if (GameManager.Instance.HasController)
		{
			this.m_SettingsBtn.Button.OnPointerEnter(null);
			this.m_AdvancedBtn.Button.OnPointerExit(null);
		}
		InputManager.OnDeviceAttached += this.HandleInputManagerOnDeviceAttached;
		InputManager.OnDeviceDetached += this.HandleInputManagerOnDeviceDetached;
		this.m_KBBackBtn.OnClick += this.HandleKBBackBtnOnClick;
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x00070334 File Offset: 0x0006E534
	public override void PlayIn()
	{
		this.m_LightFlickerImage.DOFade(0.075f, 0.2f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo)
			.SetUpdate(UpdateType.Normal);
		this.m_FullFlickerImage.DOFade(0.05f, 0.1f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo)
			.SetUpdate(UpdateType.Normal);
		this.m_BlackOutImage.DOFade(0f, 0.25f).SetUpdate(UpdateType.Normal).OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x000703C1 File Offset: 0x0006E5C1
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

	// Token: 0x060014A7 RID: 5287 RVA: 0x000703E8 File Offset: 0x0006E5E8
	private void GenerateOptionsMenu()
	{
		this.GetButtonData(ref this.m_SettingsBtn, ref this.m_OptionsMenuItemButtons, "MENU/MENU_SETTINGS", new Action(this.CheckSelectedItem));
		this.GetButtonData(ref this.m_AdvancedBtn, ref this.m_OptionsMenuItemButtons, "MENU/MENU_ADVANCED", new Action(this.CheckSelectedItem));
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x0007043C File Offset: 0x0006E63C
	private void GenerateAdvancedMenu()
	{
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_FULLSCREEN", GameManager.Instance.PlayerSettings.Fullscreen ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_RESOLUTION", this.m_OptionControls.HandleResolutionValeChange(GameManager.Instance.PlayerSettings.CurrentResolution), false);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVNACED_QUALITY", this.GetQuality(), true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_AA", GameManager.Instance.PlayerSettings.AA ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_VSYNC", GameManager.Instance.PlayerSettings.VSync ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_DOF", GameManager.Instance.PlayerSettings.DoF ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_BLOOM", GameManager.Instance.PlayerSettings.Bloom ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_AO", GameManager.Instance.PlayerSettings.AmbientOcclusion ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_MOTION_BLUR", GameManager.Instance.PlayerSettings.MotionBlur ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_AdvancedMenuOptions, this.m_AdvancedMenuParent, "MENU/ADVANCED_FILM_GRAIN", GameManager.Instance.PlayerSettings.Grain ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x00070644 File Offset: 0x0006E844
	private string GetQuality()
	{
		if (GameManager.Instance.PlayerSettings.currentQuality == 0)
		{
			return "MENU/QUALITY_VERY_LOW";
		}
		if (GameManager.Instance.PlayerSettings.currentQuality == 1)
		{
			return "MENU/QUALITY_LOW";
		}
		if (GameManager.Instance.PlayerSettings.currentQuality == 2)
		{
			return "MENU/QUALITY_MEDIUM";
		}
		int currentQuality = GameManager.Instance.PlayerSettings.currentQuality;
		return "MENU/QUALITY_HIGH";
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x000706B0 File Offset: 0x0006E8B0
	private void GenerateSettingsMenu()
	{
		this.GenerateCategory(this.m_SettingsMenuParent, "Audio");
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_MASTER", this.GetNumberValue(GameManager.Instance.PlayerSettings.Volume), false);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_MUSIC", this.GetNumberValue(GameManager.Instance.PlayerSettings.MusicVolume), false);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_SFX", this.GetNumberValue(GameManager.Instance.PlayerSettings.SFXVolume), false);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_DIA", this.GetNumberValue(GameManager.Instance.PlayerSettings.DialogueVolume), false);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_SUBTITLES", GameManager.Instance.PlayerSettings.Subtitles ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_LANGUAGE", this.GetLanguageValue(GameManager.Instance.PlayerSettings.Language).ToUpper(), true);
		this.CreateEmpty(this.m_SettingsMenuParent);
		this.GenerateCategory(this.m_SettingsMenuParent, "Controls");
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_SENSITIVITY", this.GetNumberValue(GameManager.Instance.PlayerSettings.Sensitivity), false);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_INVERTED", GameManager.Instance.PlayerSettings.Inverted ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "Toggle Run", GameManager.Instance.PlayerSettings.ToggleRun ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_TIPS", GameManager.Instance.PlayerSettings.Tips ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateEmpty(this.m_SettingsMenuParent);
		this.GenerateCategory(this.m_SettingsMenuParent, "GRAPHICS");
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_BRIGHTNESS", this.GetNumberValue(GameManager.Instance.PlayerSettings.Brightness), false);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_CAMERA", GameManager.Instance.PlayerSettings.ViewBobbing ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
		this.CreateOption(ref this.m_SettingsMenuOptions, this.m_SettingsMenuParent, "MENU/SETTINGS_CROSSHAIR", GameManager.Instance.PlayerSettings.Crosshair ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", true);
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x00070988 File Offset: 0x0006EB88
	private string GetNumberValue(float value)
	{
		return (value * 100f).ToString("N0");
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x000709A9 File Offset: 0x0006EBA9
	private string GetLanguageValue(string language)
	{
		return LocalizationManager.GetLanguageFromCode(language, true);
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x000709B2 File Offset: 0x0006EBB2
	private void CreateEmpty(Transform parent)
	{
		Object.Instantiate<MenuItemEmpty>(this.m_MenuItemEmptyPrefab).SetParentAndAlignWithScale(parent);
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x000709C5 File Offset: 0x0006EBC5
	private void GenerateCategory(Transform parent, string label)
	{
		Object.Instantiate<MenuItemCategory>(this.m_MenuItemCategoryPrefab).Init(parent, label);
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000709DC File Offset: 0x0006EBDC
	private void CreateOption(ref List<MenuItemOption> optionsList, Transform parent, string label, string status, bool hasTranslation = true)
	{
		MenuItemOption menuItemOption = Object.Instantiate<MenuItemOption>(this.m_MenuItemOptionPrefab);
		menuItemOption.OnLeft += this.HandleOptionOnLeft;
		menuItemOption.OnRight += this.HandleOptionOnRight;
		menuItemOption.Init(parent, label, status, hasTranslation);
		optionsList.Add(menuItemOption);
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x00070A30 File Offset: 0x0006EC30
	private void HandleOptionOnLeft(object sender, EventArgs e)
	{
		MenuItemOption menuItemOption = sender as MenuItemOption;
		if (menuItemOption)
		{
			this.CheckOptionsDirection(menuItemOption, false);
		}
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00070A54 File Offset: 0x0006EC54
	private void HandleOptionOnRight(object sender, EventArgs e)
	{
		MenuItemOption menuItemOption = sender as MenuItemOption;
		if (menuItemOption)
		{
			this.CheckOptionsDirection(menuItemOption, true);
		}
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00070A78 File Offset: 0x0006EC78
	private void CheckOptionsDirection(MenuItemOption option, bool isRight)
	{
		if (this.m_SettingsMenuOptions.Contains(option))
		{
			this.m_SelectedIndex = this.m_SettingsMenuOptions.IndexOf(option);
			this.CheckSettingsMenuItem(isRight);
			return;
		}
		if (this.m_AdvancedMenuOptions.Contains(option))
		{
			this.m_SelectedIndex = this.m_AdvancedMenuOptions.IndexOf(option);
			this.CheckAdvancedMenuItem(isRight);
		}
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00070AD4 File Offset: 0x0006ECD4
	private void Update()
	{
		if (!GameManager.Instance.HasController)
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
		if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.SETTINGS || this.m_CurrentMenuItem == OptionsMenuController.MenuItem.ADVANCED)
		{
			if (InputUtil.GetInputX(out this.m_ActiveAxisX) && Time.unscaledTime > this.m_SelectXTimeNext)
			{
				this.m_SelectXTimeNext = Time.unscaledTime + this.m_SelectXTimeRate;
				if (this.m_ActiveAxisX > this.m_AxisThreshold)
				{
					if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.SETTINGS)
					{
						this.CheckSettingsMenuItem(true);
					}
					else if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.ADVANCED)
					{
						this.CheckAdvancedMenuItem(true);
					}
				}
				else if (this.m_ActiveAxisX < -this.m_AxisThreshold)
				{
					if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.SETTINGS)
					{
						this.CheckSettingsMenuItem(false);
					}
					else if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.ADVANCED)
					{
						this.CheckAdvancedMenuItem(false);
					}
				}
				if (this.m_ActiveAxisX > -this.m_AxisThreshold && this.m_ActiveAxisX < this.m_AxisThreshold)
				{
					this.m_SelectXTimeNext = 0f;
				}
			}
		}
		else if (PlayerInput.Jump())
		{
			this.CheckSelectedItem();
		}
		if (Input.GetAxis("Mouse Y") != 0f)
		{
			this.m_NavigationInput.SetActive(false);
			this.m_NavicationKB.SetActive(true);
		}
		else if (GameManager.Instance.HasController && (InputManager.ActiveDevice.LeftStickY.Value != 0f || InputManager.ActiveDevice.DPadY.Value != 0f))
		{
			this.m_NavigationInput.SetActive(true);
			this.m_NavicationKB.SetActive(false);
		}
		if (this.m_ActiveAxisY > -this.m_AxisThreshold && this.m_ActiveAxisY < this.m_AxisThreshold)
		{
			this.m_SelectYTimeNext = 0f;
		}
		if (PlayerInput.BackOnPressed())
		{
			this.GetBackFromCurrentMenuItem();
		}
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x00070D20 File Offset: 0x0006EF20
	private void DisableAllMenus()
	{
		this.m_OptionsMenu.SetActive(false);
		this.m_SettingsMenu.SetActive(false);
		this.m_AdvancedMenu.SetActive(false);
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00070D46 File Offset: 0x0006EF46
	private void ShowOptionsMenu()
	{
		this.DisableAllMenus();
		this.m_OptionsMenu.SetActive(true);
		this.SetNavigationInput(true, true);
		this.m_CurrentMenuItem = OptionsMenuController.MenuItem.OPTIONS;
		this.m_SelectedIndex = 0;
		this.m_IndexMax = 2;
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x00070D77 File Offset: 0x0006EF77
	private void ShowSettingsMenu()
	{
		this.DisableAllMenus();
		this.m_SettingsMenu.SetActive(true);
		this.SetNavigationInput(true, true);
		this.m_CurrentMenuItem = OptionsMenuController.MenuItem.SETTINGS;
		this.m_SelectedIndex = 0;
		this.m_IndexMax = this.m_SettingsMenuOptions.Count;
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00070DB2 File Offset: 0x0006EFB2
	private void ShowAdvancedMenu()
	{
		this.DisableAllMenus();
		this.m_AdvancedMenu.SetActive(true);
		this.SetNavigationInput(true, true);
		this.m_CurrentMenuItem = OptionsMenuController.MenuItem.ADVANCED;
		this.m_SelectedIndex = 0;
		this.m_IndexMax = this.m_AdvancedMenuOptions.Count;
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00070DED File Offset: 0x0006EFED
	private void HandleKBBackBtnOnClick(object sender, EventArgs e)
	{
		this.GetBackFromCurrentMenuItem();
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00070DF8 File Offset: 0x0006EFF8
	private void GetBackFromCurrentMenuItem()
	{
		OptionsMenuController.MenuItem currentMenuItem = this.m_CurrentMenuItem;
		if (currentMenuItem == OptionsMenuController.MenuItem.OPTIONS)
		{
			base.Kill();
			return;
		}
		if (currentMenuItem - OptionsMenuController.MenuItem.SETTINGS > 2)
		{
			return;
		}
		this.ShowOptionsMenu();
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00070E23 File Offset: 0x0006F023
	private void HandleInputManagerOnDeviceAttached(InputDevice obj)
	{
		this.CheckForController();
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00070E2C File Offset: 0x0006F02C
	private void HandleInputManagerOnDeviceDetached(InputDevice obj)
	{
		this.CheckForController();
		for (int i = 0; i < this.m_ActiveMenuItemButtons.Count; i++)
		{
			this.m_ActiveMenuItemButtons[i].Button.OnPointerExit(null);
		}
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00070E6C File Offset: 0x0006F06C
	private void CheckForController()
	{
		this.m_NavigationInput.SetActive(GameManager.Instance.HasController);
		this.m_NavicationKB.SetActive(!GameManager.Instance.HasController);
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x00070E9B File Offset: 0x0006F09B
	public void SetNavigationInput(bool hasSelect, bool hasBack)
	{
		this.m_SelectNav.gameObject.SetActive(hasSelect);
		this.m_BackNav.gameObject.SetActive(hasBack);
		this.m_KBBackBtn.gameObject.SetActive(hasBack);
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x00070ED0 File Offset: 0x0006F0D0
	private void CheckSelectedItem()
	{
		if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.OPTIONS)
		{
			this.CheckOptionsMenuItem();
		}
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00070EE0 File Offset: 0x0006F0E0
	private void CheckOptionsMenuItem()
	{
		int selectedIndex = this.m_SelectedIndex;
		if (selectedIndex == 0)
		{
			this.ShowSettingsMenu();
			return;
		}
		if (selectedIndex != 1)
		{
			return;
		}
		this.ShowAdvancedMenu();
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x00070F0C File Offset: 0x0006F10C
	private void CheckSettingsMenuItem(bool isRight = false)
	{
		float num = (isRight ? 0.05f : (-0.05f));
		switch (this.m_SelectedIndex)
		{
		case 0:
			this.m_SettingsMenuOptions[0].UpdateValue(this.m_OptionControls.HandleMasterVolumeValueChange(num), false);
			return;
		case 1:
			this.m_SettingsMenuOptions[1].UpdateValue(this.m_OptionControls.HandleMusicVolumeValueChange(num), false);
			return;
		case 2:
			this.m_SettingsMenuOptions[2].UpdateValue(this.m_OptionControls.HandleSFXVolumeValueChange(num), false);
			return;
		case 3:
			this.m_SettingsMenuOptions[3].UpdateValue(this.m_OptionControls.HandleDialogueVolumeValueChange(num), false);
			return;
		case 4:
			this.m_OptionControls.HandleSubtitleValueChange();
			this.m_SettingsMenuOptions[4].UpdateValue(GameManager.Instance.PlayerSettings.Subtitles ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 5:
			this.m_SettingsMenuOptions[5].UpdateValue(this.m_OptionControls.HandleLanguageValueChange(isRight), true);
			return;
		case 6:
			this.m_SettingsMenuOptions[6].UpdateValue(this.m_OptionControls.HandleSensitivityValueChange(num), false);
			return;
		case 7:
			this.m_OptionControls.HandleInvertedValueChange();
			this.m_SettingsMenuOptions[7].UpdateValue(GameManager.Instance.PlayerSettings.Inverted ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 8:
			this.m_OptionControls.HandleToggleRunValueChange();
			this.m_SettingsMenuOptions[8].UpdateValue(GameManager.Instance.PlayerSettings.ToggleRun ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 9:
			this.m_OptionControls.HandleTipsValueChange();
			this.m_SettingsMenuOptions[9].UpdateValue(GameManager.Instance.PlayerSettings.Tips ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 10:
			this.m_SettingsMenuOptions[10].UpdateValue(this.m_OptionControls.HandleBrightnessValueChange(num), false);
			return;
		case 11:
			this.m_OptionControls.HandleViewBobbingValueChange();
			this.m_SettingsMenuOptions[11].UpdateValue(GameManager.Instance.PlayerSettings.ViewBobbing ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 12:
			this.m_OptionControls.HandleCrosshairValueChange();
			this.m_SettingsMenuOptions[12].UpdateValue(GameManager.Instance.PlayerSettings.Crosshair ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		default:
			return;
		}
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x000711AC File Offset: 0x0006F3AC
	private void CheckAdvancedMenuItem(bool isRight)
	{
		int num = (isRight ? 1 : (-1));
		switch (this.m_SelectedIndex)
		{
		case 0:
			this.m_OptionControls.HandleFullscreenValueChange();
			this.m_AdvancedMenuOptions[0].UpdateValue(GameManager.Instance.PlayerSettings.Fullscreen ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 1:
		{
			int num2 = GameManager.Instance.PlayerSettings.CurrentResolution + num;
			if (num2 < 0)
			{
				num2 = GameManager.Instance.PlayerSettings.Resolutions.Count - 1;
			}
			else if (num2 >= GameManager.Instance.PlayerSettings.Resolutions.Count)
			{
				num2 = 0;
			}
			this.m_AdvancedMenuOptions[1].UpdateValue(this.m_OptionControls.HandleResolutionValeChange(num2), false);
			return;
		}
		case 2:
		{
			int num3 = GameManager.Instance.PlayerSettings.currentQuality + num;
			if (num3 < 0)
			{
				num3 = 3;
			}
			else if (num3 > 3)
			{
				num3 = 0;
			}
			this.m_AdvancedMenuOptions[2].UpdateValue(this.m_OptionControls.UpdateQuality(num3), false);
			return;
		}
		case 3:
			this.m_OptionControls.HandleAAValueChange();
			this.m_AdvancedMenuOptions[3].UpdateValue(GameManager.Instance.PlayerSettings.AA ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 4:
			this.m_OptionControls.HandleVSyncValueChange();
			this.m_AdvancedMenuOptions[4].UpdateValue(GameManager.Instance.PlayerSettings.VSync ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			QualitySettings.vSyncCount = (GameManager.Instance.PlayerSettings.VSync ? 1 : 0);
			if (QualitySettings.vSyncCount == 0)
			{
				Application.targetFrameRate = -1;
				return;
			}
			Application.targetFrameRate = 60;
			return;
		case 5:
			this.m_OptionControls.HandleDOFValueChange();
			this.m_AdvancedMenuOptions[5].UpdateValue(GameManager.Instance.PlayerSettings.DoF ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 6:
			this.m_OptionControls.HandleBloomValueChange();
			this.m_AdvancedMenuOptions[6].UpdateValue(GameManager.Instance.PlayerSettings.Bloom ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 7:
			this.m_OptionControls.HandleAmbientOcclusionValueChange();
			this.m_AdvancedMenuOptions[7].UpdateValue(GameManager.Instance.PlayerSettings.AmbientOcclusion ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 8:
			this.m_OptionControls.HandleMotionBlurValueChange();
			this.m_AdvancedMenuOptions[8].UpdateValue(GameManager.Instance.PlayerSettings.MotionBlur ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		case 9:
			this.m_OptionControls.HandleGrainValueChange();
			this.m_AdvancedMenuOptions[9].UpdateValue(GameManager.Instance.PlayerSettings.Grain ? "MENU/SETTINGS_ON" : "MENU/SETTINGS_OFF", false);
			return;
		default:
			return;
		}
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x000714A4 File Offset: 0x0006F6A4
	private void CheckActiveMenuItemButtons()
	{
		if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.SETTINGS)
		{
			for (int i = 0; i < this.m_SettingsMenuOptions.Count; i++)
			{
				if (i == this.m_SelectedIndex)
				{
					this.m_SettingsMenuOptions[i].HandleButtonOnEnter(null, null);
				}
				else
				{
					this.m_SettingsMenuOptions[i].HandleButtonOnExit(null, null);
				}
			}
			return;
		}
		if (this.m_CurrentMenuItem == OptionsMenuController.MenuItem.ADVANCED)
		{
			for (int j = 0; j < this.m_AdvancedMenuOptions.Count; j++)
			{
				if (j == this.m_SelectedIndex)
				{
					this.m_AdvancedMenuOptions[j].HandleButtonOnEnter(null, null);
				}
				else
				{
					this.m_AdvancedMenuOptions[j].HandleButtonOnExit(null, null);
				}
			}
			return;
		}
		if (this.m_ActiveMenuItemButtons != null)
		{
			for (int k = 0; k < this.m_ActiveMenuItemButtons.Count; k++)
			{
				if (k == this.m_SelectedIndex)
				{
					this.m_ActiveMenuItemButtons[k].Button.OnPointerEnter(null);
				}
				else
				{
					this.m_ActiveMenuItemButtons[k].Button.OnPointerExit(null);
				}
			}
		}
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x000715AA File Offset: 0x0006F7AA
	private void GetButtonData(ref MenuItemButton button, ref List<MenuItemButton> buttonList, string title, Action callback)
	{
		button.Init(MenuItemButtonDataVO.Create(title, callback));
		button.OnSelected += this.HandleMenuItemOnSelected;
		buttonList.Add(button);
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x000715D8 File Offset: 0x0006F7D8
	private void HandleMenuItemOnSelected(object sender, EventArgs e)
	{
		for (int i = 0; i < this.m_ActiveMenuItemButtons.Count; i++)
		{
			MenuItemButton menuItemButton = this.m_ActiveMenuItemButtons[i];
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

	// Token: 0x060014C5 RID: 5317 RVA: 0x00071620 File Offset: 0x0006F820
	protected override void OnDisposed()
	{
		this.m_LightFlickerImage.DOKill(false);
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

	// Token: 0x04001347 RID: 4935
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x04001348 RID: 4936
	[Header("Navigation")]
	[SerializeField]
	private GameObject m_NavigationInput;

	// Token: 0x04001349 RID: 4937
	[SerializeField]
	private MenuItemNavInput m_SelectNav;

	// Token: 0x0400134A RID: 4938
	[SerializeField]
	private MenuItemNavInput m_BackNav;

	// Token: 0x0400134B RID: 4939
	[SerializeField]
	private GameObject m_NavicationKB;

	// Token: 0x0400134C RID: 4940
	[SerializeField]
	private BaseUIButton m_KBBackBtn;

	// Token: 0x0400134D RID: 4941
	[Header("< Images >")]
	[SerializeField]
	private Image m_BlackOutImage;

	// Token: 0x0400134E RID: 4942
	[SerializeField]
	private Image m_LightFlickerImage;

	// Token: 0x0400134F RID: 4943
	[SerializeField]
	private Image m_FullFlickerImage;

	// Token: 0x04001350 RID: 4944
	[Header("[BEGIN MENU]")]
	[SerializeField]
	private GameObject m_OptionsMenu;

	// Token: 0x04001351 RID: 4945
	[SerializeField]
	private MenuItemButton m_SettingsBtn;

	// Token: 0x04001352 RID: 4946
	[SerializeField]
	private MenuItemButton m_AdvancedBtn;

	// Token: 0x04001353 RID: 4947
	[Header("[SETTINGS MNEU]")]
	[SerializeField]
	private GameObject m_SettingsMenu;

	// Token: 0x04001354 RID: 4948
	[SerializeField]
	private Transform m_SettingsMenuParent;

	// Token: 0x04001355 RID: 4949
	[Header("[ADVANCED MENU]")]
	[SerializeField]
	private GameObject m_AdvancedMenu;

	// Token: 0x04001356 RID: 4950
	[SerializeField]
	private Transform m_AdvancedMenuParent;

	// Token: 0x04001357 RID: 4951
	[Header("<PREFABS>")]
	[SerializeField]
	private MenuItemOption m_MenuItemOptionPrefab;

	// Token: 0x04001358 RID: 4952
	[SerializeField]
	private MenuItemCategory m_MenuItemCategoryPrefab;

	// Token: 0x04001359 RID: 4953
	[SerializeField]
	private MenuItemEmpty m_MenuItemEmptyPrefab;

	// Token: 0x0400135A RID: 4954
	private OptionsControls m_OptionControls;

	// Token: 0x0400135B RID: 4955
	private OptionsMenuController.MenuItem m_CurrentMenuItem;

	// Token: 0x0400135C RID: 4956
	private List<MenuItemButton> m_ActiveMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x0400135D RID: 4957
	private List<MenuItemButton> m_OptionsMenuItemButtons = new List<MenuItemButton>();

	// Token: 0x0400135E RID: 4958
	private List<MenuItemOption> m_SettingsMenuOptions = new List<MenuItemOption>();

	// Token: 0x0400135F RID: 4959
	private List<MenuItemOption> m_AdvancedMenuOptions = new List<MenuItemOption>();

	// Token: 0x04001360 RID: 4960
	private int m_SelectedIndex;

	// Token: 0x04001361 RID: 4961
	private int m_IndexMax = 2;

	// Token: 0x04001362 RID: 4962
	private float m_SelectYTimeNext;

	// Token: 0x04001363 RID: 4963
	private float m_SelectYTimeRate = 0.15f;

	// Token: 0x04001364 RID: 4964
	private float m_SelectXTimeNext;

	// Token: 0x04001365 RID: 4965
	private float m_SelectXTimeRate = 0.15f;

	// Token: 0x04001366 RID: 4966
	private float m_ActiveAxisX;

	// Token: 0x04001367 RID: 4967
	private float m_ActiveAxisY;

	// Token: 0x04001368 RID: 4968
	private float m_AxisThreshold = 0.8f;

	// Token: 0x020005A2 RID: 1442
	private enum MenuItem
	{
		// Token: 0x04002278 RID: 8824
		OPTIONS,
		// Token: 0x04002279 RID: 8825
		SETTINGS,
		// Token: 0x0400227A RID: 8826
		ADVANCED,
		// Token: 0x0400227B RID: 8827
		EXTRAS
	}
}
