using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000077 RID: 119
public class CH3AliceRevealController : BaseController
{
	// Token: 0x06000504 RID: 1284 RVA: 0x0001FB9C File Offset: 0x0001DD9C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AliceMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_aaintroductionsong");
		this.m_AliceJumpscare = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_aajumpscare");
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
		this.m_AliceAmbienceClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_angelicambience");
		this.m_AliceRevealClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/MonologueReveal/");
		this.m_AliceEnable.SetActive(false);
		this.m_ExitBlocker.SetActive(false);
		this.m_CompleteEnable.SetActive(false);
		this.m_TelevisionLighting.SetActive(false);
		this.m_DoorSpotlight.enabled = false;
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x0001FC54 File Offset: 0x0001DE54
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceRevealObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_IntroTrigger.OnEnter += this.HandleIntroTriggerOnEnter;
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x0001FC94 File Offset: 0x0001DE94
	private void HandleIntroTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_IntroTrigger.OnEnter -= this.HandleIntroTriggerOnEnter;
		this.m_DoorController.Close();
		this.m_DoorController.Lock();
		GameManager.Instance.AudioManager.Play(this.m_LightClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_EnvironmentLighting.SetActive(false);
		this.m_ExitBlocker.SetActive(true);
		RenderSettings.ambientIntensity = 0f;
		this.BeginJumpscare();
		S13AudioManager.Instance.InvokeEvent("evt_alice_reveal_start", 0f);
		GameManager.Instance.AudioManager.Play(this.m_AliceMusic, AudioObjectType.SOUND_EFFECT, 0, false).OnComplete += this.HandleAliceIntroMusicOnComplete;
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x0001FD50 File Offset: 0x0001DF50
	private Sequence BeginJumpscare()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 31f;
		float num2 = 2f;
		for (int i = 0; i < this.m_Televisions.Count; i++)
		{
			CH3Television ch3Television = this.m_Televisions[i];
			sequence.InsertCallback(num2, new TweenCallback(ch3Television.Play));
			num2 += 0.15f;
		}
		sequence.InsertCallback(num, delegate
		{
			this.m_DoorSpotlight.enabled = true;
			GameManager.Instance.AudioManager.Play(this.m_LightClip, AudioObjectType.SOUND_EFFECT, 0, false);
			for (int j = 0; j < this.m_LightFixtures.Count; j++)
			{
				this.m_LightFixtures[j].TurnOff();
			}
		});
		return sequence;
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x0001FDC8 File Offset: 0x0001DFC8
	private void HandleAliceIntroMusicOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleAliceIntroMusicOnComplete;
		this.m_DoorSpotlight.intensity = 2f;
		this.m_AliceEnable.SetActive(true);
		this.m_TelevisionLighting.SetActive(true);
		this.m_SignSpotlight.SetActive(true);
		for (int i = 0; i < this.m_Televisions.Count; i++)
		{
			this.m_Televisions[i].Stop();
		}
		GameManager.Instance.GameCamera.transform.DOShakePosition(3.5f, 0.1f, 10, 90f, false, true);
		GameManager.Instance.ShowScreenBlocker(0f, 3.65f, delegate
		{
			GameManager.Instance.Player.SetLock(true, false);
		});
		GameManager.Instance.AudioManager.Play(this.m_AliceJumpscare, AudioObjectType.SOUND_EFFECT, 0, false).OnComplete += this.HandleAliceJumpscareOnComplete;
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x0001FECC File Offset: 0x0001E0CC
	private void HandleAliceJumpscareOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleAliceJumpscareOnComplete;
		GameManager.Instance.AudioManager.Play(this.m_AliceAmbienceClip, AudioObjectType.SOUND_EFFECT, 0, false);
		for (int i = 0; i < this.m_AliceRevealClips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceRevealClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_REVEAL[i], true));
			if (i == this.m_AliceRevealClips.Length - 1)
			{
				audioObject.OnComplete += this.HandleRevealDialogueOnComplete;
			}
		}
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x0001FF5C File Offset: 0x0001E15C
	private void HandleRevealDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleRevealDialogueOnComplete;
		GameManager.Instance.HideScreenBlocker(1f, 0f, null);
		DOTweenUtil.DOAmbientLightColor(1f, 2f, null);
		GameManager.Instance.Player.transform.position = this.m_FinalPosition.position;
		GameManager.Instance.Player.LookRotation(this.m_FinalPosition.rotation, Quaternion.identity);
		GameManager.Instance.Player.SetLock(false, false);
		this.m_Glass.material.SetFloat("_IsBroken", 1f);
		this.m_AliceProps.Dispose();
		this.m_AliceEnable.SetActive(false);
		this.m_CompleteDisable.SetActive(false);
		this.m_CompleteEnable.SetActive(true);
		this.m_TelevisionLighting.SetActive(false);
		this.m_EnvironmentLighting.SetActive(true);
		for (int i = 0; i < this.m_LightFixtures.Count; i++)
		{
			this.m_LightFixtures[i].TurnOn();
		}
		this.m_DoorController.Unlock();
		this.m_DoorController.Open(1f, Ease.OutQuad, 145f);
		this.m_DoorSpotlight.enabled = false;
		this.m_ExitBlocker.SetActive(false);
		S13AudioManager.Instance.InvokeEvent("evt_alice_reveal_complete", 0f);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.AliceRevealObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x0002012C File Offset: 0x0001E32C
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH3_save_point_04", 0f);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/OBJECTIVE_FIND_A_NEW_EXIT", string.Empty, 0f, false, 0f));
		this.m_Glass.material.SetFloat("_IsBroken", 1f);
		this.m_AliceProps.Dispose();
		this.m_AliceEnable.SetActive(false);
		this.m_CompleteDisable.SetActive(false);
		this.m_CompleteEnable.SetActive(true);
		this.m_TelevisionLighting.SetActive(false);
		this.m_EnvironmentLighting.SetActive(true);
		for (int i = 0; i < this.m_LightFixtures.Count; i++)
		{
			this.m_LightFixtures[i].TurnOn();
		}
		this.m_DoorController.Unlock();
		this.m_DoorController.Open(1f, Ease.OutQuad, 145f);
		this.m_DoorSpotlight.enabled = false;
		this.m_ExitBlocker.SetActive(false);
		base.SendOnComplete();
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x0002023D File Offset: 0x0001E43D
	protected override void OnDisposed()
	{
		this.m_AliceMusic = null;
		this.m_AliceJumpscare = null;
		this.m_LightClip = null;
		this.m_AliceAmbienceClip = null;
		this.m_AliceRevealClips = null;
		base.OnDisposed();
	}

	// Token: 0x0400048F RID: 1167
	[Header("Alice Angel Intro")]
	[SerializeField]
	private Transform m_FinalPosition;

	// Token: 0x04000490 RID: 1168
	[SerializeField]
	private EventTrigger m_IntroTrigger;

	// Token: 0x04000491 RID: 1169
	[SerializeField]
	private GameObject m_ExitBlocker;

	// Token: 0x04000492 RID: 1170
	[SerializeField]
	private BaseDoorController m_DoorController;

	// Token: 0x04000493 RID: 1171
	[SerializeField]
	private DisposableObject m_AliceProps;

	// Token: 0x04000494 RID: 1172
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_CompleteDisable;

	// Token: 0x04000495 RID: 1173
	[SerializeField]
	private GameObject m_CompleteEnable;

	// Token: 0x04000496 RID: 1174
	[SerializeField]
	private GameObject m_AliceEnable;

	// Token: 0x04000497 RID: 1175
	[Header("Lighting")]
	[SerializeField]
	private GameObject m_SignSpotlight;

	// Token: 0x04000498 RID: 1176
	[SerializeField]
	private Light m_DoorSpotlight;

	// Token: 0x04000499 RID: 1177
	[SerializeField]
	private GameObject m_EnvironmentLighting;

	// Token: 0x0400049A RID: 1178
	[SerializeField]
	private GameObject m_TelevisionLighting;

	// Token: 0x0400049B RID: 1179
	[Header("Televisions")]
	[SerializeField]
	private List<CH3Television> m_Televisions;

	// Token: 0x0400049C RID: 1180
	[Header("Light Fixtures")]
	[SerializeField]
	private List<LightFixtureController> m_LightFixtures;

	// Token: 0x0400049D RID: 1181
	[SerializeField]
	private MeshRenderer m_Glass;

	// Token: 0x0400049E RID: 1182
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x0400049F RID: 1183
	private AudioClip m_AliceMusic;

	// Token: 0x040004A0 RID: 1184
	private AudioClip m_AliceJumpscare;

	// Token: 0x040004A1 RID: 1185
	private AudioClip m_LightClip;

	// Token: 0x040004A2 RID: 1186
	private AudioClip m_AliceAmbienceClip;

	// Token: 0x040004A3 RID: 1187
	private AudioClip[] m_AliceRevealClips;
}
