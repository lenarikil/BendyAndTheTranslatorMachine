using System;
using DG.Tweening;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001A7 RID: 423
public class IntroController : BaseController
{
	// Token: 0x14000097 RID: 151
	// (add) Token: 0x06001258 RID: 4696 RVA: 0x000666AC File Offset: 0x000648AC
	// (remove) Token: 0x06001259 RID: 4697 RVA: 0x000666E4 File Offset: 0x000648E4
	public event EventHandler OnCompleteEvent;

	// Token: 0x0600125A RID: 4698 RVA: 0x0006671C File Offset: 0x0006491C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.InitializeAudio();
		this.m_Camera.position = this.m_StartLocation.position;
		this.m_Camera.eulerAngles = this.m_StartLocation.eulerAngles;
		this.m_CameraMovement.Init(this.m_Camera, this.m_CameraContainer);
		GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
		this.m_Sequence = this.DOSequence().OnComplete(new TweenCallback(this.SequenceOnComplete));
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x000667AC File Offset: 0x000649AC
	private void Update()
	{
		if (this.m_IsSkipped)
		{
			return;
		}
		if (PlayerInput.Any())
		{
			this.m_IsSkipped = true;
			if (this.m_Sequence != null)
			{
				this.m_Sequence.Kill(false);
				this.m_Sequence = null;
			}
			if (this.m_AudioObject != null)
			{
				this.m_AudioObject.Stop();
			}
			GameManager.Instance.ShowScreenBlocker(0f, 0f, null);
			this.SequenceOnComplete();
		}
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0006681F File Offset: 0x00064A1F
	private void FixedUpdate()
	{
		this.m_CameraMovement.Sway(this.m_Camera);
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00066834 File Offset: 0x00064A34
	private Sequence DOSequence()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 1f;
		sequence.InsertCallback(num, delegate
		{
			this.m_AudioObject = GameManager.Instance.AudioManager.Play("Audio/MUS/MUS_Logo_Intro", AudioObjectType.SOUND_EFFECT, 0, false);
		});
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.HideScreenBlocker(1f, 0f, null);
		});
		sequence.Insert(num, this.m_Camera.DOMove(this.m_LogoLocation.position, 2.75f, false).SetEase(Ease.OutSine));
		sequence.Insert(num, this.m_Camera.DORotate(this.m_LogoLocation.eulerAngles, 2.75f, RotateMode.Fast).SetEase(Ease.OutSine));
		num += 4f;
		sequence.Insert(num, this.m_Camera.DOMove(this.m_LogoLocation.position + -this.m_LogoLocation.forward * 5f, 3f, false).SetEase(Ease.InSine));
		num += 1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.ShowScreenBlocker(2f, 0f, null);
		});
		return sequence;
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0006695B File Offset: 0x00064B5B
	private void SequenceOnComplete()
	{
		this.OnCompleteEvent.Send(this);
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x0006696C File Offset: 0x00064B6C
	private void InitializeAudio()
	{
		float volume = GameManager.Instance.PlayerSettings.Volume;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Master", this.LinearToDecibel(volume));
		float musicVolume = GameManager.Instance.PlayerSettings.MusicVolume;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Music", this.LinearToDecibel(musicVolume));
		float sfxvolume = GameManager.Instance.PlayerSettings.SFXVolume;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Effects", this.LinearToDecibel(sfxvolume));
		float dialogueVolume = GameManager.Instance.PlayerSettings.DialogueVolume;
		GameManager.Instance.AudioManager.AudioMixer.SetFloat("Dialogue", this.LinearToDecibel(dialogueVolume));
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x00066A3D File Offset: 0x00064C3D
	private float LinearToDecibel(float linearVal)
	{
		if (linearVal == 0f)
		{
			return -80f;
		}
		return 20f * Mathf.Log10(linearVal);
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x00066A59 File Offset: 0x00064C59
	protected override void OnDisposed()
	{
		this.OnCompleteEvent = null;
		this.m_AudioObject = null;
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040011A3 RID: 4515
	[SerializeField]
	private Transform m_Camera;

	// Token: 0x040011A4 RID: 4516
	[SerializeField]
	private Transform m_CameraContainer;

	// Token: 0x040011A5 RID: 4517
	[SerializeField]
	private Transform m_StartLocation;

	// Token: 0x040011A6 RID: 4518
	[SerializeField]
	private Transform m_LogoLocation;

	// Token: 0x040011A7 RID: 4519
	[SerializeField]
	private Transform m_EndLocation;

	// Token: 0x040011A8 RID: 4520
	[SerializeField]
	private CameraMovements m_CameraMovement;

	// Token: 0x040011A9 RID: 4521
	private bool m_IsSkipped;

	// Token: 0x040011AA RID: 4522
	private AudioObject m_AudioObject;

	// Token: 0x040011AB RID: 4523
	private Sequence m_Sequence;
}
