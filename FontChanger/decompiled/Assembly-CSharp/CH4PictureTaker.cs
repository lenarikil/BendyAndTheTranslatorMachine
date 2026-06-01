using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D7 RID: 215
public class CH4PictureTaker : TMGMonoBehaviour
{
	// Token: 0x06000A4D RID: 2637 RVA: 0x00041418 File Offset: 0x0003F618
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_FlashClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Camera_Flash_02");
		this.m_CanFlash = true;
		this.m_IsInView = false;
		this.m_LightMesh.material.SetInt("_LightOn", 0);
		this.m_Light.SetActive(false);
		this.EnableFlash();
	}

	// Token: 0x06000A4E RID: 2638 RVA: 0x00041478 File Offset: 0x0003F678
	private void Update()
	{
		if (this.m_CanFlash)
		{
			if (this.m_IsInView && !this.m_IsFlashing)
			{
				if (GameManager.Instance.GameCamera == null || GameManager.Instance.GameCamera.transform == null)
				{
					this.m_CanFlash = false;
					return;
				}
				Transform transform = GameManager.Instance.GameCamera.transform;
				RaycastHit raycastHit;
				if (Physics.SphereCast(transform.position, 0.1f, transform.forward, out raycastHit, 100f, ~this.m_IgnoreLayers))
				{
					Debug.DrawLine(transform.position, raycastHit.point, Color.yellow);
					if (raycastHit.collider.gameObject.Equals(base.gameObject))
					{
						this.m_IsFlashing = true;
						this.DOFlash().OnComplete(new TweenCallback(this.DisableFlash));
					}
				}
			}
			return;
		}
		if (GameManager.Instance.GameCamera == null)
		{
			return;
		}
		if (Time.time > this.m_FlashTimerNext)
		{
			this.m_FlashTimerNext = Time.time + this.m_FlashTimerRate;
			this.EnableFlash();
		}
	}

	// Token: 0x06000A4F RID: 2639 RVA: 0x0004159A File Offset: 0x0003F79A
	private Sequence DOFlash()
	{
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(0f, delegate
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_FlashClip, this.m_AudioLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			this.m_LightMesh.material.SetInt("_LightOn", 1);
			this.m_Light.SetActive(true);
		});
		sequence.InsertCallback(0.2f, delegate
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.A_LITTLE_SOUVENIR);
			this.m_LightMesh.material.SetInt("_LightOn", 0);
			this.m_Light.SetActive(false);
		});
		return sequence;
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x000415D1 File Offset: 0x0003F7D1
	private void EnableFlash()
	{
		this.m_CanFlash = true;
		this.m_IsFlashing = false;
		this.m_EventTrigger.OnEnter += this.HandleEventTriggerOnEnter;
		this.m_EventTrigger.OnExit += this.HandleEventTriggerOnExit;
	}

	// Token: 0x06000A51 RID: 2641 RVA: 0x00041610 File Offset: 0x0003F810
	private void DisableFlash()
	{
		this.m_CanFlash = false;
		this.m_FlashTimerNext = Time.time + this.m_FlashTimerRate;
		this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		this.m_EventTrigger.OnExit -= this.HandleEventTriggerOnExit;
	}

	// Token: 0x06000A52 RID: 2642 RVA: 0x00041664 File Offset: 0x0003F864
	private void HandleEventTriggerOnEnter(object sender, EventArgs e)
	{
		Debug.Log("OnEnter");
		this.m_IsInView = true;
	}

	// Token: 0x06000A53 RID: 2643 RVA: 0x00041677 File Offset: 0x0003F877
	private void HandleEventTriggerOnExit(object sender, EventArgs e)
	{
		Debug.Log("OnExit");
		this.m_IsInView = false;
	}

	// Token: 0x06000A54 RID: 2644 RVA: 0x0004168A File Offset: 0x0003F88A
	protected override void OnDisposed()
	{
		this.m_FlashClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000917 RID: 2327
	[SerializeField]
	private MeshRenderer m_LightMesh;

	// Token: 0x04000918 RID: 2328
	[SerializeField]
	private GameObject m_Light;

	// Token: 0x04000919 RID: 2329
	[SerializeField]
	private EventTrigger m_EventTrigger;

	// Token: 0x0400091A RID: 2330
	[SerializeField]
	private Transform m_AudioLocation;

	// Token: 0x0400091B RID: 2331
	[SerializeField]
	private LayerMask m_IgnoreLayers;

	// Token: 0x0400091C RID: 2332
	private AudioClip m_FlashClip;

	// Token: 0x0400091D RID: 2333
	private bool m_CanFlash;

	// Token: 0x0400091E RID: 2334
	private bool m_IsInView;

	// Token: 0x0400091F RID: 2335
	private bool m_IsFlashing;

	// Token: 0x04000920 RID: 2336
	private float m_FlashTimerNext;

	// Token: 0x04000921 RID: 2337
	private float m_FlashTimerRate = 60f;
}
