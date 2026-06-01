using System;
using DG.Tweening;
using TMG.Controls;
using UnityEngine;

// Token: 0x020000EF RID: 239
public class CH5OpeningSequenceController : BaseController
{
	// Token: 0x06000B4F RID: 2895 RVA: 0x00047E0C File Offset: 0x0004600C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_S4Activate.Length; i++)
		{
			if (this.m_S4Activate[i])
			{
				this.m_S4Activate[i].SetActive(false);
			}
		}
		this.m_CanMoveCamera = false;
		this.m_IntroMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_TheLastReel");
		this.m_StoriesMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_Stories");
		this.m_CirclesMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_Circles");
		this.m_SceneSevenClip = GameManager.Instance.GetAudioClip("Audio/SFX/sfx_sceneseven_rumble");
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x00047EAA File Offset: 0x000460AA
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.SafehouseObjective.IsStarted)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x00047EDC File Offset: 0x000460DC
	private void ForceComplete()
	{
		GameManager.Instance.Player.transform.position = GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PlayerPosition.GetVector();
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PlayerRotation.GetVector()));
		GameManager.Instance.HideScreenBlocker(0.1f, 0.5f, null);
		this.m_OpeningScenes.ForceComplete();
		GameManager.Instance.Player.AllowSeeingTool(true);
		for (int i = 0; i < this.m_S4Activate.Length; i++)
		{
			if (this.m_S4Activate[i])
			{
				this.m_S4Activate[i].SetActive(true);
			}
		}
		this.UnlockPlayer();
		base.SendOnComplete();
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x00047FBC File Offset: 0x000461BC
	private void InternalActivate()
	{
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.Player.SetLock(true, false);
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_FreeRoamCam.position = this.m_S1StartLocation.position;
		this.m_FreeRoamCam.eulerAngles = this.m_S1StartLocation.eulerAngles;
		this.ResetSequence();
		float num = 0f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_IntroMusic, AudioObjectType.MUSIC, 0, false);
		});
		num += 4f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowChapterTitle("MENU/CH5_LABEL", "MENU/CH5_TITLE", true);
		});
		num += 10f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(2f, 0f, null);
			GameManager.Instance.UnlockPause();
			this.m_OpeningScenes.Scene01Event01 += this.HandleScene01Event01;
			this.m_OpeningScenes.Scene01OnComplete += this.OpeningScene01OnComplete;
			this.m_OpeningScenes.ActivateScene01();
			this.SetSkip(new Action(this.OpeningScene01ForceComplete));
		});
		num += 3.5f;
		this.m_Sequence.Insert(num, this.m_FreeRoamCam.DOMove(this.m_S1UpLocation.position, 4f, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_S1UpLocation.eulerAngles, 4f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 5f;
		this.m_Sequence.Insert(num, this.m_FreeRoamCam.DOMove(this.m_S1DoorwayLocation.position, 10f, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_S1DoorwayLocation.eulerAngles, 12f, RotateMode.Fast).SetEase(Ease.InOutQuad));
	}

	// Token: 0x06000B53 RID: 2899 RVA: 0x00048174 File Offset: 0x00046374
	private void HandleScene01Event01(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene01Event01 -= this.HandleScene01Event01;
		float num = 2f;
		this.m_FreeRoamCam.DOMove(this.m_S1BackupLocation.position, 3f, false).SetEase(Ease.OutQuad).SetDelay(num);
		num += 2.5f;
		this.m_FreeRoamCam.DOLookAt(this.m_S1StartLocation.position, 3f, AxisConstraint.None, null).SetEase(Ease.InOutQuad).SetDelay(num);
		num += 1.5f;
		GameManager.Instance.ShowScreenBlocker(1f, num, null);
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x0004821A File Offset: 0x0004641A
	private void OpeningScene01ForceComplete()
	{
		this.KillCutsceneSequence(delegate
		{
			this.OpeningScene01OnComplete(null, null);
		});
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x00048230 File Offset: 0x00046430
	private void OpeningScene01OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene01OnComplete -= this.OpeningScene01OnComplete;
		this.m_FreeRoamCam.position = this.m_S2Location.position;
		this.m_FreeRoamCam.eulerAngles = this.m_S2Location.eulerAngles;
		GameManager.Instance.HideScreenBlocker(2f, 0.25f, null);
		this.m_OpeningScenes.Scene02Event01 += this.HandleScene02Event01;
		this.m_OpeningScenes.Scene02OnComplete += this.OpeningScene02OnComplete;
		this.m_OpeningScenes.ActivateScene02();
		this.SetSkip(new Action(this.OpeningScene02ForceComplete));
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x000482E0 File Offset: 0x000464E0
	private void HandleScene02Event01(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene02Event01 -= this.HandleScene02Event01;
		GameManager.Instance.ShowScreenBlocker(1f, 3f, null);
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x0004830E File Offset: 0x0004650E
	private void OpeningScene02ForceComplete()
	{
		this.KillCutsceneSequence(delegate
		{
			this.OpeningScene02OnComplete(null, null);
		});
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x00048324 File Offset: 0x00046524
	private void OpeningScene02OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene02OnComplete -= this.OpeningScene02OnComplete;
		this.m_FreeRoamCam.position = this.m_S3Location.position;
		this.m_FreeRoamCam.eulerAngles = this.m_S3Location.eulerAngles;
		GameManager.Instance.HideScreenBlocker(2f, 0.25f, null);
		this.m_OpeningScenes.Scene03Event01 += this.HandleScene03Event01;
		this.m_OpeningScenes.Scene03OnComplete += this.OpeningScene03OnComplete;
		this.m_OpeningScenes.ActivateScene03();
		this.SetSkip(new Action(this.OpeningScene03ForceComplete));
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x000483D4 File Offset: 0x000465D4
	private void HandleScene03Event01(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene03Event01 -= this.HandleScene03Event01;
		GameManager.Instance.ShowScreenBlocker(1f, 0.25f, null);
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x00048402 File Offset: 0x00046602
	private void OpeningScene03ForceComplete()
	{
		this.KillCutsceneSequence(delegate
		{
			this.OpeningScene03OnComplete(null, null);
		});
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x00048418 File Offset: 0x00046618
	private void OpeningScene03OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene03OnComplete -= this.OpeningScene03OnComplete;
		this.m_FreeRoamCam.position = this.m_S4KneelLocation.position;
		this.m_FreeRoamCam.eulerAngles = this.m_S4KneelLocation.eulerAngles;
		GameManager.Instance.HideScreenBlocker(1f, 0.1f, null);
		this.m_FreeRoamCam.DOMove(this.m_S4DoorwayLocation.position, 2f, false).SetEase(Ease.InOutQuad).SetDelay(3.5f);
		this.m_FreeRoamCam.DORotate(this.m_S4DoorwayLocation.eulerAngles, 3f, RotateMode.Fast).SetEase(Ease.InOutQuad).SetDelay(3.75f);
		for (int i = 0; i < this.m_S4Activate.Length; i++)
		{
			if (this.m_S4Activate[i])
			{
				this.m_S4Activate[i].SetActive(true);
			}
		}
		this.m_OpeningScenes.Scene04OnComplete += this.OpeningScene04OnComplete;
		this.m_OpeningScenes.ActivateScene04();
		this.SetSkip(new Action(this.OpeningScene04ForceComplete));
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x0004853B File Offset: 0x0004673B
	private void OpeningScene04ForceComplete()
	{
		this.KillCutsceneSequence(delegate
		{
			this.OpeningScene04OnComplete(null, null);
		});
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x00048550 File Offset: 0x00046750
	private void OpeningScene04OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene04OnComplete -= this.OpeningScene04OnComplete;
		GameManager.Instance.ShowScreenBlocker(1f, 0.25f, null);
		DOTween.Sequence().InsertCallback(2f, delegate
		{
			this.m_FreeRoamCam.position = this.m_S5StartLocation.position;
			this.m_FreeRoamCam.eulerAngles = this.m_S5StartLocation.eulerAngles;
			GameManager.Instance.HideScreenBlocker(1f, 0.5f, null);
			this.m_FreeRoamCam.DOMove(this.m_S5EndLocation.position, 5f, false).SetEase(Ease.InOutQuad).OnComplete(delegate
			{
				this.m_FreeRoamCam.SetParent(this.m_S5EndLocation);
				this.m_CharacterLook.Init(this.m_S5EndLocation, this.m_FreeRoamCam);
				this.m_CharacterLook.HorizontalClampSetActive(true);
				this.m_CharacterLook.SetHorizontalClamp(25f);
				this.m_CanMoveCamera = true;
			});
			this.m_OpeningScenes.Scene05Event01 += this.HandleScene05Event01;
			this.m_OpeningScenes.Scene05Event02 += this.HandleScene05Event02;
			this.m_OpeningScenes.Scene05Event03 += this.HandleScene05Event03;
			this.m_OpeningScenes.Scene05Event04 += this.HandleScene05Event04;
			this.m_OpeningScenes.Scene05Event05 += this.HandleScene05Event05;
			this.m_OpeningScenes.Scene05OnComplete += this.OpeningScene05OnComplete;
			this.m_OpeningScenes.ActivateScene05();
			this.SetSkip(new Action(this.OpeningScene05ForceComplete));
		});
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x000485A8 File Offset: 0x000467A8
	private void Update()
	{
		if (this.m_CanSkip && PlayerInput.InteractOnPressed())
		{
			this.m_SkipCount++;
			if (this.m_SkipCount >= 2)
			{
				this.m_SkipCount = 0;
				if (this.m_Skip != null)
				{
					this.m_Skip();
				}
			}
		}
		if (!this.m_CanMoveCamera || GameManager.Instance.isPaused)
		{
			return;
		}
		this.m_CharacterLook.Rotation(this.m_S5EndLocation, this.m_FreeRoamCam);
		this.m_CharacterLook.GetInput();
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x0004862C File Offset: 0x0004682C
	private void HandleScene05Event01(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene05Event01 -= this.HandleScene05Event01;
		this.m_StoriesMusicObject = GameManager.Instance.AudioManager.Play(this.m_StoriesMusic, AudioObjectType.MUSIC, 0, false);
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x00048664 File Offset: 0x00046864
	private void HandleScene05Event02(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene05Event02 -= this.HandleScene05Event02;
		GameManager.Instance.Player.transform.SetParent(this.m_S5EndLocation);
		GameManager.Instance.Player.LockRotation(25f, 20f);
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		GameManager.Instance.Player.UseSeeingTool(true);
		GameManager.Instance.Player.SetLock(false, true);
		GameManager.Instance.Player.SetLockedMovement(true);
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x000486FB File Offset: 0x000468FB
	private void HandleScene05Event03(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene05Event03 -= this.HandleScene05Event03;
		this.m_CirclesMusicObject = GameManager.Instance.AudioManager.Play(this.m_CirclesMusic, AudioObjectType.MUSIC, 0, false);
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x00048734 File Offset: 0x00046934
	private void HandleScene05Event04(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene05Event04 -= this.HandleScene05Event03;
		GameManager.Instance.Player.UnlockRotation();
		GameManager.Instance.Player.SetLockedMovement(false);
		GameManager.Instance.Player.SetLock(true, false);
		GameManager.Instance.Player.UseSeeingTool(false);
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_FreeRoamCam.SetParent(this.m_S5EndLocation);
		GameManager.Instance.Player.transform.SetParent(null);
		Vector3 position = GameManager.Instance.Player.transform.position;
		GameManager.Instance.Player.GoToAndLookAt(this.m_S5EndLocation);
		GameManager.Instance.Player.transform.position = position;
		GameManager.Instance.HideCrosshair();
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x0004881C File Offset: 0x00046A1C
	private void HandleScene05Event05(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene05Event05 -= this.HandleScene05Event03;
		GameManager.Instance.ShowScreenBlocker(1f, 0f, null);
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x0004884C File Offset: 0x00046A4C
	private void OpeningScene05ForceComplete()
	{
		if (this.m_StoriesMusicObject != null)
		{
			this.m_StoriesMusicObject.Clear();
			this.m_StoriesMusicObject = null;
		}
		if (this.m_CirclesMusicObject != null)
		{
			this.m_CirclesMusicObject.Clear();
			this.m_CirclesMusicObject = null;
		}
		GameManager.Instance.Player.UnlockRotation();
		GameManager.Instance.Player.SetLockedMovement(false);
		GameManager.Instance.Player.SetLock(true, false);
		GameManager.Instance.Player.UseSeeingTool(false);
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_FreeRoamCam.SetParent(this.m_S5EndLocation);
		GameManager.Instance.Player.transform.SetParent(null);
		Vector3 position = GameManager.Instance.Player.transform.position;
		GameManager.Instance.Player.GoToAndLookAt(this.m_S5EndLocation);
		GameManager.Instance.Player.transform.position = position;
		GameManager.Instance.HideCrosshair();
		this.KillCutsceneSequence(delegate
		{
			this.OpeningScene05OnComplete(null, null);
		});
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x00048970 File Offset: 0x00046B70
	private void OpeningScene05OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene05OnComplete -= this.OpeningScene05OnComplete;
		this.m_CanMoveCamera = false;
		GameManager.Instance.HideCrosshair();
		DOTween.Sequence().InsertCallback(2f, delegate
		{
			this.m_FreeRoamCam.SetParent(null);
			this.m_FreeRoamCam.position = this.m_S6Location.position;
			this.m_FreeRoamCam.eulerAngles = this.m_S6Location.eulerAngles;
			GameManager.Instance.HideScreenBlocker(1f, 0.1f, null);
			this.m_OpeningScenes.Scene06Event01 += this.HandleScene06Event01;
			this.m_OpeningScenes.Scene06OnComplete += this.OpeningScene06OnComplete;
			this.m_OpeningScenes.ActivateScene06();
			this.SetSkip(new Action(this.OpeningScene06ForceComplete));
		});
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x000489C1 File Offset: 0x00046BC1
	private void HandleScene06Event01(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene06Event01 -= this.HandleScene06Event01;
		GameManager.Instance.ShowScreenBlocker(1f, 3.25f, null);
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x000489EF File Offset: 0x00046BEF
	private void OpeningScene06ForceComplete()
	{
		this.KillCutsceneSequence(delegate
		{
			this.OpeningScene06OnComplete(null, null);
		});
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00048A04 File Offset: 0x00046C04
	private void OpeningScene06OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene06OnComplete -= this.OpeningScene06OnComplete;
		this.m_FreeRoamCam.position = this.m_S7StartLocation.position;
		this.m_FreeRoamCam.eulerAngles = this.m_S7StartLocation.eulerAngles;
		Sequence sequence = DOTween.Sequence();
		float num = 2f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(0.5f, 0.1f, null);
			this.m_SceneSevenClipObject = GameManager.Instance.AudioManager.Play(this.m_SceneSevenClip, AudioObjectType.SOUND_EFFECT, 0, false);
			this.m_OpeningScenes.Scene07OnComplete += this.OpeningScene07OnComplete;
			this.m_OpeningScenes.ActivateScene07();
			this.SetSkip(new Action(this.OpeningScene07ForceComplete));
		});
		sequence.Insert(num, this.m_FreeRoamCam.DOMove(this.m_S7StandLocation.position, 1f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_S7StandLocation.eulerAngles, 1.1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 1.2f;
		sequence.Insert(num, this.m_FreeRoamCam.DOMove(GameManager.Instance.Player.HeadContainer.position, 1.5f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_S5EndLocation.parent.eulerAngles, 1.6f, RotateMode.Fast).SetEase(Ease.InOutQuad));
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x00048B30 File Offset: 0x00046D30
	private void OpeningScene07ForceComplete()
	{
		if (this.m_SceneSevenClipObject != null)
		{
			this.m_SceneSevenClipObject.Clear();
			this.m_SceneSevenClipObject = null;
		}
		this.KillCutsceneSequence(delegate
		{
			this.m_OpeningScenes.SkipFinal();
			this.OpeningScene07OnComplete(null, null);
		});
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x00048B64 File Offset: 0x00046D64
	private void OpeningScene07OnComplete(object sender, EventArgs e)
	{
		this.m_OpeningScenes.Scene07OnComplete -= this.OpeningScene07OnComplete;
		this.m_CanSkip = false;
		GameManager.Instance.Player.AllowSeeingTool(true);
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		this.UnlockPlayer();
		GameManager.Instance.HideScreenBlocker(0.5f, 0f, null);
		base.SendOnComplete();
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x00048BCF File Offset: 0x00046DCF
	private void SetSkip(Action skip)
	{
		this.m_CanSkip = true;
		this.m_Skip = skip;
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00048BE0 File Offset: 0x00046DE0
	private void KillCutsceneSequence(Action onComplete)
	{
		this.KillSequence();
		this.m_CanSkip = false;
		GameManager.Instance.KillScreenBlockerFadeTween();
		GameManager.Instance.ShowScreenBlocker(0.5f, 0f, delegate
		{
			this.m_FreeRoamCam.DOComplete(false);
			this.m_FreeRoamCam.DOKill(false);
			GameManager.Instance.KillSubtitles();
			GameManager.Instance.AudioManager.ClearCurrentDialogueQueue();
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x00048C38 File Offset: 0x00046E38
	private Sequence DOSequence()
	{
		this.ResetSequence();
		float num = 0f;
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(0.1f, 0f, null);
		});
		this.m_Sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowChapterTitle("MENU/CH5_LABEL", "MENU/CH5_TITLE", true);
		});
		num += 4f;
		this.m_Sequence.InsertCallback(num, new TweenCallback(this.UnlockPlayer));
		return this.m_Sequence;
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00048CD0 File Offset: 0x00046ED0
	private void UnlockPlayer()
	{
		GameManager.Instance.Player.SetLock(false, false);
		GameManager.Instance.UnlockPause();
		GameManager.Instance.Player.SetCameraSway(true);
		GameManager.Instance.ShowCrosshair();
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00048D07 File Offset: 0x00046F07
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x00048D1A File Offset: 0x00046F1A
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x00048D38 File Offset: 0x00046F38
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.m_Skip = null;
		this.m_IntroMusic = null;
		this.m_StoriesMusic = null;
		this.m_CirclesMusic = null;
		this.m_SceneSevenClip = null;
		if (this.m_StoriesMusicObject != null)
		{
			this.m_StoriesMusicObject.Clear();
			this.m_StoriesMusicObject = null;
		}
		if (this.m_CirclesMusicObject != null)
		{
			this.m_CirclesMusicObject.Clear();
			this.m_CirclesMusicObject = null;
		}
		if (this.m_SceneSevenClipObject != null)
		{
			this.m_SceneSevenClipObject.Clear();
			this.m_SceneSevenClipObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000A29 RID: 2601
	[SerializeField]
	private CH5OpeningScenes m_OpeningScenes;

	// Token: 0x04000A2A RID: 2602
	[SerializeField]
	private CharacterLook m_CharacterLook;

	// Token: 0x04000A2B RID: 2603
	[Header("Scene 01")]
	[SerializeField]
	private Transform m_S1StartLocation;

	// Token: 0x04000A2C RID: 2604
	[SerializeField]
	private Transform m_S1UpLocation;

	// Token: 0x04000A2D RID: 2605
	[SerializeField]
	private Transform m_S1DoorwayLocation;

	// Token: 0x04000A2E RID: 2606
	[SerializeField]
	private Transform m_S1BackupLocation;

	// Token: 0x04000A2F RID: 2607
	[Header("Scene 02")]
	[SerializeField]
	private Transform m_S2Location;

	// Token: 0x04000A30 RID: 2608
	[Header("Scene 03")]
	[SerializeField]
	private Transform m_S3Location;

	// Token: 0x04000A31 RID: 2609
	[Header("Scene 04")]
	[SerializeField]
	private Transform m_S4KneelLocation;

	// Token: 0x04000A32 RID: 2610
	[SerializeField]
	private Transform m_S4DoorwayLocation;

	// Token: 0x04000A33 RID: 2611
	[SerializeField]
	private GameObject[] m_S4Activate;

	// Token: 0x04000A34 RID: 2612
	[Header("Scene 05")]
	[SerializeField]
	private Transform m_S5StartLocation;

	// Token: 0x04000A35 RID: 2613
	[SerializeField]
	private Transform m_S5EndLocation;

	// Token: 0x04000A36 RID: 2614
	[Header("Scene 06")]
	[SerializeField]
	private Transform m_S6Location;

	// Token: 0x04000A37 RID: 2615
	[Header("Scene 07")]
	[SerializeField]
	private Transform m_S7StartLocation;

	// Token: 0x04000A38 RID: 2616
	[SerializeField]
	private Transform m_S7StandLocation;

	// Token: 0x04000A39 RID: 2617
	private Transform m_FreeRoamCam;

	// Token: 0x04000A3A RID: 2618
	private Sequence m_Sequence;

	// Token: 0x04000A3B RID: 2619
	private AudioClip m_IntroMusic;

	// Token: 0x04000A3C RID: 2620
	private AudioObject m_StoriesMusicObject;

	// Token: 0x04000A3D RID: 2621
	private AudioClip m_StoriesMusic;

	// Token: 0x04000A3E RID: 2622
	private AudioObject m_CirclesMusicObject;

	// Token: 0x04000A3F RID: 2623
	private AudioClip m_CirclesMusic;

	// Token: 0x04000A40 RID: 2624
	private AudioObject m_SceneSevenClipObject;

	// Token: 0x04000A41 RID: 2625
	private AudioClip m_SceneSevenClip;

	// Token: 0x04000A42 RID: 2626
	private Action m_Skip;

	// Token: 0x04000A43 RID: 2627
	private bool m_CanSkip;

	// Token: 0x04000A44 RID: 2628
	private int m_SkipCount;

	// Token: 0x04000A45 RID: 2629
	private bool m_CanMoveCamera;
}
