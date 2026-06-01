using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000F2 RID: 242
public class CH5ThroneRoom : BaseController
{
	// Token: 0x06000B9A RID: 2970 RVA: 0x00049B54 File Offset: 0x00047D54
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		AnimationEventUtil.AddAnimationEvent(ref this.m_CameraAnimator, this.m_CameraAnimation.name, "OnComplete", 920);
		this.m_Bendy.SetActive(false);
		this.m_JoeyClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/JoeyAudioLog");
		this.m_HenryClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/Henry/DIA_CH5_HENRY_THE_END");
		this.m_MusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_LegacyAndShame");
		this.m_BendyMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheBeastRevealed");
		this.m_WallSmashClip = GameManager.Instance.GetAudioClip("Audio/SFX/sfx_wall_smash");
		this.m_OnClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Turn_On_01");
		this.m_OffClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Turn_Off_01");
		this.m_RunningClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Run_01");
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00049C3C File Offset: 0x00047E3C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.ThroneRoomObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.ThroneRoomObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x00049C9D File Offset: 0x00047E9D
	private void InternalActivate()
	{
		this.m_AudioLog.OnInteracted += this.HandleAudioLogOnInteracted;
		this.m_AudioLog.SetActive(true);
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x00049CC4 File Offset: 0x00047EC4
	private void HandleAudioLogOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLog.OnInteracted -= this.HandleAudioLogOnInteracted;
		this.m_AudioLog.SetActive(false);
		this.m_AudioLog.ForceRemoveEffects();
		this.m_EntranceDoor.ForceClose();
		this.m_SideDoor.ForceOpen();
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.AudioManager.Play(this.m_MusicClip, AudioObjectType.MUSIC, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_OnClip, AudioObjectType.SOUND_EFFECT, 0, false);
		AudioObject runningClip = GameManager.Instance.AudioManager.Play(this.m_RunningClip, AudioObjectType.DIALOGUE, -1, false);
		float num = 0f;
		int num2 = this.m_JoeyClips.Length - 1;
		EventHandler <>9__3;
		for (int i = 0; i < this.m_JoeyClips.Length; i++)
		{
			AudioClip audioClip = this.m_JoeyClips[i];
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(audioClip, SubtitleConstants.DIA_CH5_JOEY_AUDIO_LOG[i], true));
			if (i == num2 - 1)
			{
				AudioObject audioObject2 = audioObject;
				EventHandler eventHandler;
				if ((eventHandler = <>9__3) == null)
				{
					eventHandler = (<>9__3 = delegate(object _sender, EventArgs _e)
					{
						GameManager.Instance.AudioManager.Play(this.m_HenryClip, AudioObjectType.DIALOGUE, 0, false);
					});
				}
				audioObject2.OnComplete += eventHandler;
			}
			if (i != 0 && i != num2 && i != num2 - 1 && i != num2 - 2 && i != num2 - 3)
			{
				num += audioClip.length;
			}
		}
		Transform freeRoamCamera = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.Player.GoToAndLookAt(this.m_PlayerEndLocation);
		GameManager.Instance.Player.SetLock(true, false);
		Sequence sequence = DOTween.Sequence();
		float num3 = 0f;
		float length = this.m_JoeyClips[0].length;
		sequence.Insert(num3, freeRoamCamera.DOMove(this.m_LookLocation.position, length, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num3, freeRoamCamera.DORotate(this.m_LookLocation.eulerAngles, length, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num3 += length;
		sequence.Insert(num3, freeRoamCamera.DORotate(new Vector3(0f, 360f, 0f), num, RotateMode.WorldAxisAdd).SetEase(Ease.InOutQuad));
		num3 += num;
		sequence.Insert(num3, freeRoamCamera.DOLookAt(this.m_Reel.position, this.m_JoeyClips[num2 - 3].length, AxisConstraint.None, null).SetEase(Ease.InOutQuad));
		num3 += this.m_JoeyClips[num2 - 3].length;
		sequence.InsertCallback(num3 - 0.01f, delegate
		{
			this.m_Reel.SetParent(freeRoamCamera);
		});
		sequence.Insert(num3, this.m_Reel.DOLocalMove(new Vector3(0f, -0.2f, 2f), this.m_JoeyClips[num2 - 2].length, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num3, this.m_Reel.DOLocalRotate(new Vector3(0f, -90f, -15f), this.m_JoeyClips[num2 - 2].length, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num3 += this.m_JoeyClips[num2 - 2].length;
		sequence.Insert(num3, this.m_Reel.DOLocalRotate(new Vector3(0f, 90f, 15f), this.m_JoeyClips[num2 - 1].length, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num3 += this.m_JoeyClips[num2 - 1].length + this.m_JoeyClips[num2].length;
		sequence.Insert(num3, this.m_Reel.DOLocalMove(new Vector3(0f, -3f, 0f), 0.5f, false).SetEase(Ease.InOutQuad));
		sequence.InsertCallback(num3, delegate
		{
			runningClip.Stop();
			this.m_Bendy.SetActive(true);
			GameManager.Instance.AudioManager.Play(this.m_OffClip, AudioObjectType.SOUND_EFFECT, 0, false);
			GameManager.Instance.AudioManager.Play(this.m_BendyMusicClip, AudioObjectType.MUSIC, 0, false);
			S13AudioManager.Instance.PlayAudio("sfx_beast_reveal_anim");
		});
		num3 += 0.25f;
		sequence.InsertCallback(num3, delegate
		{
			freeRoamCamera.SetParent(this.m_CameraParent);
			freeRoamCamera.DOLocalMove(Vector3.zero, 0.5f, false);
			freeRoamCamera.DOLocalRotate(new Vector3(0f, 90f, 90f), 0.5f, RotateMode.Fast);
		});
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x0004A0C8 File Offset: 0x000482C8
	private void ForceStart()
	{
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x0004A0CA File Offset: 0x000482CA
	private void ForceComplete()
	{
		this.m_Hole.SetActive(false);
		base.SendOnComplete();
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0004A0E0 File Offset: 0x000482E0
	public void RevealOnComplete()
	{
		this.m_Reel.gameObject.SetActive(false);
		this.m_Hole.SetActive(false);
		this.m_Bendy.SetActive(false);
		RenderSettings.ambientIntensity = 0.85f;
		GameManager.Instance.AudioManager.Play(this.m_WallSmashClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameCamera.FreeRoamCam.SetParent(null);
		GameManager.Instance.GameCamera.FreeRoamCam.DOMove(this.m_CameraEndLocation.position, 0.5f, false).SetEase(Ease.Linear);
		GameManager.Instance.GameCamera.FreeRoamCam.DORotate(this.m_CameraEndLocation.eulerAngles, 0.5f, RotateMode.Fast).SetEase(Ease.Linear);
		Sequence sequence = DOTween.Sequence();
		float num = 1.5f;
		sequence.Insert(num, GameManager.Instance.GameCamera.FreeRoamCam.DOMove(GameManager.Instance.Player.HeadContainer.position, 1.5f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, GameManager.Instance.GameCamera.FreeRoamCam.DORotate(GameManager.Instance.Player.HeadContainer.eulerAngles, 1.5f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 2.5f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
			GameManager.Instance.Player.SetLock(false, false);
			GameManager.Instance.ShowCrosshair();
		});
		base.SendOnComplete();
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x0004A260 File Offset: 0x00048460
	protected override void OnDisposed()
	{
		this.m_JoeyClips = null;
		this.m_HenryClip = null;
		this.m_MusicClip = null;
		this.m_BendyMusicClip = null;
		if (this.m_InkBeatObject)
		{
			this.m_InkBeatObject.Clear();
			this.m_InkBeatObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000A60 RID: 2656
	[SerializeField]
	private GenericDoorController m_EntranceDoor;

	// Token: 0x04000A61 RID: 2657
	[SerializeField]
	private GenericDoorController m_SideDoor;

	// Token: 0x04000A62 RID: 2658
	[SerializeField]
	private AudioLog m_AudioLog;

	// Token: 0x04000A63 RID: 2659
	[SerializeField]
	private Transform m_Reel;

	// Token: 0x04000A64 RID: 2660
	[SerializeField]
	private GameObject m_Bendy;

	// Token: 0x04000A65 RID: 2661
	[SerializeField]
	private Transform m_LookLocation;

	// Token: 0x04000A66 RID: 2662
	[SerializeField]
	private Transform m_CameraParent;

	// Token: 0x04000A67 RID: 2663
	[SerializeField]
	private AnimationClip m_CameraAnimation;

	// Token: 0x04000A68 RID: 2664
	[SerializeField]
	private Animator m_CameraAnimator;

	// Token: 0x04000A69 RID: 2665
	[SerializeField]
	private Transform m_CameraEndLocation;

	// Token: 0x04000A6A RID: 2666
	[SerializeField]
	private Transform m_PlayerEndLocation;

	// Token: 0x04000A6B RID: 2667
	[SerializeField]
	private GameObject m_Hole;

	// Token: 0x04000A6C RID: 2668
	private AudioClip m_MusicClip;

	// Token: 0x04000A6D RID: 2669
	private AudioClip m_BendyMusicClip;

	// Token: 0x04000A6E RID: 2670
	private AudioClip m_HenryClip;

	// Token: 0x04000A6F RID: 2671
	private AudioClip m_WallSmashClip;

	// Token: 0x04000A70 RID: 2672
	private AudioClip[] m_JoeyClips;

	// Token: 0x04000A71 RID: 2673
	private AudioClip m_OnClip;

	// Token: 0x04000A72 RID: 2674
	private AudioClip m_OffClip;

	// Token: 0x04000A73 RID: 2675
	private AudioClip m_RunningClip;

	// Token: 0x04000A74 RID: 2676
	private AudioObject m_InkBeatObject;
}
