using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x02000068 RID: 104
public class CH2OpeningSequenceController : BaseController
{
	// Token: 0x0600042E RID: 1070 RVA: 0x00019B7C File Offset: 0x00017D7C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_TitleMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_Chapter_Two_Title");
		this.m_RingingEarsClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Ringing_Ears_01");
		this.m_StandUpClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Stand_Up_Player_01");
		this.m_HenryClip01 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_01");
		this.m_HenryClip02 = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_02");
		this.m_HenryClipGetUp = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Henry/DIA_CH2_HENRY_GET_UP");
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00019C10 File Offset: 0x00017E10
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.RitualObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_GameCam = GameManager.Instance.GameCamera;
		this.m_GameCamTransform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_GameCamTransform.position = this.m_StartPosition.position;
		this.m_GameCamTransform.eulerAngles = this.m_StartPosition.eulerAngles;
		if (this.m_GameCam.DoF)
		{
			this.m_GameCam.UnityDOF.manualDOF = true;
			this.m_GameCam.UnityDOF.focalDistance = 0f;
		}
		this.DOOpeningSequence();
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00019CD0 File Offset: 0x00017ED0
	private void ForceComplete()
	{
		GameManager.Instance.Player.transform.position = GameManager.Instance.GameData.CurrentSaveFile.CH2Data.PlayerPosition.GetVector();
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(GameManager.Instance.GameData.CurrentSaveFile.CH2Data.PlayerRotation.GetVector()));
		GameManager.Instance.HideScreenBlocker(0.1f, 0.5f, null);
		GameManager.Instance.ShowCrosshair();
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetInteraction(true);
		GameManager.Instance.Player.SetCameraSway(true);
		base.SendOnComplete();
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00019DA4 File Offset: 0x00017FA4
	private Sequence DOOpeningSequence()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 1f;
		float duration = 1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_TitleMusicClip, AudioObjectType.MUSIC, 0, false);
			GameManager.Instance.ShowHurtBorder(true);
		});
		num += 5f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowChapterTitle("MENU/CH2_LABEL", "MENU/CH2_TITLE", false);
		});
		num += 2f;
		for (int i = 0; i < 4; i++)
		{
			sequence.InsertCallback(num, delegate
			{
				GameManager.Instance.ShowHurtBorder(true);
			});
		}
		sequence.InsertCallback(num, new TweenCallback(this.PlayIntroDialogue_01));
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(duration, 0f, null);
		});
		num += duration;
		duration = 0.5f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowScreenBlocker(duration, 0f, null);
		});
		num += duration + 0.75f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(duration, 0f, null);
		});
		num += duration + 0.25f;
		if (this.m_GameCam.DoF)
		{
			this.m_GameCam.UnityDOF.manualDOF = true;
			float distance = this.m_GameCam.UnityDOF.focalDistance;
			sequence.Insert(num, DOTween.To(() => distance, delegate(float value)
			{
				distance = value;
			}, 5f, 2f).SetEase(Ease.Linear).OnUpdate(delegate
			{
				this.m_GameCam.UnityDOF.focalDistance = distance;
			}));
		}
		num += 1.5f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowScreenBlocker(0.5f, 0f, null);
		});
		num += 0.6f;
		if (this.m_GameCam.DoF)
		{
			sequence.InsertCallback(num, delegate
			{
				this.m_GameCam.UnityDOF.manualDOF = false;
			});
		}
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(0.5f, 0f, null);
		});
		return sequence;
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00019FE8 File Offset: 0x000181E8
	private Sequence DOGetUpSequence()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 1f;
		sequence.InsertCallback(num, delegate
		{
			this.m_GameCam.Camera.transform.SetParent(GameManager.Instance.Player.CameraParent);
		});
		sequence.InsertCallback(num += 0.5f, new TweenCallback(this.PlayIntroDialogue_02));
		sequence.Insert(num, this.m_GameCamTransform.DOMove(this.m_KneelPosition.position, 1.5f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_GameCamTransform.DORotate(this.m_KneelPosition.eulerAngles, 1.5f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 2.1f;
		sequence.Insert(num, this.m_GameCamTransform.DOMove(GameManager.Instance.Player.HeadContainer.position, 2f, false).SetEase(this.m_KneelCurve));
		sequence.Insert(num, this.m_GameCamTransform.DORotate(GameManager.Instance.Player.transform.eulerAngles, 2f, RotateMode.Fast).SetEase(this.m_KneelCurve));
		return sequence;
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x0001A0FC File Offset: 0x000182FC
	private void PlayIntroDialogue_01()
	{
		GameManager.Instance.AudioManager.Play(this.m_RingingEarsClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip01, "DIACH2/DIA_CH2_HENRY_01", true)).OnComplete += delegate(object sender, EventArgs e)
		{
			this.DOGetUpSequence().OnComplete(new TweenCallback(this.GetUpSequenceOnComplete));
		};
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x0001A150 File Offset: 0x00018350
	private void GetUpSequenceOnComplete()
	{
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		this.PlayIntroDialogue_03();
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetInteraction(true);
		GameManager.Instance.Player.SetCameraSway(true);
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x0001A1AD File Offset: 0x000183AD
	private void PlayIntroDialogue_02()
	{
		GameManager.Instance.AudioManager.Play(this.m_StandUpClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClipGetUp, "", true));
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x0001A1E4 File Offset: 0x000183E4
	private void PlayIntroDialogue_03()
	{
		GameManager.Instance.ShowCrosshair();
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip02, "DIACH2/DIA_CH2_HENRY_02", true)).OnComplete += delegate(object sender, EventArgs e)
		{
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_NEW_EXIT", "OBJECTIVES/CH2_OBJECTIVE_NEW_EXIT_TIP", 4f, false, 0f));
		};
		base.SendOnComplete();
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x0001A240 File Offset: 0x00018440
	protected override void OnDisposed()
	{
		this.m_GameCam = null;
		this.m_GameCamTransform = null;
		this.m_TitleMusicClip = null;
		this.m_RingingEarsClip = null;
		this.m_StandUpClip = null;
		this.m_HenryClip01 = null;
		this.m_HenryClip02 = null;
		this.m_HenryClipGetUp = null;
		base.OnDisposed();
	}

	// Token: 0x0400039A RID: 922
	[Header("< START >")]
	[SerializeField]
	private Transform m_StartPosition;

	// Token: 0x0400039B RID: 923
	[SerializeField]
	private Transform m_KneelPosition;

	// Token: 0x0400039C RID: 924
	[SerializeField]
	private AnimationCurve m_KneelCurve;

	// Token: 0x0400039D RID: 925
	private GameCamera m_GameCam;

	// Token: 0x0400039E RID: 926
	private Transform m_GameCamTransform;

	// Token: 0x0400039F RID: 927
	private AudioClip m_TitleMusicClip;

	// Token: 0x040003A0 RID: 928
	private AudioClip m_RingingEarsClip;

	// Token: 0x040003A1 RID: 929
	private AudioClip m_StandUpClip;

	// Token: 0x040003A2 RID: 930
	private AudioClip m_HenryClip01;

	// Token: 0x040003A3 RID: 931
	private AudioClip m_HenryClip02;

	// Token: 0x040003A4 RID: 932
	private AudioClip m_HenryClipGetUp;
}
