using System;
using System.Collections;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class BoatAudioControl : TMGMonoBehaviour
{
	// Token: 0x06000298 RID: 664 RVA: 0x0000EE81 File Offset: 0x0000D081
	public override void Init()
	{
		if (this.m_boatSwitch == null)
		{
			this.m_boatSwitch = base.GetComponent<S13Switch>();
		}
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0000EE9D File Offset: 0x0000D09D
	public override void InitOnComplete()
	{
		if (this.m_boatSwitch == null)
		{
			Debug.LogError("S13Switch not found by BoatAudioControl");
		}
	}

	// Token: 0x0600029A RID: 666 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
	public void EngineOn()
	{
		base.StopAllCoroutines();
		this.m_boatSwitch.Stop("engine_idle_loop");
		this.m_boatSwitch.Stop("engine_stop");
		this.m_boatSwitch.Play("control_start");
		this.PlayAudioDelayed("engine_start", this.engineStartPlayDelay);
		this.PlayAudioDelayed("engine_idle_loop", this.engineIdlePlayDelay);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000EF20 File Offset: 0x0000D120
	public void EngineOff()
	{
		base.StopAllCoroutines();
		this.m_boatSwitch.Stop("engine_start");
		this.m_boatSwitch.Play("control_stop");
		this.PlayAudioDelayed("engine_stop", this.engineStopPlayDelay);
		this.StopAudioDelayed("engine_work_loop", this.engineWorkStopDelay);
		this.StopAudioDelayed("engine_idle_loop", this.engineIdleStopDelay);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0000EF88 File Offset: 0x0000D188
	public void ThrottleOn()
	{
		base.StopAllCoroutines();
		this.m_boatSwitch.Stop("engine_work_off");
		this.m_boatSwitch.Play("control_forward");
		this.PlayAudioDelayed("engine_work_on", this.engineWorkOnPlayDelay);
		this.StopAudioDelayed("engine_idle_loop", this.engineIdleLoopStopDelay);
		this.PlayAudioDelayed("engine_work_loop", this.engineWorkLoopPlayDelay);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x0000EFF0 File Offset: 0x0000D1F0
	public void ThrottleOff()
	{
		base.StopAllCoroutines();
		this.m_boatSwitch.Play("control_back");
		this.PlayAudioDelayed("engine_work_off", this.engineWorkOffPlayDelay);
		this.StopAudioDelayed("engine_work_loop", this.engineWorkLoopStopDelay);
		this.PlayAudioDelayed("engine_idle_loop", this.engineIdleLoopPlayDelay);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x0000F048 File Offset: 0x0000D248
	private void PlayAudioDelayed(string soundId, float delayTime)
	{
		this.m_delayCoroutine = S13AudioUtil.WaitForDuration(delayTime, true, delegate
		{
			this.m_boatSwitch.Play(soundId);
		});
		base.StartCoroutine(this.m_delayCoroutine);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x0000F090 File Offset: 0x0000D290
	private void StopAudioDelayed(string soundId, float delayTime)
	{
		this.m_delayCoroutine = S13AudioUtil.WaitForDuration(delayTime, true, delegate
		{
			this.m_boatSwitch.Stop(soundId);
		});
		base.StartCoroutine(this.m_delayCoroutine);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x0000F0D7 File Offset: 0x0000D2D7
	protected override void OnDisposed()
	{
		this.m_boatSwitch = null;
		this.m_delayCoroutine = null;
	}

	// Token: 0x040001E2 RID: 482
	[SerializeField]
	private S13Switch m_boatSwitch;

	// Token: 0x040001E3 RID: 483
	[Space]
	[Header("EngineOn")]
	public float engineStartPlayDelay = 0.3f;

	// Token: 0x040001E4 RID: 484
	public float engineIdlePlayDelay = 4.1f;

	// Token: 0x040001E5 RID: 485
	[Space]
	[Header("EngineOff")]
	public float engineStopPlayDelay = 0.3f;

	// Token: 0x040001E6 RID: 486
	public float engineWorkStopDelay = 0.6f;

	// Token: 0x040001E7 RID: 487
	public float engineIdleStopDelay = 0.6f;

	// Token: 0x040001E8 RID: 488
	[Space]
	[Header("ThrottleOn")]
	public float engineWorkOnPlayDelay = 0.3f;

	// Token: 0x040001E9 RID: 489
	public float engineWorkLoopPlayDelay = 1.9f;

	// Token: 0x040001EA RID: 490
	public float engineIdleLoopStopDelay = 0.6f;

	// Token: 0x040001EB RID: 491
	[Space]
	[Header("ThrottleOff")]
	public float engineWorkOffPlayDelay = 0.3f;

	// Token: 0x040001EC RID: 492
	public float engineIdleLoopPlayDelay = 1.4f;

	// Token: 0x040001ED RID: 493
	public float engineWorkLoopStopDelay = 0.6f;

	// Token: 0x040001EE RID: 494
	private IEnumerator m_delayCoroutine;
}
