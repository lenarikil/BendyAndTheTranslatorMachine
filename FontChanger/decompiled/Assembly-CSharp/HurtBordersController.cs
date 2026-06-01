using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001DE RID: 478
public class HurtBordersController : BaseUIController
{
	// Token: 0x140000A5 RID: 165
	// (add) Token: 0x0600144A RID: 5194 RVA: 0x0006E4D4 File Offset: 0x0006C6D4
	// (remove) Token: 0x0600144B RID: 5195 RVA: 0x0006E50C File Offset: 0x0006C70C
	public event EventHandler OnMaxHit;

	// Token: 0x0600144C RID: 5196 RVA: 0x0006E544 File Offset: 0x0006C744
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_BlackImage.color = new Color(0f, 0f, 0f, 0f);
		this.m_HitMax = this.m_Borders.Count;
		for (int i = 0; i < this.m_HitMax; i++)
		{
			this.m_Borders[i].enabled = false;
		}
		this.ShuffleAudio(ref this.m_HurtClips);
		this.ShuffleAudio(ref this.m_DeathClips);
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x0006E5C8 File Offset: 0x0006C7C8
	private void Update()
	{
		if (!this.m_IsHit)
		{
			return;
		}
		this.m_Timer += Time.deltaTime;
		if (this.m_Timer >= this.m_RelaxTime)
		{
			this.HideBorder();
		}
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x0006E5FC File Offset: 0x0006C7FC
	public void ShowBorder(bool isSilent = false)
	{
		if (this.m_HitCount >= this.m_HitMax)
		{
			if (!this.m_IsHitMax)
			{
				GameManager.Instance.isDead = true;
				this.m_HitCount--;
				this.m_IsHitMax = true;
				this.m_BlackImage.DOKill(false);
				this.m_BlackImage.DOFade(1f, 0.2f).SetEase(Ease.Linear);
				GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
				GameManager.Instance.HideCrosshair();
				this.PlayAudio(ref this.m_DeathClips);
				this.OnMaxHit.Send(this);
				return;
			}
		}
		else
		{
			if (!isSilent)
			{
				this.PlayAudio(ref this.m_HurtClips);
			}
			this.m_IsHit = true;
			this.m_Timer = 0f;
			Transform camera = GameManager.Instance.GameCamera.transform;
			camera.localPosition = Vector3.zero;
			camera.DOShakePosition(0.75f, 0.35f, 15, 90f, false, true).OnComplete(delegate
			{
				camera.localPosition = Vector3.zero;
			});
			int num = 0;
			while (num < this.m_HitMax && num <= this.m_HitCount)
			{
				Image image = this.m_Borders[num];
				image.DOKill(false);
				image.rectTransform.DOKill(false);
				image.enabled = true;
				image.color = Color.white;
				image.rectTransform.localScale = Vector3.one;
				image.rectTransform.DOScale(1.005f, 0.25f + (float)num * 0.005f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
				num++;
			}
			this.m_HitCount++;
		}
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x0006E7C0 File Offset: 0x0006C9C0
	private void HideBorder()
	{
		this.m_Timer = 0f;
		this.m_HitCount = 0;
		this.m_IsHit = false;
		for (int i = 0; i < this.m_HitMax; i++)
		{
			Image hitBorder = this.m_Borders[i];
			hitBorder.DOKill(false);
			hitBorder.rectTransform.DOKill(false);
			hitBorder.DOFade(0f, 1.5f).SetEase(Ease.Linear).OnComplete(delegate
			{
				hitBorder.DOKill(false);
				hitBorder.rectTransform.DOKill(false);
				hitBorder.rectTransform.localScale = Vector3.one;
				hitBorder.enabled = false;
				hitBorder.color = new Color(1f, 1f, 1f, 0f);
			});
		}
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x0006E85C File Offset: 0x0006CA5C
	private AudioObject PlayAudio(ref AudioClip[] audioClips)
	{
		if (audioClips == null || audioClips.Length == 0)
		{
			return null;
		}
		int num = Random.Range(0, audioClips.Length);
		AudioClip audioClip = audioClips[num];
		AudioObject audioObject = GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.DIALOGUE, 0, false);
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0006E8A4 File Offset: 0x0006CAA4
	private void ShuffleAudio(ref AudioClip[] audioClips)
	{
		int num = Random.Range(0, audioClips.Length);
		AudioClip audioClip = audioClips[num];
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x0006E8D0 File Offset: 0x0006CAD0
	protected override void OnDisposed()
	{
		this.OnMaxHit = null;
		this.m_HitCount = 0;
		this.m_DeathClips = null;
		this.m_HurtClips = null;
		for (int i = 0; i < this.m_HitMax; i++)
		{
			this.m_Borders[i].DOKill(false);
			this.m_Borders[i].rectTransform.DOKill(false);
		}
		base.OnDisposed();
	}

	// Token: 0x040012F4 RID: 4852
	[Header("Images")]
	[SerializeField]
	private Image m_BlackImage;

	// Token: 0x040012F5 RID: 4853
	[SerializeField]
	private List<Image> m_Borders;

	// Token: 0x040012F6 RID: 4854
	[Header("Audio")]
	[SerializeField]
	private AudioClip[] m_HurtClips;

	// Token: 0x040012F7 RID: 4855
	[SerializeField]
	private AudioClip[] m_DeathClips;

	// Token: 0x040012F8 RID: 4856
	private int m_HitCount;

	// Token: 0x040012F9 RID: 4857
	private int m_HitMax;

	// Token: 0x040012FA RID: 4858
	private float m_Timer;

	// Token: 0x040012FB RID: 4859
	private float m_RelaxTime = 8f;

	// Token: 0x040012FC RID: 4860
	private bool m_IsHit;

	// Token: 0x040012FD RID: 4861
	private bool m_IsHitMax;
}
