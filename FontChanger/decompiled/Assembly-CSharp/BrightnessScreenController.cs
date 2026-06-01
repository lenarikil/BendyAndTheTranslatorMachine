using System;
using DG.Tweening;
using TMG.Controls;
using TMG.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001F3 RID: 499
public class BrightnessScreenController : BaseUIController
{
	// Token: 0x0600151D RID: 5405 RVA: 0x00072A6C File Offset: 0x00070C6C
	public override void InitController(object _data)
	{
		base.InitController(_data);
		Color color = this.m_Fader.color;
		color.a = 1f;
		this.m_Fader.color = color;
		this.m_NavInput = GameManager.Instance.AssetManager.CreateAsset<MenuItemNavInput>("UI/Elements/UINavInput");
		this.m_NavInput.Init(NavInputDataVO.Create("A", "MENU/CONTROL_CONTINUE"));
		this.m_NavInput.rectTransform.SetParent(this.m_NavContainer);
		this.m_NavInput.rectTransform.anchoredPosition = Vector2.zero;
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x00072B03 File Offset: 0x00070D03
	public override void PlayIn()
	{
		this.m_Fader.DOFade(0f, 0.5f).OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x00072B2D File Offset: 0x00070D2D
	public override void PlayInComplete()
	{
		this.m_IsActive = true;
		base.PlayInComplete();
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x00072B3C File Offset: 0x00070D3C
	private void Update()
	{
		if (!this.m_IsActive)
		{
			return;
		}
		if (PlayerInput.Jump())
		{
			this.m_IsAwake = false;
			base.Kill();
		}
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x00072B5B File Offset: 0x00070D5B
	public override void PlayOut()
	{
		this.m_Fader.DOFade(1f, 0.5f).OnComplete(new TweenCallback(this.PlayOutComplete));
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x00072B85 File Offset: 0x00070D85
	protected override void OnDisposed()
	{
		this.m_NavInput = null;
		base.OnDisposed();
	}

	// Token: 0x040013A4 RID: 5028
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_NavContainer;

	// Token: 0x040013A5 RID: 5029
	[Header("Images")]
	[SerializeField]
	private Image m_BendyHeadImg;

	// Token: 0x040013A6 RID: 5030
	[SerializeField]
	private Image m_CircleImg;

	// Token: 0x040013A7 RID: 5031
	[SerializeField]
	private Image m_BlockerImg;

	// Token: 0x040013A8 RID: 5032
	[SerializeField]
	private Image m_Fader;

	// Token: 0x040013A9 RID: 5033
	[Header("Text")]
	[SerializeField]
	private TextMeshProUGUI m_HeaderLbl;

	// Token: 0x040013AA RID: 5034
	[SerializeField]
	private TextMeshProUGUI m_BrightnessLbl;

	// Token: 0x040013AB RID: 5035
	private bool m_IsActive;

	// Token: 0x040013AC RID: 5036
	private MenuItemNavInput m_NavInput;
}
