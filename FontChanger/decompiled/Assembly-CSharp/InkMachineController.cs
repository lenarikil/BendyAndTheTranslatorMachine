using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020001CD RID: 461
public class InkMachineController : TMGMonoBehaviour
{
	// Token: 0x060013D8 RID: 5080 RVA: 0x0006CD1D File Offset: 0x0006AF1D
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_StressPipesClip = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/SFX/SFX_Pipes_Stress_01");
		this.m_ActiveGameObjects.SetActive(false);
		this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x0006CD5C File Offset: 0x0006AF5C
	public void ShowSteam()
	{
		S13AudioManager.Instance.PlayAudio("sfx_bert_steam_bursts");
		for (int i = 0; i < this.m_SteamJets.Count; i++)
		{
			this.m_SteamJets[i].Play();
		}
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x0006CDA0 File Offset: 0x0006AFA0
	public void TurnOn()
	{
		GameManager.Instance.AudioManager.Play(this.m_StressPipesClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_InkMachine.Activate();
		this.m_AudioSwitch.Play("run");
		this.m_AudioSwitch.Play("flow");
		this.m_InkMachine.transform.DOLocalMoveY(0.15f, 0.5f, false).SetRelative<Tweener>().SetEase(Ease.InOutQuad)
			.SetLoops(-1, LoopType.Yoyo);
		this.m_Chains.DOLocalMoveY(-0.15f, 0.5f, false).SetRelative<Tweener>().SetEase(Ease.InOutQuad)
			.SetLoops(-1, LoopType.Yoyo);
		this.m_ActiveGameObjects.SetActive(true);
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x0006CE54 File Offset: 0x0006B054
	public void TurnOff()
	{
		this.m_InkMachine.transform.DOKill(false);
		this.m_Chains.DOKill(false);
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x0006CE75 File Offset: 0x0006B075
	protected override void OnDisposed()
	{
		this.TurnOff();
		this.m_StressPipesClip = null;
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x040012AE RID: 4782
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_ActiveGameObjects;

	// Token: 0x040012AF RID: 4783
	[Header("Transforms")]
	[SerializeField]
	private InkMachineRunningController m_InkMachine;

	// Token: 0x040012B0 RID: 4784
	[SerializeField]
	private Transform m_Chains;

	// Token: 0x040012B1 RID: 4785
	[Header("Particles")]
	[SerializeField]
	private List<ParticleSystem> m_SteamJets;

	// Token: 0x040012B2 RID: 4786
	[Header("Audio")]
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x040012B3 RID: 4787
	private S13Switch m_AudioSwitch;

	// Token: 0x040012B4 RID: 4788
	private AudioClip m_StressPipesClip;

	// Token: 0x040012B5 RID: 4789
	private bool m_IsInkMachineActive;
}
