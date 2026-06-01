using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000220 RID: 544
public class VisionEffectController : TMGMonoBehaviour
{
	// Token: 0x140000B1 RID: 177
	// (add) Token: 0x0600169F RID: 5791 RVA: 0x000798A4 File Offset: 0x00077AA4
	// (remove) Token: 0x060016A0 RID: 5792 RVA: 0x000798DC File Offset: 0x00077ADC
	public event EventHandler OnStart;

	// Token: 0x140000B2 RID: 178
	// (add) Token: 0x060016A1 RID: 5793 RVA: 0x00079914 File Offset: 0x00077B14
	// (remove) Token: 0x060016A2 RID: 5794 RVA: 0x0007994C File Offset: 0x00077B4C
	public event EventHandler OnStop;

	// Token: 0x060016A3 RID: 5795 RVA: 0x00079981 File Offset: 0x00077B81
	public override void Init()
	{
		base.Init();
		this.PostProcessScript = base.GetComponent<AmplifyPostProcess>();
		this.DisableVisionEffect();
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x0007999C File Offset: 0x00077B9C
	public void BeginEffect(bool isDeath = false)
	{
		this.ResetSequence();
		float num = 0f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.EnableVisionEffect));
		num += 0.5f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.SendOnStart));
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.LoopVisionEffect));
		S13AudioManager.Instance.InvokeEvent(isDeath ? "evt_deathtunnel_start" : "evt_horror_vision_start", 0f);
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x00079A28 File Offset: 0x00077C28
	public void EndEffect(bool isDeath = false)
	{
		this.ResetSequence();
		float num = 0.5f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.EnableVisionEffect));
		num += 0.5f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.SendOnStop));
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.DisableVisionEffect));
		S13AudioManager.Instance.InvokeEvent(isDeath ? "evt_deathtunnel_stop" : "evt_horror_vision_stop", 0f);
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x00079AB2 File Offset: 0x00077CB2
	private void LoopVisionEffect()
	{
		this.SetVisionEffect(1);
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x00079ABB File Offset: 0x00077CBB
	private void EnableVisionEffect()
	{
		this.SetVisionEffect(2);
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x00079AC4 File Offset: 0x00077CC4
	private void DisableVisionEffect()
	{
		this.SetVisionEffect(0);
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x00079ACD File Offset: 0x00077CCD
	private void SetVisionEffect(int visionMode)
	{
		this.VisionMaterial.SetFloat("_EffectMode", (float)visionMode);
		if (visionMode == 0)
		{
			this.PostProcessScript.enabled = false;
			return;
		}
		this.PostProcessScript.enabled = true;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x00079AFD File Offset: 0x00077CFD
	private void Update()
	{
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x00079AFF File Offset: 0x00077CFF
	private void SendOnStart()
	{
		this.OnStart.Send(this);
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x00079B0D File Offset: 0x00077D0D
	private void SendOnStop()
	{
		this.OnStop.Send(this);
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x00079B1B File Offset: 0x00077D1B
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x00079B2E File Offset: 0x00077D2E
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x00079B4B File Offset: 0x00077D4B
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.OnStart = null;
		this.OnStop = null;
		base.OnDisposed();
	}

	// Token: 0x040014DA RID: 5338
	private const string VISION_EFFECT_MODE = "_EffectMode";

	// Token: 0x040014DB RID: 5339
	[SerializeField]
	private AmplifyPostProcess PostProcessScript;

	// Token: 0x040014DC RID: 5340
	[SerializeField]
	private Material VisionMaterial;

	// Token: 0x040014DD RID: 5341
	private float EffectValue;

	// Token: 0x040014DE RID: 5342
	private bool Dev_Toggle;

	// Token: 0x040014DF RID: 5343
	private Sequence m_Sequence;
}
