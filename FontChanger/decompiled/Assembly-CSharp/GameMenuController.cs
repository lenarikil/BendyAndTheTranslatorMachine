using System;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using InControl;
using S13Audio;
using TMG.Controls;
using TMG.UI.Controls;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020001E5 RID: 485
public class GameMenuController : AbstractGameMenuController
{
	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06001482 RID: 5250 RVA: 0x0006F5A4 File Offset: 0x0006D7A4
	// (set) Token: 0x06001483 RID: 5251 RVA: 0x0006F5AC File Offset: 0x0006D7AC
	public bool IsQuitting { get; private set; }

	// Token: 0x06001484 RID: 5252 RVA: 0x0006F5B8 File Offset: 0x0006D7B8
	public override void InitController(object _data)
	{
		base.InitController(_data);
		ObjectiveDataVO currentObjective = GameManager.Instance.CurrentObjective;
		if (currentObjective != null)
		{
			this.m_ObjectiveHeaderLbl.text = LocalizationManager.GetTermTranslation("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", true, 0, true, true, null, null);
			this.m_ObjectiveMessageLbl.text = currentObjective.Objective;
			if (string.IsNullOrEmpty(currentObjective.Tip))
			{
				this.m_ObjectiveTipLbl.gameObject.SetActive(false);
				this.m_ObjectiveTipLbl.text = currentObjective.Tip;
			}
			else
			{
				this.m_ObjectiveTipLbl.gameObject.SetActive(true);
				this.m_ObjectiveTipLbl.text = currentObjective.Tip;
			}
			if (currentObjective.Item != null)
			{
				this.m_ItemListContainer.gameObject.SetActive(false);
				this.m_ItemCounterContainer.gameObject.SetActive(true);
				this.m_ItemCountLbl.text = currentObjective.ItemCounter.ToString();
				this.m_ItemCountImage.sprite = currentObjective.Item;
			}
			else if (currentObjective.Items != null && currentObjective.Items.Count > 0)
			{
				this.m_ItemCounterContainer.gameObject.SetActive(false);
				this.m_ItemListContainer.gameObject.SetActive(true);
				for (int i = 0; i < currentObjective.Items.Count; i++)
				{
					Sprite sprite = currentObjective.Items[i];
					Image image = Object.Instantiate<Image>(this.m_ItemListImageCopy);
					image.rectTransform.SetParent(this.m_ItemListContainer);
					image.rectTransform.localPosition = Vector3.zero;
					image.rectTransform.localEulerAngles = Vector3.zero;
					image.rectTransform.localScale = Vector3.one;
					image.sprite = sprite;
					image.color = (currentObjective.Collected[i] ? new Color(1f, 1f, 1f, 1f) : new Color(0.5f, 0.5f, 0.5f, 0.75f));
				}
				this.m_ItemListImageCopy.gameObject.SetActive(false);
			}
			else
			{
				this.m_ItemCounterContainer.gameObject.SetActive(false);
				this.m_ItemListContainer.gameObject.SetActive(false);
			}
		}
		else
		{
			this.m_ItemCounterContainer.gameObject.SetActive(false);
			this.m_ItemListContainer.gameObject.SetActive(false);
		}
		this.m_QuitPromptBlocker.SetActive(false);
		this.m_QuitPrompt.gameObject.SetActive(false);
		this.m_BlackoutCanvas.alpha = 0f;
		this.m_BlackoutCanvas.gameObject.SetActive(false);
		this.SetupMenu();
		this.SetNavigationInput(true, false);
		if (GameManager.Instance.HasController)
		{
			this.m_ResumeBtn.Button.OnPointerEnter(null);
			this.m_OptionsBtn.Button.OnPointerExit(null);
			this.m_QuitBtn.Button.OnPointerExit(null);
		}
		this.CheckForController();
		this.CheckInitialInput();
		InputManager.OnDeviceAttached += this.HandleInputManagerOnDeviceAttached;
		InputManager.OnDeviceDetached += this.HandleInputManagerOnDeviceDetached;
		GameManager.Instance.PauseGame();
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x0006F8E9 File Offset: 0x0006DAE9
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.SetInkLoop(0, 2f);
		this.SetInkLoop(1, 4f);
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x0006F90C File Offset: 0x0006DB0C
	private void SetupMenu()
	{
		this.GetButtonData(ref this.m_ResumeBtn, "MENU/MENU_RESUME", new Action(this.CheckSelection));
		this.GetButtonData(ref this.m_OptionsBtn, "MENU/MENU_OPTIONS", new Action(this.CheckSelection));
		this.GetButtonData(ref this.m_QuitBtn, "MENU/MENU_QUIT", new Action(this.CheckSelection));
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x0006F970 File Offset: 0x0006DB70
	private void GetButtonData(ref MenuItemButton button, string title, Action callback)
	{
		button.Init(MenuItemButtonDataVO.Create(title, callback));
		button.OnSelected += this.HandleMenuItemOnSelected;
		this.m_MenuItemButtons.Add(button);
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x0006F9A0 File Offset: 0x0006DBA0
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

	// Token: 0x06001489 RID: 5257 RVA: 0x0006F9C7 File Offset: 0x0006DBC7
	private void HandleInputManagerOnDeviceAttached(InputDevice obj)
	{
		this.CheckForController();
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x0006F9D0 File Offset: 0x0006DBD0
	private void HandleInputManagerOnDeviceDetached(InputDevice obj)
	{
		this.CheckForController();
		for (int i = 0; i < this.m_MenuItemButtons.Count; i++)
		{
			this.m_MenuItemButtons[i].Button.OnPointerExit(null);
		}
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x0006FA10 File Offset: 0x0006DC10
	private void CheckForController()
	{
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x0006FA12 File Offset: 0x0006DC12
	public void SetNavigationInput(bool hasSelect, bool hasBack)
	{
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x0006FA14 File Offset: 0x0006DC14
	private void HandleMenuItemOnSelected(object sender, EventArgs e)
	{
		for (int i = 0; i < this.m_MenuItemButtons.Count; i++)
		{
			MenuItemButton menuItemButton = this.m_MenuItemButtons[i];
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

	// Token: 0x0600148E RID: 5262 RVA: 0x0006FA5C File Offset: 0x0006DC5C
	private void SetInkLoop(int index, float speed)
	{
		if (index == 0)
		{
			this.LoopInk(index, ref this.m_InkFlow_01, speed);
			return;
		}
		if (index != 1)
		{
			return;
		}
		this.LoopInk(index, ref this.m_InkFlow_02, speed);
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x0006FA84 File Offset: 0x0006DC84
	private void LoopInk(int index, ref List<RectTransform> inkFlows, float speed)
	{
		RectTransform rectTransform = inkFlows[inkFlows.Count - 1];
		rectTransform.anchoredPosition = inkFlows[0].anchoredPosition + new Vector2(0f, 1024f);
		inkFlows.RemoveAt(inkFlows.Count - 1);
		inkFlows.Insert(0, rectTransform);
		if (index == 0)
		{
			this.ResetInkFlowSequence_01();
		}
		else
		{
			this.ResetInkFlowSequence_02();
		}
		Sequence sequence = ((index == 0) ? this.m_InkFlowSequence_01 : this.m_InkFlowSequence_02);
		sequence.SetUpdate(UpdateType.Normal);
		for (int i = 0; i < inkFlows.Count; i++)
		{
			RectTransform rectTransform2 = inkFlows[i];
			sequence.Insert(0f, rectTransform2.DOAnchorPosY(-1024f, speed, false).SetEase(Ease.Linear).SetRelative(true));
		}
		sequence.OnComplete(delegate
		{
			this.SetInkLoop(index, speed);
		});
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x0006FB8C File Offset: 0x0006DD8C
	private void ResetInkFlowSequence_01()
	{
		this.KillInkFlowSequence_01();
		this.m_InkFlowSequence_01 = DOTween.Sequence();
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x0006FB9F File Offset: 0x0006DD9F
	private void KillInkFlowSequence_01()
	{
		if (this.m_InkFlowSequence_01 != null)
		{
			this.m_InkFlowSequence_01.Kill(false);
			this.m_InkFlowSequence_01 = null;
		}
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x0006FBBC File Offset: 0x0006DDBC
	private void ResetInkFlowSequence_02()
	{
		this.KillInkFlowSequence_02();
		this.m_InkFlowSequence_02 = DOTween.Sequence();
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x0006FBCF File Offset: 0x0006DDCF
	private void KillInkFlowSequence_02()
	{
		if (this.m_InkFlowSequence_02 != null)
		{
			this.m_InkFlowSequence_02.Kill(false);
			this.m_InkFlowSequence_02 = null;
		}
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x0006FBEC File Offset: 0x0006DDEC
	private void Update()
	{
		if (!GameManager.Instance.HasController || this.m_CurrentMenu == GameMenuController.PauseMenu.OPTIONS)
		{
			return;
		}
		if (this.m_CurrentMenu == GameMenuController.PauseMenu.QUITTING)
		{
			if (PlayerInput.Jump())
			{
				this.Quit();
			}
			if (PlayerInput.BackOnPressed())
			{
				this.CancelQuit();
			}
			return;
		}
		float num = 0f;
		if (InputUtil.GetInputY(out num))
		{
			if (Time.unscaledTime > this.m_SelectTimeNext)
			{
				this.m_SelectTimeNext = Time.unscaledTime + this.m_SelectTimeRate;
				if (num > 0.3f)
				{
					this.m_SelectedIndex--;
				}
				else if (num < -0.3f)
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
			if (num > -0.01f && num < 0.01f)
			{
				this.m_SelectTimeNext = 0f;
			}
		}
		if (PlayerInput.Jump())
		{
			this.CheckSelection();
		}
		if (PlayerInput.BackOnPressed())
		{
			GameManager.Instance.Unpause();
		}
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x0006FD00 File Offset: 0x0006DF00
	private void CheckActiveMenuItemButtons()
	{
		if (this.m_MenuItemButtons != null)
		{
			for (int i = 0; i < this.m_MenuItemButtons.Count; i++)
			{
				if (i == this.m_SelectedIndex)
				{
					this.m_MenuItemButtons[i].Button.OnPointerEnter(null);
				}
				else
				{
					this.m_MenuItemButtons[i].Button.OnPointerExit(null);
				}
			}
		}
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x0006FD64 File Offset: 0x0006DF64
	private void CheckSelection()
	{
		switch (this.m_SelectedIndex)
		{
		case 0:
			GameManager.Instance.Unpause();
			return;
		case 1:
			this.ShowOptionsMenu();
			return;
		case 2:
			this.ShowQuitPrompt();
			return;
		default:
			return;
		}
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x0006FDA4 File Offset: 0x0006DFA4
	private void ShowOptionsMenu()
	{
		this.m_CurrentMenu = GameMenuController.PauseMenu.OPTIONS;
		this.m_OptionsMenuController = GameManager.Instance.UIManager.Show<OptionsMenuController>("UI/Menus/OptionsMenuController", "PAUSE", null);
		Canvas component = this.m_OptionsMenuController.GetComponent<Canvas>();
		if (component)
		{
			component.sortingOrder++;
		}
		this.m_OptionsMenuController.OnPlayOutComplete += this.HandleOptionsMenuControllerOnPlayOutComplete;
		this.m_Visuals.gameObject.SetActive(false);
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x0006FE22 File Offset: 0x0006E022
	private void HandleOptionsMenuControllerOnPlayOutComplete(object sender, EventArgs e)
	{
		this.m_OptionsMenuController.OnPlayOutComplete -= this.HandleOptionsMenuControllerOnPlayOutComplete;
		this.m_OptionsMenuController = null;
		this.m_Visuals.gameObject.SetActive(true);
		this.m_CurrentMenu = GameMenuController.PauseMenu.PAUSE;
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x0006FE5C File Offset: 0x0006E05C
	private void ShowQuitPrompt()
	{
		S13AudioManager.Instance.InvokeEvent("evt_game_at_quit_prompt", 0f);
		this.m_CurrentMenu = GameMenuController.PauseMenu.QUITTING;
		this.m_QuitPromptBlocker.SetActive(true);
		this.m_QuitPrompt.gameObject.SetActive(true);
		this.m_QuitPrompt.alpha = 0f;
		this.m_QuitPrompt.DOFade(1f, 0.5f).SetUpdate(UpdateType.Normal);
		this.m_QuitPromptRect.localScale = Vector3.one * 0.8f;
		this.m_QuitPromptRect.DOScale(1f, 0.5f).SetUpdate(UpdateType.Normal);
		this.IsQuitting = true;
		this.m_QuitOKBtn.OnClick += this.HandleQuitOKBtnOnClick;
		this.m_QuitCancelBtn.OnClick += this.HandleQuitCancelBtnOnClick;
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x0006FF38 File Offset: 0x0006E138
	private void HandleQuitOKBtnOnClick(object sender, EventArgs e)
	{
		this.m_QuitOKBtn.OnClick -= this.HandleQuitOKBtnOnClick;
		this.m_QuitCancelBtn.OnClick -= this.HandleQuitCancelBtnOnClick;
		this.m_BlackoutCanvas.gameObject.SetActive(true);
		this.m_BlackoutCanvas.DOFade(1f, 1f).SetUpdate(UpdateType.Normal).OnComplete(new TweenCallback(this.Quit));
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x0006FFB4 File Offset: 0x0006E1B4
	private void Quit()
	{
		GameManager.Instance.GameCamera.Camera.enabled = false;
		this.m_BlackoutCanvas.alpha = 1f;
		GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
		GameManager.Instance.UIManager.Camera.enabled = false;
		SceneManager.LoadScene("Reset");
		base.Kill();
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x00070020 File Offset: 0x0006E220
	private void HandleQuitCancelBtnOnClick(object sender, EventArgs e)
	{
		this.m_QuitOKBtn.OnClick -= this.HandleQuitOKBtnOnClick;
		this.m_QuitCancelBtn.OnClick -= this.HandleQuitCancelBtnOnClick;
		this.CancelQuit();
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x00070058 File Offset: 0x0006E258
	private void CancelQuit()
	{
		this.m_CurrentMenu = GameMenuController.PauseMenu.PAUSE;
		this.IsQuitting = false;
		this.m_QuitPrompt.DOFade(0f, 0.4f).SetUpdate(UpdateType.Normal);
		this.m_QuitPromptRect.DOScale(0.7f, 0.5f).SetUpdate(UpdateType.Normal).OnComplete(delegate
		{
			this.m_QuitPromptBlocker.SetActive(false);
			this.m_QuitPrompt.gameObject.SetActive(false);
		});
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x000700BC File Offset: 0x0006E2BC
	public void CloseMenu()
	{
		if (this.IsQuitting)
		{
			return;
		}
		base.Kill();
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x000700CD File Offset: 0x0006E2CD
	public override void PlayOut()
	{
		this.PlayOutComplete();
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x000700D5 File Offset: 0x0006E2D5
	public override void PlayOutComplete()
	{
		if (this.m_OptionsMenuController)
		{
			this.m_OptionsMenuController.Kill();
		}
		GameManager.Instance.Unpause();
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		GameManager.Instance.UnpauseGame();
		base.PlayOutComplete();
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x00070115 File Offset: 0x0006E315
	protected override void OnDisposed()
	{
		this.KillInkFlowSequence_01();
		this.KillInkFlowSequence_02();
		this.m_OptionsMenuController = null;
		if (this.m_MenuItemButtons != null)
		{
			this.m_MenuItemButtons.Clear();
			this.m_MenuItemButtons = null;
		}
		base.OnDisposed();
	}

	// Token: 0x0400132A RID: 4906
	[Header("Canvas")]
	[SerializeField]
	private CanvasGroup m_BlackoutCanvas;

	// Token: 0x0400132B RID: 4907
	[Header("TextMeshPro")]
	[SerializeField]
	private TextMeshProUGUI m_ObjectiveHeaderLbl;

	// Token: 0x0400132C RID: 4908
	[SerializeField]
	private TextMeshProUGUI m_ObjectiveMessageLbl;

	// Token: 0x0400132D RID: 4909
	[SerializeField]
	private TextMeshProUGUI m_ObjectiveTipLbl;

	// Token: 0x0400132E RID: 4910
	[Header("Objectives")]
	[SerializeField]
	private RectTransform m_ItemCounterContainer;

	// Token: 0x0400132F RID: 4911
	[SerializeField]
	private Image m_ItemCountImage;

	// Token: 0x04001330 RID: 4912
	[SerializeField]
	private TextMeshProUGUI m_ItemCountLbl;

	// Token: 0x04001331 RID: 4913
	[SerializeField]
	private RectTransform m_ItemListContainer;

	// Token: 0x04001332 RID: 4914
	[SerializeField]
	private Image m_ItemListImageCopy;

	// Token: 0x04001333 RID: 4915
	[Header("RectTransforms")]
	[SerializeField]
	private List<RectTransform> m_InkFlow_01;

	// Token: 0x04001334 RID: 4916
	[SerializeField]
	private List<RectTransform> m_InkFlow_02;

	// Token: 0x04001335 RID: 4917
	[Header("Pause Buttons")]
	[SerializeField]
	private MenuItemButton m_ResumeBtn;

	// Token: 0x04001336 RID: 4918
	[SerializeField]
	private MenuItemButton m_OptionsBtn;

	// Token: 0x04001337 RID: 4919
	[SerializeField]
	private MenuItemButton m_QuitBtn;

	// Token: 0x04001338 RID: 4920
	[Header("Quit Prompt")]
	[SerializeField]
	private GameObject m_QuitPromptBlocker;

	// Token: 0x04001339 RID: 4921
	[SerializeField]
	private RectTransform m_QuitPromptRect;

	// Token: 0x0400133A RID: 4922
	[SerializeField]
	private CanvasGroup m_QuitPrompt;

	// Token: 0x0400133B RID: 4923
	[SerializeField]
	private BaseUIButton m_QuitOKBtn;

	// Token: 0x0400133C RID: 4924
	[SerializeField]
	private BaseUIButton m_QuitCancelBtn;

	// Token: 0x0400133D RID: 4925
	private List<MenuItemButton> m_MenuItemButtons = new List<MenuItemButton>();

	// Token: 0x0400133E RID: 4926
	private OptionsMenuController m_OptionsMenuController;

	// Token: 0x0400133F RID: 4927
	private GameMenuController.PauseMenu m_CurrentMenu;

	// Token: 0x04001340 RID: 4928
	private Sequence m_InkFlowSequence_01;

	// Token: 0x04001341 RID: 4929
	private Sequence m_InkFlowSequence_02;

	// Token: 0x04001343 RID: 4931
	private int m_SelectedIndex;

	// Token: 0x04001344 RID: 4932
	private int m_IndexMax = 3;

	// Token: 0x04001345 RID: 4933
	private float m_SelectTimeNext;

	// Token: 0x04001346 RID: 4934
	private float m_SelectTimeRate = 0.15f;

	// Token: 0x0200059F RID: 1439
	private enum PauseMenu
	{
		// Token: 0x0400226D RID: 8813
		PAUSE,
		// Token: 0x0400226E RID: 8814
		OPTIONS,
		// Token: 0x0400226F RID: 8815
		QUITTING
	}

	// Token: 0x020005A0 RID: 1440
	private enum MenuItems
	{
		// Token: 0x04002271 RID: 8817
		RESUME,
		// Token: 0x04002272 RID: 8818
		OPTIONS,
		// Token: 0x04002273 RID: 8819
		QUIT
	}
}
