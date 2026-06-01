using System;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001EB RID: 491
public class CollectableModalController : BaseUIController
{
	// Token: 0x060014E4 RID: 5348 RVA: 0x00071E64 File Offset: 0x00070064
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = (CollectableDataVO)_data;
		this.m_Collectable.sprite = GameManager.Instance.AssetManager.GetSprite<Sprite>(this.m_DataVO.SpriteLookup.Lookup, this.m_DataVO.SpriteLookup.Sprite);
		if (this.m_Collectable.sprite == null)
		{
			base.Kill();
			return;
		}
		this.m_Collectable.SetNativeSize();
		this.m_Collectable.rectTransform.localScale = Vector3.zero;
		this.m_Collectable.color = new Color(this.m_Collectable.color.r, this.m_Collectable.color.g, this.m_Collectable.color.b, 0f);
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00071F40 File Offset: 0x00070140
	public override void PlayIn()
	{
		if (this.m_DataVO.AudioClip != null)
		{
			GameManager.Instance.AudioManager.Play(this.m_DataVO.AudioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		}
		else if (!string.IsNullOrEmpty(this.m_DataVO.AudioClipString))
		{
			GameManager.Instance.AudioManager.Play(this.m_DataVO.AudioClipString, AudioObjectType.SOUND_EFFECT, 0, false);
		}
		this.m_Collectable.DOFade(1f, 0.5f);
		this.m_Collectable.rectTransform.DOScale(1f, 0.5f).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.PlayInComplete));
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00071FFA File Offset: 0x000701FA
	public override void PlayInComplete()
	{
		base.Kill();
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00072002 File Offset: 0x00070202
	public void Hide()
	{
		base.Kill();
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x0007200C File Offset: 0x0007020C
	public override void PlayOut()
	{
		if (this.m_Collectable.sprite != null)
		{
			Sequence sequence = DOTween.Sequence();
			sequence.Insert(1.5f, this.m_Collectable.DOFade(0f, 0.5f));
			sequence.Insert(1.5f, this.m_Collectable.rectTransform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			sequence.OnComplete(new TweenCallback(this.PlayOutComplete));
			return;
		}
		this.PlayOutComplete();
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x00072099 File Offset: 0x00070299
	public override void PlayOutComplete()
	{
		base.PlayOutComplete();
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x000720A1 File Offset: 0x000702A1
	protected override void OnDisposed()
	{
		this.m_DataVO = null;
		this.m_Collectable.rectTransform.DOKill(false);
		this.m_Collectable.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001383 RID: 4995
	[Header("Image")]
	[SerializeField]
	private Image m_Collectable;

	// Token: 0x04001384 RID: 4996
	private CollectableDataVO m_DataVO;
}
