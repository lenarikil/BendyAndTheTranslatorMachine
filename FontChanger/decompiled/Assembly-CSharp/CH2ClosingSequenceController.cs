using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000060 RID: 96
public class CH2ClosingSequenceController : BaseController
{
	// Token: 0x060003D3 RID: 979 RVA: 0x00017500 File Offset: 0x00015700
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BorisFootstepClips = GameManager.Instance.GetAudioClips("Audio/SFX/Footsteps/Boris/Wood");
		this.m_HenryClip15 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_15");
		this.m_HenryClip16 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_16");
		this.m_CanKickClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Can_Roll_slow_01");
		this.m_HorrorCueClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_Horror_Cue_02");
		this.m_WhooshClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_HUD_whoosh_01");
		this.m_Boris = GameManager.Instance.CharacterManager.Boris;
		this.m_FinalTrigger.SetActive(false);
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x000175B2 File Offset: 0x000157B2
	public override void Activate()
	{
		this.m_FinalTrigger.OnEnter += this.HandleFinalTriggerOnEnter;
		this.m_FinalTrigger.SetActive(true);
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x000175D8 File Offset: 0x000157D8
	private void HandleFinalTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FinalTrigger.OnEnter -= this.HandleFinalTriggerOnEnter;
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.LockPause();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.Player.SetLock(true, false);
		GameManager.Instance.Player.HeadContainer.DOLookAt(this.m_FinalLookAt.position, 2f, AxisConstraint.None, null).SetEase(Ease.InOutQuad);
		GameManager.Instance.AudioManager.Play(this.m_CanKickClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.DOSequence().OnComplete(new TweenCallback(this.SequenceOnComplete));
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00017698 File Offset: 0x00015898
	private Sequence DOSequence()
	{
		this.ResetSequence();
		float num = 0f;
		this.m_Sequence.Insert(0f, this.m_Can.DOMove(this.m_CanEndPos.position, 3.5f, false).SetEase(Ease.Linear));
		this.m_Sequence.Insert(0f, this.m_Can.DOLocalRotate(new Vector3(0f, 2160f, 0f), 3.5f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		num += 1.5f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_HorrorCueClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		return this.m_Sequence;
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00017747 File Offset: 0x00015947
	private void SequenceOnComplete()
	{
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip15, "DIACH2/DIA_CH2_HENRY_15", false)).OnComplete += this.HandleDialogueOnComplete;
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00017778 File Offset: 0x00015978
	private void HandleDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleDialogueOnComplete;
		this.m_Boris.EnableWaypointPathing();
		this.m_Boris.OnWaypointComplete += this.HandleBorisOnWaypointComplete;
		this.m_Boris.UpdateWaypointList(this.m_WaypointList.Waypoints, false);
		this.DOBorisSequence();
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x000177DC File Offset: 0x000159DC
	private void HandleBorisOnWaypointComplete(object sender, EventArgs e)
	{
		this.m_Boris.OnWaypointComplete -= this.HandleBorisOnWaypointComplete;
		this.m_WaypointList.Dispose();
		this.m_Boris.StopWaypointPathing();
		this.m_Sequence.Kill(false);
		this.DOFinalSequence().OnComplete(new TweenCallback(base.SendOnComplete));
	}

	// Token: 0x060003DA RID: 986 RVA: 0x0001783C File Offset: 0x00015A3C
	private Sequence DOBorisSequence()
	{
		this.ResetSequence();
		for (int i = 0; i < 20; i++)
		{
			this.m_Sequence.InsertCallback(0.6666667f * (float)i, new TweenCallback(this.PlayFootStepAudio));
		}
		return this.m_Sequence;
	}

	// Token: 0x060003DB RID: 987 RVA: 0x00017884 File Offset: 0x00015A84
	private Sequence DOFinalSequence()
	{
		this.ResetSequence();
		float num = 1f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_WhooshClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
		});
		num += 2f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip16, "DIACH2/DIA_CH2_HENRY_16", false));
		});
		num += this.m_HenryClip16.length + 0.5f;
		this.m_Sequence.InsertCallback(num, delegate
		{
		});
		return this.m_Sequence;
	}

	// Token: 0x060003DC RID: 988 RVA: 0x0001794C File Offset: 0x00015B4C
	private void PlayFootStepAudio()
	{
		if (this.m_BorisFootstepClips == null || this.m_BorisFootstepClips.Length == 0)
		{
			return;
		}
		int num = Random.Range(0, this.m_BorisFootstepClips.Length);
		AudioClip audioClip = this.m_BorisFootstepClips[num];
		GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_BorisFootstepClips[num] = this.m_BorisFootstepClips[0];
		this.m_BorisFootstepClips[0] = audioClip;
	}

	// Token: 0x060003DD RID: 989 RVA: 0x000179B0 File Offset: 0x00015BB0
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x060003DE RID: 990 RVA: 0x000179C3 File Offset: 0x00015BC3
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060003DF RID: 991 RVA: 0x000179E0 File Offset: 0x00015BE0
	protected override void OnDisposed()
	{
		this.KillSequence();
		if (this.m_FinalTrigger)
		{
			this.m_FinalTrigger.OnEnter -= this.HandleFinalTriggerOnEnter;
		}
		this.m_BorisFootstepClips = null;
		this.m_CanKickClip = null;
		this.m_HorrorCueClip = null;
		this.m_HenryClip15 = null;
		this.m_HenryClip16 = null;
		this.m_WhooshClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000337 RID: 823
	[Header("< END >")]
	[SerializeField]
	private Transform m_FinalLookAt;

	// Token: 0x04000338 RID: 824
	[SerializeField]
	private Transform m_BorisEndPos;

	// Token: 0x04000339 RID: 825
	[SerializeField]
	private Transform m_FinalRot;

	// Token: 0x0400033A RID: 826
	[SerializeField]
	private Transform m_BorisNeck;

	// Token: 0x0400033B RID: 827
	[SerializeField]
	private Transform m_Can;

	// Token: 0x0400033C RID: 828
	[SerializeField]
	private Transform m_CanEndPos;

	// Token: 0x0400033D RID: 829
	[SerializeField]
	private EventTrigger m_FinalTrigger;

	// Token: 0x0400033E RID: 830
	[SerializeField]
	private BorisAi m_Boris;

	// Token: 0x0400033F RID: 831
	[SerializeField]
	private WaypointList m_WaypointList;

	// Token: 0x04000340 RID: 832
	private Sequence m_Sequence;

	// Token: 0x04000341 RID: 833
	private AudioClip[] m_BorisFootstepClips;

	// Token: 0x04000342 RID: 834
	private AudioClip m_CanKickClip;

	// Token: 0x04000343 RID: 835
	private AudioClip m_HorrorCueClip;

	// Token: 0x04000344 RID: 836
	private AudioClip m_HenryClip15;

	// Token: 0x04000345 RID: 837
	private AudioClip m_HenryClip16;

	// Token: 0x04000346 RID: 838
	private AudioClip m_WhooshClip;
}
