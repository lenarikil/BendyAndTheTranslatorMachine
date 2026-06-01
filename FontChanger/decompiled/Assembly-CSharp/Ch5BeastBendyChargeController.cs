using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000E1 RID: 225
public class Ch5BeastBendyChargeController : TMGMonoBehaviour
{
	// Token: 0x06000AB9 RID: 2745 RVA: 0x000437E4 File Offset: 0x000419E4
	public override void InitOnComplete()
	{
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Charge.name, "ChargeStomp", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Charge.name, "ChargeStomp", 15);
		this.m_AudioSwitch = base.GetComponentInChildren<S13AnimationSwitch>();
		this.m_Bendy.transform.position = this.m_BendyPaths[0].m_StartPoint.position;
		this.m_Bendy.gameObject.SetActive(false);
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x00043869 File Offset: 0x00041A69
	public void Activate()
	{
		this.m_Bendy.gameObject.SetActive(true);
		this.m_IsActive = true;
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x00043883 File Offset: 0x00041A83
	public void Deactivate()
	{
		this.m_IsComplete = true;
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0004388C File Offset: 0x00041A8C
	private void Update()
	{
		if (!this.m_IsActive)
		{
			return;
		}
		this.m_Bendy.transform.position = Vector3.MoveTowards(this.m_Bendy.transform.position, this.m_BendyPaths[this.m_CurrentPathIdex].m_EndPoint.position, this.m_BendySpeed * Time.deltaTime);
		if (!this.m_PathEndParticlesFired)
		{
			if (Vector3.Distance(this.m_Bendy.position, this.m_BendyPaths[this.m_CurrentPathIdex].m_EndPoint.position) < 22f)
			{
				this.m_BendyPaths[this.m_CurrentPathIdex].ActivateEndParticles();
				this.m_PathEndParticlesFired = true;
			}
		}
		else if (Vector3.Distance(this.m_Bendy.position, this.m_BendyPaths[this.m_CurrentPathIdex].m_EndPoint.position) <= 0f)
		{
			if (this.m_IsComplete)
			{
				this.m_IsActive = false;
				this.m_Bendy.gameObject.SetActive(false);
				return;
			}
			this.m_CurrentPathIdex++;
			if (this.m_CurrentPathIdex == this.m_BendyPaths.Length)
			{
				this.m_CurrentPathIdex = 0;
			}
			this.m_PathEndParticlesFired = false;
			this.m_HasAttackedPlayer = false;
			this.m_BendyPaths[this.m_CurrentPathIdex].ActivateStartParticles();
			this.m_Bendy.transform.position = this.m_BendyPaths[this.m_CurrentPathIdex].m_StartPoint.position;
			this.m_Bendy.transform.rotation = this.m_BendyPaths[this.m_CurrentPathIdex].m_StartPoint.rotation;
			this.m_AudioSwitch.PlaySwitch("Roar_Voice");
		}
		if (Physics.CheckSphere(this.m_Bendy.position, 6f, LayerMask.GetMask(new string[] { "Player" })) && !this.m_HasAttackedPlayer)
		{
			this.AttackTarget();
			this.m_HasAttackedPlayer = true;
		}
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x00043A78 File Offset: 0x00041C78
	public void ApplyShake(float shakePower = 0.5f)
	{
		float num = Vector3.Distance(this.m_Bendy.position, GameManager.Instance.Player.transform.position) / this.m_CameraShakeDistance;
		num = 1f - Mathf.Clamp01(num);
		GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(0.5f, shakePower * num, 15, 90f, false, true).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x00043B38 File Offset: 0x00041D38
	public void AttackTarget()
	{
		for (int i = 0; i < 5; i++)
		{
			GameManager.Instance.ShowHurtBorder(true);
		}
		GameManager.Instance.ShowHurtBorder(false);
		S13AudioManager.Instance.InvokeEvent("evt_player_hit_by_boris", 0f);
	}

	// Token: 0x04000979 RID: 2425
	[SerializeField]
	private CH5BeastBendyInkPortal[] m_BendyPaths;

	// Token: 0x0400097A RID: 2426
	[SerializeField]
	private Transform m_Bendy;

	// Token: 0x0400097B RID: 2427
	[SerializeField]
	private float m_BendySpeed;

	// Token: 0x0400097C RID: 2428
	[SerializeField]
	private float m_CameraShakeDistance = 30f;

	// Token: 0x0400097D RID: 2429
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x0400097E RID: 2430
	[SerializeField]
	private AnimationClip m_Anim_Charge;

	// Token: 0x0400097F RID: 2431
	private int m_CurrentPathIdex;

	// Token: 0x04000980 RID: 2432
	private bool m_PathEndParticlesFired;

	// Token: 0x04000981 RID: 2433
	private bool m_HasAttackedPlayer;

	// Token: 0x04000982 RID: 2434
	private bool m_IsActive;

	// Token: 0x04000983 RID: 2435
	private bool m_IsComplete;

	// Token: 0x04000984 RID: 2436
	private S13AnimationSwitch m_AudioSwitch;
}
