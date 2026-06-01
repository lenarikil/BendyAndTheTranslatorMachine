using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000107 RID: 263
public class CH5PowerStation : TMGMonoBehaviour
{
	// Token: 0x14000056 RID: 86
	// (add) Token: 0x06000CC5 RID: 3269 RVA: 0x0004FF84 File Offset: 0x0004E184
	// (remove) Token: 0x06000CC6 RID: 3270 RVA: 0x0004FFBC File Offset: 0x0004E1BC
	public event EventHandler OnStartUpComplete;

	// Token: 0x14000057 RID: 87
	// (add) Token: 0x06000CC7 RID: 3271 RVA: 0x0004FFF4 File Offset: 0x0004E1F4
	// (remove) Token: 0x06000CC8 RID: 3272 RVA: 0x0005002C File Offset: 0x0004E22C
	public event EventHandler OnPowerShutDown;

	// Token: 0x06000CC9 RID: 3273 RVA: 0x00050064 File Offset: 0x0004E264
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Valve.SetActive(false);
		for (int i = 0; i < this.m_Lights.Length; i++)
		{
			this.m_Lights[i].TurnOff();
			this.m_Lights[i].gameObject.SetActive(false);
		}
		this.m_ValveClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_01");
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x000500CB File Offset: 0x0004E2CB
	public void Activate()
	{
		this.m_Valve.OnInteracted += this.HandleValveOnInteracted;
		this.m_Valve.SetActive(true);
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x000500F0 File Offset: 0x0004E2F0
	private void HandleValveOnInteracted(object sender, EventArgs e)
	{
		this.m_Valve.OnInteracted -= this.HandleValveOnInteracted;
		this.m_Valve.AllowShimmer(false);
		this.m_Valve.ForceRemoveEffects();
		GameManager.Instance.Player.SetLockedMovement(true);
		GameManager.Instance.AudioManager.Play(this.m_ValveClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Valve.transform.DOLocalRotate(new Vector3(0f, 0f, 360f), 1.5f, RotateMode.LocalAxisAdd).OnComplete(new TweenCallback(this.ValveOnComplete));
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x00050190 File Offset: 0x0004E390
	private void ValveOnComplete()
	{
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		Sequence sequence = DOTween.Sequence();
		for (int i = 0; i < this.m_Lights.Length; i++)
		{
			LightFlicker light = this.m_Lights[i];
			sequence.InsertCallback(0.5f + 0.25f * (float)i, delegate
			{
				light.gameObject.SetActive(true);
			});
		}
		sequence.Insert(0.1f, transform.DOLookAt(this.m_Lights[1].transform.position, 1f, AxisConstraint.None, null).SetEase(Ease.InOutQuad));
		sequence.OnComplete(new TweenCallback(this.StartUpOnComplete));
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x00050248 File Offset: 0x0004E448
	private void StartUpOnComplete()
	{
		this.OnStartUpComplete.Send(this);
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x00050256 File Offset: 0x0004E456
	public void PowerDown()
	{
		this.m_Lights[this.m_LightCount].TurnOn();
		this.m_LightCount++;
		if (this.m_LightCount >= this.m_Lights.Length)
		{
			this.OnPowerShutDown.Send(this);
			return;
		}
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x00050295 File Offset: 0x0004E495
	protected override void OnDisposed()
	{
		this.OnStartUpComplete = null;
		base.OnDisposed();
	}

	// Token: 0x04000B4F RID: 2895
	[SerializeField]
	private Interactable m_Valve;

	// Token: 0x04000B50 RID: 2896
	[SerializeField]
	private LightFlicker[] m_Lights;

	// Token: 0x04000B51 RID: 2897
	private AudioClip m_ValveClip;

	// Token: 0x04000B52 RID: 2898
	private int m_LightCount;
}
