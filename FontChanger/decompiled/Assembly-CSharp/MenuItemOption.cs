using System;
using I2.Loc;
using TMG.Core;
using TMG.UI.Controls;
using TMPro;
using UnityEngine;

// Token: 0x02000205 RID: 517
public class MenuItemOption : TMGMonoBehaviour
{
	// Token: 0x140000AB RID: 171
	// (add) Token: 0x06001601 RID: 5633 RVA: 0x000771CC File Offset: 0x000753CC
	// (remove) Token: 0x06001602 RID: 5634 RVA: 0x00077204 File Offset: 0x00075404
	public event EventHandler OnLeft;

	// Token: 0x140000AC RID: 172
	// (add) Token: 0x06001603 RID: 5635 RVA: 0x0007723C File Offset: 0x0007543C
	// (remove) Token: 0x06001604 RID: 5636 RVA: 0x00077274 File Offset: 0x00075474
	public event EventHandler OnRight;

	// Token: 0x06001605 RID: 5637 RVA: 0x000772AC File Offset: 0x000754AC
	public void Init(Transform parent, string label, string status, bool hasTranslationStatus)
	{
		base.SetParentAndAlignWithScale(parent);
		this.m_ArrowWidth = this.m_LeftArrow.sizeDelta.x;
		this.m_LeftArrow.anchoredPosition = Vector2.zero;
		this.m_RightArrow.anchoredPosition = Vector2.zero;
		this.m_Label.rectTransform.anchoredPosition = Vector2.zero;
		this.m_Status.rectTransform.anchoredPosition = Vector2.zero;
		string text = label;
		if (LocalizationManager.TryGetTranslation(label, out text, true, 0, true, true, null, null))
		{
			label = text;
		}
		this.m_Label.text = label.ToUpper() + (label.Contains(":") ? "" : ":");
		this.m_HasTranslationStatus = hasTranslationStatus;
		if (this.m_HasTranslationStatus)
		{
			string text2 = status;
			if (LocalizationManager.TryGetTranslation(status, out text2, true, 0, true, true, null, null))
			{
				status = text2;
			}
		}
		this.m_Status.text = status.ToUpper();
		this.SetOptionAnchor(ref this.m_Label, ref this.m_Status);
		this.m_LeftBtn.OnClick += this.HandleLeftBtnOnClick;
		this.m_RightBtn.OnClick += this.HandleRightBtnOnClick;
		this.m_LeftArrow.gameObject.SetActive(false);
		this.m_RightArrow.gameObject.SetActive(false);
		this.m_Button = base.gameObject.GetComponent<BaseUIButton>();
		this.m_Button.OnEnter += this.HandleButtonOnEnter;
		this.m_Button.OnExit += this.HandleButtonOnExit;
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x0007743C File Offset: 0x0007563C
	public void UpdateValue(string value, bool isLanguage = false)
	{
		string text = value;
		if (this.m_HasTranslationStatus)
		{
			if (isLanguage)
			{
				LocalizationManager.CurrentLanguageCode = value;
				GameManager.Instance.PlayerSettings.Language = value;
				text = LocalizationManager.GetLanguageFromCode(value, true);
			}
			string text2 = text;
			if (LocalizationManager.TryGetTranslation(text, out text2, true, 0, true, true, null, null))
			{
				text = text2;
			}
			text = text.ToUpper();
			if (isLanguage)
			{
				LocalizationManager.UpdateSources();
				LocalizationManager.LocalizeAll(true);
				LocalizationManager.InitializeIfNeeded();
			}
		}
		this.m_Status.text = text;
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x000774AF File Offset: 0x000756AF
	public void HandleButtonOnEnter(object sender, EventArgs e)
	{
		this.m_LeftArrow.gameObject.SetActive(true);
		this.m_RightArrow.gameObject.SetActive(true);
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x000774D3 File Offset: 0x000756D3
	public void HandleButtonOnExit(object sender, EventArgs e)
	{
		this.m_LeftArrow.gameObject.SetActive(false);
		this.m_RightArrow.gameObject.SetActive(false);
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x000774F7 File Offset: 0x000756F7
	private void HandleLeftBtnOnClick(object sender, EventArgs e)
	{
		this.PressLeftArrow();
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x000774FF File Offset: 0x000756FF
	public void PressLeftArrow()
	{
		this.OnLeft.Send(this);
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x0007750D File Offset: 0x0007570D
	private void HandleRightBtnOnClick(object sender, EventArgs e)
	{
		this.PressRightArrow();
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00077515 File Offset: 0x00075715
	public void PressRightArrow()
	{
		this.OnRight.Send(this);
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00077524 File Offset: 0x00075724
	public void SetOptionAnchor(ref TextMeshProUGUI label, ref TextMeshProUGUI status)
	{
		label.ForceMeshUpdate();
		Vector2 sizeDelta = label.rectTransform.sizeDelta;
		sizeDelta.x = label.renderedWidth;
		label.rectTransform.sizeDelta = sizeDelta;
		label.ForceMeshUpdate();
		status.ForceMeshUpdate();
		Vector2 sizeDelta2 = status.rectTransform.sizeDelta;
		float num = Mathf.Clamp(status.renderedWidth + 20f, status.renderedWidth + 20f, 147.9f);
		sizeDelta2.x = num;
		status.rectTransform.sizeDelta = sizeDelta2;
		status.ForceMeshUpdate();
		float num2 = label.renderedWidth / 2f;
		float num3 = num / 2f;
		label.rectTransform.anchoredPosition = new Vector2(-num3 - 10f, 0f);
		status.rectTransform.anchoredPosition = new Vector3(num2, 0f);
		float num4 = num2 + num3 + this.m_ArrowWidth + 10f;
		this.m_LeftArrow.anchoredPosition = new Vector2(-num4, 0f);
		this.m_RightArrow.anchoredPosition = new Vector2(num4 - 10f, 0f);
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x00077656 File Offset: 0x00075856
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001455 RID: 5205
	private const float PADDING = 10f;

	// Token: 0x04001456 RID: 5206
	private const float LABEL_WIDTH_MAX = 281f;

	// Token: 0x04001457 RID: 5207
	private const float STATUS_WIDTH_MAX = 147.9f;

	// Token: 0x04001458 RID: 5208
	[SerializeField]
	private TextMeshProUGUI m_Label;

	// Token: 0x04001459 RID: 5209
	[SerializeField]
	private TextMeshProUGUI m_Status;

	// Token: 0x0400145A RID: 5210
	[SerializeField]
	private RectTransform m_LeftArrow;

	// Token: 0x0400145B RID: 5211
	[SerializeField]
	private RectTransform m_RightArrow;

	// Token: 0x0400145C RID: 5212
	[SerializeField]
	private BaseUIButton m_LeftBtn;

	// Token: 0x0400145D RID: 5213
	[SerializeField]
	private BaseUIButton m_RightBtn;

	// Token: 0x0400145E RID: 5214
	private BaseUIButton m_Button;

	// Token: 0x0400145F RID: 5215
	private float m_ArrowWidth;

	// Token: 0x04001460 RID: 5216
	private bool m_HasTranslationStatus;
}
