using System;
using Ai;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class CH2CSmasherController : TMGMonoBehaviour
{
	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x060003E4 RID: 996 RVA: 0x00017AA3 File Offset: 0x00015CA3
	// (set) Token: 0x060003E5 RID: 997 RVA: 0x00017AAB File Offset: 0x00015CAB
	public bool IsDown { get; private set; }

	// Token: 0x060003E6 RID: 998 RVA: 0x00017AB4 File Offset: 0x00015CB4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Lever.Disable();
		this.m_LeverUp.Disable();
		this.IsDown = true;
		this.m_Lever.SetSingleInteraction(false);
		this.m_Lever.Activate(true);
		this.m_Lever.OnComplete += this.HandleLeverOnComplete;
		this.m_LeverUp.SetSingleInteraction(false);
		this.m_LeverUp.OnComplete += this.HandleLeverUpOnComplete;
		this.m_LeverUp.Activate(false);
		this.m_RumbleClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Rumble_Loop_01");
		this.m_Smasher.transform.position = this.m_BottomLocation.position;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InternecionValue == 414)
		{
			this.m_MinerHat.SetActive(true);
		}
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x00017BA0 File Offset: 0x00015DA0
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		this.IsDown = true;
		Sequence sequence = DOTween.Sequence();
		float num = 0.5f;
		if (this.m_SewerController != null && this.m_SewerController.m_CanKillJack)
		{
			sequence.InsertCallback(0.75f, new TweenCallback(this.m_SewerController.KillJack));
			this.m_SewerController = null;
		}
		sequence.InsertCallback(0.75f, delegate
		{
			this.m_Particles.Emit(30);
			Collider[] array = Physics.OverlapSphere(this.m_BottomLocation.position, 3.5f, LayerMask.GetMask(new string[] { "Ai" }));
			for (int i = 0; i < array.Length; i++)
			{
				BaseAiController component = array[i].GetComponent<BaseAiController>();
				if (component)
				{
					if (this.m_SearcherB && component.transform == this.m_SearcherB)
					{
						GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InternecionValue = 414;
						GameManager.Instance.GameData.CurrentSaveFile.Internecions[1] = 4;
						GameManager.Instance.GameDataManager.Save(true, false);
						this.m_MinerHat.SetActive(true);
						GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
						DOTween.Sequence().InsertCallback(1f, delegate
						{
							GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
						});
						this.m_RumbleAudio = GameManager.Instance.AudioManager.Play(this.m_RumbleClip, AudioObjectType.SOUND_EFFECT, -1, false);
						GameManager.Instance.GameCamera.transform.DOShakePosition(5f, 0.1f, 15, 90f, false, false).OnComplete(new TweenCallback(this.ScreenRumbleOnComplete));
					}
					component.Dispose();
				}
			}
		});
		S13AudioManager.Instance.InvokeEvent("evt_sewer_puzzle_winch_down", 0f);
		sequence.Insert(num, this.m_Smasher.DOMove(this.m_BottomLocation.position, 1f, false).SetEase(Ease.OutBounce));
		sequence.OnComplete(new TweenCallback(this.SmasherDownOnComplete));
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00017C6C File Offset: 0x00015E6C
	private void ScreenRumbleOnComplete()
	{
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOLocalMove(Vector3.zero, 0.5f, false);
		this.m_RumbleAudio.AudioSource.DOFade(0f, 1f).OnComplete(delegate
		{
			if (this.m_RumbleAudio != null)
			{
				this.m_RumbleAudio.Clear();
				this.m_RumbleAudio = null;
			}
		});
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00017CDB File Offset: 0x00015EDB
	private void SmasherDownOnComplete()
	{
		this.m_LeverUp.DOReset();
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x00017CE8 File Offset: 0x00015EE8
	private void HandleLeverUpOnComplete(object sender, EventArgs e)
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0.5f;
		S13AudioManager.Instance.InvokeEvent("evt_sewer_puzzle_winch_up_start", 0f);
		sequence.Insert(num, this.m_Smasher.DOMove(this.m_TopLocation.position, 8f, false).SetEase(Ease.InQuad));
		sequence.OnComplete(new TweenCallback(this.SmasherUpOnComplete));
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00017D50 File Offset: 0x00015F50
	private void SmasherUpOnComplete()
	{
		this.m_Lever.DOReset();
		this.IsDown = false;
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00017D64 File Offset: 0x00015F64
	protected override void OnDisposed()
	{
		if (this.m_Lever)
		{
			this.m_Lever.OnComplete -= this.HandleLeverOnComplete;
		}
		if (this.m_LeverUp)
		{
			this.m_LeverUp.OnComplete -= this.HandleLeverOnComplete;
		}
		base.OnDisposed();
	}

	// Token: 0x04000347 RID: 839
	[SerializeField]
	private CH2SewerController m_SewerController;

	// Token: 0x04000348 RID: 840
	[SerializeField]
	private Transform m_Smasher;

	// Token: 0x04000349 RID: 841
	[SerializeField]
	private CH3LeverLight m_Lever;

	// Token: 0x0400034A RID: 842
	[SerializeField]
	private CH3LeverLight m_LeverUp;

	// Token: 0x0400034B RID: 843
	[SerializeField]
	private Transform m_TopLocation;

	// Token: 0x0400034C RID: 844
	[SerializeField]
	private Transform m_BottomLocation;

	// Token: 0x0400034D RID: 845
	[SerializeField]
	private ParticleSystem m_Particles;

	// Token: 0x0400034E RID: 846
	[SerializeField]
	private Transform m_SearcherB;

	// Token: 0x0400034F RID: 847
	[SerializeField]
	private GameObject m_MinerHat;

	// Token: 0x04000350 RID: 848
	private AudioClip m_RumbleClip;

	// Token: 0x04000351 RID: 849
	private AudioObject m_RumbleAudio;
}
