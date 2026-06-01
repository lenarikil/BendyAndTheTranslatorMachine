using System;
using DG.Tweening;
using InControl;
using TMG.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E0 RID: 480
public class TutorialPopupController : BaseUIController
{
	// Token: 0x0600145B RID: 5211 RVA: 0x0006EA54 File Offset: 0x0006CC54
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = _data as TutorialDataVO;
		if (GameManager.Instance.HasController)
		{
			InputControlType inputTypeForAction = this.GetInputTypeForAction(this.m_DataVO.ActionRaw);
			this.m_ButtonImage.SetActive(true);
			this.m_ButtonImage.GetComponent<Image>().sprite = this.gfxMappings.GetSpriteForInputAndPlatform(inputTypeForAction, Application.platform);
			this.m_ButtonLbl.gameObject.SetActive(false);
		}
		else if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_ATTACK")
		{
			this.m_ButtonImage.SetActive(true);
			this.m_ButtonLbl.gameObject.SetActive(false);
			this.m_ButtonImage.GetComponent<Image>().sprite = this.mouseAndKeyboardGfxMappings.GetSpriteForInput(KeyCode.Mouse0);
		}
		else if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_SEEING_TOOL")
		{
			this.m_ButtonImage.SetActive(true);
			this.m_ButtonLbl.gameObject.SetActive(false);
			this.m_ButtonImage.GetComponent<Image>().sprite = this.mouseAndKeyboardGfxMappings.GetSpriteForInput(KeyCode.Mouse1);
		}
		else if (true)
		{
			this.m_KeyboardImage.SetActive(true);
			if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_JUMP")
			{
				this.m_KeyboardLbl.text = "SPACE";
			}
			if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_RUN")
			{
				this.m_KeyboardLbl.text = "L-SHIFT";
			}
			if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_INTERACT")
			{
				this.m_KeyboardLbl.text = "E";
			}
		}
		else
		{
			int mouseButtonBinding = this.GetMouseButtonBinding();
			if (mouseButtonBinding == 1)
			{
				this.m_MouseImageLeft.SetActive(true);
			}
			if (mouseButtonBinding == 2)
			{
				this.m_MouseImageRight.SetActive(true);
			}
			if (mouseButtonBinding == 3)
			{
				this.m_MouseImageMiddle.SetActive(true);
			}
		}
		this.m_ActionLbl.text = this.m_DataVO.Action;
		this.m_CanvasGroup.alpha = 0f;
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0006EC6B File Offset: 0x0006CE6B
	public override void PlayIn()
	{
		this.Show();
		this.PlayInComplete();
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x0006EC79 File Offset: 0x0006CE79
	public void Show()
	{
		this.m_CanvasGroup.DOKill(false);
		this.m_CanvasGroup.DOFade(1f, 0.5f);
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x0006EC9E File Offset: 0x0006CE9E
	public void Hide()
	{
		this.m_CanvasGroup.DOKill(false);
		this.m_CanvasGroup.DOFade(0f, 0.5f).OnComplete(new TweenCallback(base.Kill));
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x0006ECD4 File Offset: 0x0006CED4
	protected override void OnDisposed()
	{
		this.m_CanvasGroup.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x0006ECE9 File Offset: 0x0006CEE9
	private int GetMouseButtonBinding()
	{
		return Random.Range(1, 4);
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x0006ECF4 File Offset: 0x0006CEF4
	private InputControlType GetInputTypeForAction(string action)
	{
		if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_JUMP")
		{
			return InputControlType.Action1;
		}
		if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_RUN")
		{
			return InputControlType.LeftBumper;
		}
		if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_INTERACT")
		{
			return InputControlType.Action3;
		}
		if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_ATTACK")
		{
			return InputControlType.RightTrigger;
		}
		if (this.m_DataVO.ActionRaw == "Tutorial/TUTORIAL_SEEING_TOOL")
		{
			return InputControlType.LeftTrigger;
		}
		Debug.LogError("Unknown Tutorial action - '" + this.m_DataVO.ActionRaw + "'", this);
		return InputControlType.None;
	}

	// Token: 0x040012FF RID: 4863
	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	// Token: 0x04001300 RID: 4864
	[SerializeField]
	private TextMeshProUGUI m_ActionLbl;

	// Token: 0x04001301 RID: 4865
	[Header("Controller Bindings")]
	[SerializeField]
	private GameObject m_ButtonImage;

	// Token: 0x04001302 RID: 4866
	[SerializeField]
	private TextMeshProUGUI m_ButtonLbl;

	// Token: 0x04001303 RID: 4867
	[Header("Keyboard Bindings")]
	[SerializeField]
	private GameObject m_KeyboardImage;

	// Token: 0x04001304 RID: 4868
	[SerializeField]
	private TextMeshProUGUI m_KeyboardLbl;

	// Token: 0x04001305 RID: 4869
	[Header("Mouse Bindings")]
	[SerializeField]
	private GameObject m_MouseImageLeft;

	// Token: 0x04001306 RID: 4870
	[SerializeField]
	private GameObject m_MouseImageRight;

	// Token: 0x04001307 RID: 4871
	[SerializeField]
	private GameObject m_MouseImageMiddle;

	// Token: 0x04001308 RID: 4872
	[Header("GFX Bindings")]
	[SerializeField]
	private ControllerInputMappingGraphics gfxMappings;

	// Token: 0x04001309 RID: 4873
	[SerializeField]
	private MouseAndKeyboardInputMappingGraphics mouseAndKeyboardGfxMappings;

	// Token: 0x0400130A RID: 4874
	private TutorialDataVO m_DataVO;
}
