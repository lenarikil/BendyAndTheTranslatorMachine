using System;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using TMG.UI;
using TMPro;
using UnityEngine;

// Token: 0x020001F2 RID: 498
public class MainSubtitlesController : BaseUIController
{
	// Token: 0x06001515 RID: 5397 RVA: 0x0007281B File Offset: 0x00070A1B
	public override void Init()
	{
		base.Init();
		this.m_SubtitleText.text = "";
		this.m_SubtitleText.alpha = 0f;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x00072843 File Offset: 0x00070A43
	public override void InitController(object _data)
	{
		base.InitController(_data);
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x0007284C File Offset: 0x00070A4C
	public void Update()
	{
		if (this.m_SubtitleQueue.Count <= 0)
		{
			return;
		}
		this.m_SubtitleTimer += Time.deltaTime;
		if (this.m_SubtitleTimer >= this.m_SubtitleDuration)
		{
			this.m_SubtitleTimer = 0f;
			this.m_SubtitleDuration = 0f;
			SubtitleDataVO subtitleDataVO = this.m_SubtitleQueue[0];
			this.m_SubtitleDuration = subtitleDataVO.Duration;
			this.m_SubtitleQueue.RemoveAt(0);
			this.m_SubtitleText.text = subtitleDataVO.Subtitles;
			this.m_SubtitleText.alpha = 0f;
			float num = 0.5f;
			float num2 = subtitleDataVO.Duration - (subtitleDataVO.IsTrimmed ? num : 0f);
			this.KillSubtitleSequence();
			this.m_SubtitleSequence = DOTween.Sequence();
			this.m_SubtitleSequence.Insert(0f, this.m_SubtitleText.DOFade(1f, num));
			this.m_SubtitleSequence.Insert(num2, this.m_SubtitleText.DOFade(0f, num));
			this.m_SubtitleSequence.OnComplete(new TweenCallback(this.HandleSubtitleOnComplete));
		}
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x0007296E File Offset: 0x00070B6E
	private void HandleSubtitleOnComplete()
	{
		this.KillSubtitleSequence();
		this.m_SubtitleText.text = "";
		this.m_SubtitleDuration = 0f;
		if (this.m_SubtitleQueue.Count <= 0)
		{
			base.Kill();
		}
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x000729A8 File Offset: 0x00070BA8
	public void ShowSubtitles(string subtitles, float duration, bool isTrimmed = false)
	{
		string text = subtitles;
		if (LocalizationManager.TryGetTranslation(subtitles, out text, true, 0, true, true, null, null))
		{
			subtitles = text;
		}
		this.m_SubtitleQueue.Add(SubtitleDataVO.Create(subtitles, duration, isTrimmed));
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x000729DD File Offset: 0x00070BDD
	private void KillSubtitleSequence()
	{
		if (this.m_SubtitleSequence != null)
		{
			this.m_SubtitleSequence.Kill(false);
			this.m_SubtitleSequence = null;
		}
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x000729FC File Offset: 0x00070BFC
	protected override void OnDisposed()
	{
		this.KillSubtitleSequence();
		if (this.m_SubtitleQueue != null)
		{
			for (int i = this.m_SubtitleQueue.Count - 1; i >= 0; i--)
			{
				this.m_SubtitleQueue[i].Dispose();
			}
			this.m_SubtitleQueue.Clear();
			this.m_SubtitleQueue = null;
		}
		base.OnDisposed();
	}

	// Token: 0x0400139F RID: 5023
	[Header("TextMeshProUGUIs")]
	[SerializeField]
	private TextMeshProUGUI m_SubtitleText;

	// Token: 0x040013A0 RID: 5024
	private List<SubtitleDataVO> m_SubtitleQueue = new List<SubtitleDataVO>();

	// Token: 0x040013A1 RID: 5025
	private Sequence m_SubtitleSequence;

	// Token: 0x040013A2 RID: 5026
	private float m_SubtitleTimer;

	// Token: 0x040013A3 RID: 5027
	private float m_SubtitleDuration;
}
