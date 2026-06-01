using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x020000F6 RID: 246
public class JoeyApartmentController : BaseController
{
	// Token: 0x06000BCD RID: 3021 RVA: 0x0004B6BC File Offset: 0x000498BC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		GameManager.Instance.AudioManager.ListenerSetActive(false);
		this.m_JoeyClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Joey");
		this.m_UncleJoeyClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/ad2");
		this.m_DoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/Door/SFX_Door_Unlock_Open_Close_01");
		this.m_HenryClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_01");
		this.m_InkAudio.SetActive(false);
		this.m_Player = Object.Instantiate<PlayerController>(this.m_PlayerPrefab);
		this.m_Player.SetCameraSway(true);
		this.m_Player.GoToAndLookAt(this.m_StartLocation);
		this.m_Player.SetLock(true, false);
		this.m_QuadTexture.SetActive(false);
		if (this.m_VideoPlayer != null)
		{
			this.m_VideoPlayer.Prepare();
		}
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.ShowWhiteScreenBlocker(0f, 0f, null);
		this.m_CalendarDate.text = Random.Range(1, 30).ToString();
		base.StartCoroutine(this.InitializeScene());
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x0004B7E6 File Offset: 0x000499E6
	private IEnumerator InitializeScene()
	{
		yield return new WaitForSeconds(1f);
		DOTweenUtil.DOAudioListenerVolume(1f, 1f, null);
		this.Activate();
		yield break;
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x0004B7F8 File Offset: 0x000499F8
	public override void Activate()
	{
		this.m_Player.SetLock(false, false);
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.GameCamera.Dust = false;
		GameManager.Instance.HideWhiteScreenBlocker(3f, 0f, null);
		this.m_AnimationTrigger.OnEnter += this.HandleAnimationTriggerOnEnter;
		this.m_AnimationTrigger.SetActive(true);
		this.m_DoorInteractable.OnInteracted += this.HandleDoorInteractableOnInteracted;
		this.m_DoorInteractable.SetActive(true);
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x0004B888 File Offset: 0x00049A88
	private void ActivatePostCredits()
	{
		GameManager.Instance.HideCrosshair();
		GameManager.Instance.HideWhiteScreenBlocker(0f, 0f, null);
		GameManager.Instance.HideScreenBlocker(0f, 0f, null);
		this.m_FinalDoor.localEulerAngles = Vector3.zero;
		this.m_QuadTexture.SetActive(false);
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		transform.position = this.m_PostCreditStartLocation.position;
		transform.eulerAngles = this.m_PostCreditStartLocation.eulerAngles;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, transform.DOMove(this.m_PostCreditEndLocation.position, 18f, false).SetEase(Ease.OutQuad));
		sequence.Insert(num, transform.DORotate(this.m_PostCreditEndLocation.eulerAngles, 16f, RotateMode.Fast).SetEase(Ease.OutQuad));
		num += 18.5f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_UncleJoeyClip, AudioObjectType.SOUND_EFFECT, 0, false).OnComplete += this.HandleUncleJoeyOnComplete;
		});
		this.m_InkAudio.SetActive(true);
		S13AudioManager.Instance.InvokeEvent("evt_ch5_joey_ketchen_resume", 0f);
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x0004B9A7 File Offset: 0x00049BA7
	private void HandleDoorInteractableOnInteracted(object sender, EventArgs e)
	{
		if (!this.m_DoorAudioObject)
		{
			this.m_DoorAudioObject = this.PlayLockedAudio();
			this.m_DoorAudioObject.OnComplete += delegate(object _sender, EventArgs _e)
			{
				if (this.m_DoorAudioObject)
				{
					this.m_DoorAudioObject.Clear();
					this.m_DoorAudioObject = null;
				}
			};
		}
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x0004B9D9 File Offset: 0x00049BD9
	private void HandleUncleJoeyOnComplete(object sender, EventArgs e)
	{
		GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
		GameManager.Instance.ShowCredits();
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x0004B9FC File Offset: 0x00049BFC
	private void Update()
	{
		if (!this.m_IsAtTalkLocation || GameManager.Instance.isPaused)
		{
			return;
		}
		this.m_CharacterLook.Rotation(this.m_CameraLook, GameManager.Instance.GameCamera.FreeRoamCam);
		this.m_CharacterLook.GetInput();
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x0004BA4C File Offset: 0x00049C4C
	private void HandleAnimationTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_AnimationTrigger.OnEnter -= this.HandleAnimationTriggerOnEnter;
		GameManager.Instance.HideCrosshair();
		this.m_Player.SetCameraSway(true);
		this.m_Player.SetLockedMovement(true);
		this.m_Player.SetCollision(false);
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_FreeRoamCam.DOMove(this.m_CameraLook.position, 8f, false).SetEase(Ease.OutQuad));
		sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_CameraLook.eulerAngles, 9f, RotateMode.Fast).SetEase(Ease.OutQuad));
		num += 9f;
		sequence.InsertCallback(num, delegate
		{
			this.m_FreeRoamCam.SetParent(this.m_CameraLook);
			this.m_CharacterLook.Init(this.m_CameraLook, this.m_FreeRoamCam);
			this.m_CharacterLook.HorizontalClampSetActive(true);
			this.m_CharacterLook.SetHorizontalClamp(25f);
			this.m_IsAtTalkLocation = true;
		});
		for (int i = 0; i < this.m_JoeyClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_JoeyClips[i], SubtitleConstants.DIA_CH5_JOEY[i], true));
			if (i == this.m_JoeyClips.Length - 2)
			{
				audioObject.OnComplete += this.HandleJoeyClipsOnComplete;
			}
		}
		this.m_JoeyAnimation.Play();
		S13AudioManager.Instance.InvokeEvent("evt_ch5_joey_speaks", 0f);
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x0004BBA0 File Offset: 0x00049DA0
	private void HandleJoeyClipsOnComplete(object sender, EventArgs e)
	{
		if (sender != null)
		{
			(sender as AudioObject).OnComplete -= this.HandleJoeyClipsOnComplete;
		}
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(0f, new TweenCallback(this.ExitLook));
		sequence.Insert(0f, this.m_FreeRoamCam.DOMove(this.m_FinalLocationStart.position, 5f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(0f, this.m_FreeRoamCam.DORotate(this.m_FinalLocationStart.eulerAngles, 3f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		if (this.m_VideoPlayer != null)
		{
			sequence.InsertCallback(4f, delegate
			{
				this.m_QuadTexture.SetActive(true);
			});
			sequence.InsertCallback(4.6f, delegate
			{
				this.m_VideoPlayer.Stop();
			});
			sequence.InsertCallback(4.7f, delegate
			{
				this.m_VideoPlayer.Play();
			});
			sequence.InsertCallback(4.8f, delegate
			{
				this.m_VideoPlayer.Pause();
			});
			sequence.InsertCallback(4.9f, delegate
			{
				this.m_VideoPlayer.Play();
			});
		}
		sequence.InsertCallback(5f, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_DoorClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		sequence.Insert(5f, this.m_FinalDoor.DOLocalRotate(new Vector3(0f, 100f, 0f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		sequence.Insert(5.5f, this.m_FreeRoamCam.DOMove(this.m_FinalLocationEnter.position, 2.75f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(5.5f, this.m_FreeRoamCam.DORotate(this.m_FinalLocationEnter.eulerAngles, 2.75f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.InsertCallback(9f, delegate
		{
			if (!GameManager.Instance.GameData.CurrentSaveFile.HasDied && GameManager.Instance.GameData.CurrentSaveFile.Internecions[0] == 0 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[1] == 4 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[2] == 1 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[3] == 4 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[4] == 0 && GameManager.Instance.GameData.CurrentSaveFile.CH5Data.InternecionValue == 414)
			{
				string text = "onef";
				string text2 = "our";
				string text3 = "f" + text2 + text + text2;
				GameManager.Instance.GameData.CurrentSaveFile.Internecion = text3;
			}
			bool flag = GameManager.Instance.GameData.CurrentSaveFile.CH2Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InternecionValue == 414;
			bool flag2 = GameManager.Instance.GameData.CurrentSaveFile.CH3Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.InternecionValue == 414;
			bool flag3 = GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[0] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[0] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[1] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[1] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[2] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[2] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[3] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[3] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data != null && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[5] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[5] * 414;
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data = new CH1DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CH1Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH2Data = new CH2DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CH2Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data = new CH3DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data = new CH4DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CH5Data = new CH5DataVO();
			GameManager.Instance.GameData.CurrentSaveFile.CH5Data.IsChapterComplete = true;
			GameManager.Instance.GameData.CurrentSaveFile.CurrentChapter = 1;
			GameManager.Instance.GameData.CurrentSaveFile.IsNewGamePlus = true;
			GameManager.Instance.GameData.CurrentSaveFile.CompleteCount++;
			if (flag)
			{
				GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InternecionValue = 414;
			}
			if (flag2)
			{
				GameManager.Instance.GameData.CurrentSaveFile.CH3Data.InternecionValue = 414;
			}
			if (flag3)
			{
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[0] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[0] * 414;
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[1] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[1] * 414;
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[2] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[2] * 414;
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[3] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[3] * 414;
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414;
				GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[5] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[5] * 414;
			}
			GameManager.Instance.GameDataManager.Save(true, false);
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.TO_HELL_AND_BACK);
			GameManager.Instance.AudioManager.Play(this.m_HenryClip, AudioObjectType.DIALOGUE, 0, false).OnComplete += this.HandleHenryClipOnComplete;
		});
		S13AudioManager.Instance.InvokeEvent("evt_ch5_joey_kitchen_exit", 0f);
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x0004BD9E File Offset: 0x00049F9E
	private void ExitLook()
	{
		this.m_IsAtTalkLocation = false;
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0004BDA8 File Offset: 0x00049FA8
	private AudioObject PlayLockedAudio()
	{
		if (this.m_LockAudioClips.Count <= 0)
		{
			return null;
		}
		int num = Random.Range(0, this.m_LockAudioClips.Count);
		AudioClip audioClip = this.m_LockAudioClips[num];
		AudioObject audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_DoorInteractable.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_LockAudioClips[num] = this.m_LockAudioClips[0];
		this.m_LockAudioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x0004BE2D File Offset: 0x0004A02D
	private void HandleHenryClipOnComplete(object sender, EventArgs e)
	{
		DOTween.Sequence().InsertCallback(1f, new TweenCallback(this.ShowCredits));
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x0004BE4B File Offset: 0x0004A04B
	public void ShowCredits()
	{
		Object.Instantiate<CH5TheEndCredits>(GameManager.Instance.AssetManager.GetAsset<CH5TheEndCredits>("GamePlay/CH5/TheEnd")).OnComplete += this.ShowCreditsOnComplete;
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x0004BE77 File Offset: 0x0004A077
	private void ShowCreditsOnComplete(object sender, EventArgs e)
	{
		this.ActivatePostCredits();
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0004BE7F File Offset: 0x0004A07F
	protected override void OnDisposed()
	{
		if (this.m_AnimationTrigger)
		{
			this.m_AnimationTrigger.OnEnter -= this.HandleAnimationTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x04000A99 RID: 2713
	[SerializeField]
	private TextMeshPro m_CalendarDate;

	// Token: 0x04000A9A RID: 2714
	[SerializeField]
	private Transform m_StartLocation;

	// Token: 0x04000A9B RID: 2715
	[SerializeField]
	private EventTrigger m_AnimationTrigger;

	// Token: 0x04000A9C RID: 2716
	[SerializeField]
	private Animation m_JoeyAnimation;

	// Token: 0x04000A9D RID: 2717
	[SerializeField]
	private PlayerController m_PlayerPrefab;

	// Token: 0x04000A9E RID: 2718
	[SerializeField]
	private Transform m_CameraLook;

	// Token: 0x04000A9F RID: 2719
	[SerializeField]
	private Transform m_FinalDoor;

	// Token: 0x04000AA0 RID: 2720
	[SerializeField]
	private Transform m_FinalLocationStart;

	// Token: 0x04000AA1 RID: 2721
	[SerializeField]
	private Transform m_FinalLocationEnter;

	// Token: 0x04000AA2 RID: 2722
	[SerializeField]
	private CharacterLook m_CharacterLook;

	// Token: 0x04000AA3 RID: 2723
	[SerializeField]
	private GameObject m_QuadTexture;

	// Token: 0x04000AA4 RID: 2724
	[SerializeField]
	private VideoPlayer m_VideoPlayer;

	// Token: 0x04000AA5 RID: 2725
	[SerializeField]
	private Interactable m_DoorInteractable;

	// Token: 0x04000AA6 RID: 2726
	[SerializeField]
	private List<AudioClip> m_LockAudioClips;

	// Token: 0x04000AA7 RID: 2727
	[SerializeField]
	private GameObject m_InkAudio;

	// Token: 0x04000AA8 RID: 2728
	[Header("Post Credits")]
	[SerializeField]
	private Transform m_PostCreditStartLocation;

	// Token: 0x04000AA9 RID: 2729
	[SerializeField]
	private Transform m_PostCreditEndLocation;

	// Token: 0x04000AAA RID: 2730
	private PlayerController m_Player;

	// Token: 0x04000AAB RID: 2731
	private Transform m_FreeRoamCam;

	// Token: 0x04000AAC RID: 2732
	private AudioClip[] m_JoeyClips;

	// Token: 0x04000AAD RID: 2733
	private AudioClip m_DoorClip;

	// Token: 0x04000AAE RID: 2734
	private AudioClip m_HenryClip;

	// Token: 0x04000AAF RID: 2735
	private AudioClip m_UncleJoeyClip;

	// Token: 0x04000AB0 RID: 2736
	private AudioObject m_DoorAudioObject;

	// Token: 0x04000AB1 RID: 2737
	private bool m_IsAtTalkLocation;
}
