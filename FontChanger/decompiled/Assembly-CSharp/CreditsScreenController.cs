using System;
using DG.Tweening;
using TMG.Controls;
using TMG.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020001F4 RID: 500
public class CreditsScreenController : BaseUIController
{
	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06001524 RID: 5412 RVA: 0x00072B9C File Offset: 0x00070D9C
	// (set) Token: 0x06001525 RID: 5413 RVA: 0x00072BA4 File Offset: 0x00070DA4
	public AudioObject CreditsMusic { get; private set; }

	// Token: 0x06001526 RID: 5414 RVA: 0x00072BB0 File Offset: 0x00070DB0
	public override void InitController(object _data)
	{
		base.InitController(_data);
		for (int i = 0; i < this.m_DisableForPC.Length; i++)
		{
			this.m_DisableForPC[i].SetActive(false);
		}
		GameManager.Instance.AudioManager.ListenerSetActive(true);
		GameManager.Instance.LockPause();
		GameManager.Instance.KillCrosshair();
		GameManager.Instance.HideScreenBlocker(0f, 0f, null);
		this.m_CreditsCanvasGroup.alpha = 0f;
		this.m_UnlockCanvasGroup.alpha = 0f;
		this.m_UnlockCanvasGroup.gameObject.SetActive(false);
		this.m_ScrollView.verticalNormalizedPosition = 1f;
		this.m_BlackOutImage.enabled = true;
		this.m_Controller.SetActive(GameManager.Instance.HasController);
		this.m_Keyboard.SetActive(!GameManager.Instance.HasController);
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x00072C98 File Offset: 0x00070E98
	public override void PlayInComplete()
	{
		base.PlayInComplete();
		this.Initialize();
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x00072CA6 File Offset: 0x00070EA6
	private void Initialize()
	{
		this.CreditsMusic = GameManager.Instance.AudioManager.Play("Audio/MUS/CH4/MUS_DeathOfAFriend", AudioObjectType.MUSIC, -1, false);
		this.DOCredits().OnComplete(new TweenCallback(this.ActualComplete));
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x00072CE0 File Offset: 0x00070EE0
	private void Update()
	{
		if (!this.m_CanQuit)
		{
			return;
		}
		if (PlayerInput.Any())
		{
			if (this.m_CanActuallyQuit || GameManager.Instance.GameData.CurrentSaveFile.CompleteCount > 1)
			{
				this.m_BlackOutImage.DOFade(1f, 0f).OnComplete(delegate
				{
					SceneManager.LoadScene("Reset");
				});
				return;
			}
			if (!this.m_IsQuitting)
			{
				this.m_IsQuitting = true;
				this.CreditsMusic.AudioSource.DOFade(0f, 3f).OnComplete(delegate
				{
					this.CreditsMusic.Clear();
					this.CreditsMusic = null;
				});
				this.ActualComplete();
			}
		}
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x00072D9C File Offset: 0x00070F9C
	private void ActualComplete()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CompleteCount > 1)
		{
			this.m_BlackOutImage.DOFade(1f, 0f).OnComplete(delegate
			{
				SceneManager.LoadScene("Reset");
			});
			return;
		}
		this.m_ScrollView.gameObject.SetActive(false);
		this.m_UnlockCanvasGroup.gameObject.SetActive(true);
		this.m_UnlockCanvasGroup.DOKill(false);
		this.m_UnlockCanvasGroup.DOFade(1f, 2f).OnComplete(delegate
		{
			this.m_CanActuallyQuit = true;
		});
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x00072E54 File Offset: 0x00071054
	private Sequence DOCredits()
	{
		float num = 1f;
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(num, this.m_BlackOutImage.DOFade(0f, 1f));
		num += 1f;
		sequence.Insert(num, this.m_CreditsCanvasGroup.DOFade(1f, 1f));
		sequence.Insert(num, this.m_ScrollView.DOVerticalNormalizedPos(0f, 110f, false).SetEase(Ease.Linear));
		sequence.InsertCallback(num + 10f, delegate
		{
			this.m_CanQuit = true;
		});
		num += 115f;
		sequence.Insert(num, this.m_CreditsCanvasGroup.DOFade(0f, 3f).SetEase(Ease.Linear));
		sequence.InsertCallback(num, delegate
		{
			this.CreditsMusic.AudioSource.DOFade(0f, 3f).OnComplete(delegate
			{
				this.CreditsMusic.Clear();
				this.CreditsMusic = null;
			});
		});
		return sequence;
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00072F2B File Offset: 0x0007112B
	protected override void OnDisposed()
	{
		if (this.CreditsMusic != null)
		{
			this.CreditsMusic.Clear();
			this.CreditsMusic = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040013AD RID: 5037
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x040013AE RID: 5038
	[SerializeField]
	private RectTransform m_Content;

	// Token: 0x040013AF RID: 5039
	[SerializeField]
	private RectTransform m_BendyFace;

	// Token: 0x040013B0 RID: 5040
	[Header("Scroll View")]
	[SerializeField]
	private ScrollRect m_ScrollView;

	// Token: 0x040013B1 RID: 5041
	[Header("CanvasGroups")]
	[SerializeField]
	private CanvasGroup m_CreditsCanvasGroup;

	// Token: 0x040013B2 RID: 5042
	[SerializeField]
	private CanvasGroup m_UnlockCanvasGroup;

	// Token: 0x040013B3 RID: 5043
	[Header("GameObjects")]
	[SerializeField]
	private GameObject[] m_DisableForPC;

	// Token: 0x040013B4 RID: 5044
	[SerializeField]
	private GameObject m_Keyboard;

	// Token: 0x040013B5 RID: 5045
	[SerializeField]
	private GameObject m_Controller;

	// Token: 0x040013B6 RID: 5046
	[Header("Images")]
	[SerializeField]
	private Image m_BlackOutImage;

	// Token: 0x040013B8 RID: 5048
	private bool m_IsQuitting;

	// Token: 0x040013B9 RID: 5049
	private bool m_CanQuit;

	// Token: 0x040013BA RID: 5050
	private bool m_CanActuallyQuit;
}
