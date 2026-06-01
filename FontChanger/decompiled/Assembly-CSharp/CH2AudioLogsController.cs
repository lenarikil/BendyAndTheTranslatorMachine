using System;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class CH2AudioLogsController : BaseController
{
	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060003A9 RID: 937 RVA: 0x00015C38 File Offset: 0x00013E38
	// (remove) Token: 0x060003AA RID: 938 RVA: 0x00015C70 File Offset: 0x00013E70
	public event EventHandler OnLostKeyObjective;

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x060003AB RID: 939 RVA: 0x00015CA8 File Offset: 0x00013EA8
	// (remove) Token: 0x060003AC RID: 940 RVA: 0x00015CE0 File Offset: 0x00013EE0
	public event EventHandler OnFavoriteSongObjective;

	// Token: 0x060003AD RID: 941 RVA: 0x00015D18 File Offset: 0x00013F18
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LostKeysClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/AudioLogs/DIA_WAL_Diary_Lost_Keys_01_temp");
		this.m_ThePrayerClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/AudioLogs/DIA_SammyC2_Audio_Diarry_01");
		this.m_ThePrayerFinaleClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Sammy/DIA_SammyC2_01");
		this.m_DistractionsClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/AudioLogs/DIA_SAM_Diary_Distractions_01_temp");
		this.m_ProjectionistClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/AudioLogs/DIA_NOR_Diary_Projectionist_01_temp");
		this.m_TheNewVoiceActressClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/AudioLogs/DIA_SUS_Diary_New_Voice_Actress_01_temp");
		this.m_JackFainClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH2/AudioLogs/ch2_audiolog_jackfain");
		this.m_AudioLogThePrayer.OnInteracted += this.HandleAudioLogThePrayerOnInteracted;
		this.m_AudioLogThePrayer.SetActive(true);
		this.m_AudioLogDistractions.OnInteracted += this.HandleAudioLogDistractionsOnInteracted;
		this.m_AudioLogDistractions.SetActive(true);
		this.m_AudioLogTheProjectionist.OnInteracted += this.HandleAudioLogTheProjectionistOnInteracted;
		this.m_AudioLogTheProjectionist.SetActive(true);
		this.m_AudioLogTheNewVoiceAcress.OnInteracted += this.HandleAudioLogTheNewVoiceAcressOnInteracted;
		this.m_AudioLogTheNewVoiceAcress.SetActive(true);
		this.m_AudioLogJackFain.OnInteracted += this.HandleAudioLogJackFainOnInteracted;
		this.m_AudioLogJackFain.SetActive(true);
		this.m_AudioLogLostKeys.SetActive(false);
		this.m_AudioLogFavoriteSong.SetActive(false);
		this.m_PuzzleController.GeneratePuzzle();
		this.GenerateDialogue();
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00015E98 File Offset: 0x00014098
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.LostKeysObjective.IsStarted)
		{
			this.m_HasKeyObjective = true;
			this.OnLostKeyObjective.Send(this);
		}
		this.m_AudioLogLostKeys.OnInteracted += this.HandleAudioLogLostKeyOnInteracted;
		this.m_AudioLogLostKeys.SetActive(true);
	}

	// Token: 0x060003AF RID: 943 RVA: 0x00015EFC File Offset: 0x000140FC
	public void ActivateFavoriteSong()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicPuzzleObjective.IsStarted)
		{
			this.m_HasFavoriteSongObjective = true;
			this.OnFavoriteSongObjective.Send(this);
		}
		this.m_AudioLogFavoriteSong.OnInteracted += this.HandleAudioLogFavoriteSongOnInteracted;
		this.m_AudioLogFavoriteSong.SetActive(true);
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x00015F60 File Offset: 0x00014160
	private void GenerateDialogue()
	{
		string empty = string.Empty;
		string text = "AudioLog/SAMMY_MY_FAVORITE_SONG_HEADER";
		if (LocalizationManager.TryGetTranslation("AudioLog/SAMMY_MY_FAVORITE_SONG_HEADER", out empty, true, 0, true, true, null, null))
		{
			text = empty;
		}
		List<AudioClip> list = new List<AudioClip>();
		list.Add(GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Sammy/Puzzle/DIA_Sammy_Puzzle_Diary_Intro_01"));
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (int i = 0; i < this.m_PuzzleController.InstrumentOrder.Count; i++)
		{
			int num6 = this.m_PuzzleController.InstrumentOrder[i];
			if (num6 == 0)
			{
				this.UpdatePuzzleAudioLog(AudioLogConstants.SAMMY_BANJO, GameManager.Instance.GetAudioClips("Audio/DIA/CH2/Sammy/Puzzle/Banjo/"), ref text, ref num, ref list);
			}
			else if (num6 == 1)
			{
				this.UpdatePuzzleAudioLog(AudioLogConstants.SAMMY_DRUM, GameManager.Instance.GetAudioClips("Audio/DIA/CH2/Sammy/Puzzle/Drum/"), ref text, ref num2, ref list);
			}
			else if (num6 == 2)
			{
				this.UpdatePuzzleAudioLog(AudioLogConstants.SAMMY_BASS, GameManager.Instance.GetAudioClips("Audio/DIA/CH2/Sammy/Puzzle/BassFiddle/"), ref text, ref num3, ref list);
			}
			else if (num6 == 3)
			{
				this.UpdatePuzzleAudioLog(AudioLogConstants.SAMMY_VIOLIN, GameManager.Instance.GetAudioClips("Audio/DIA/CH2/Sammy/Puzzle/Violin/"), ref text, ref num4, ref list);
			}
			else if (num6 == 4)
			{
				this.UpdatePuzzleAudioLog(AudioLogConstants.SAMMY_PIANO, GameManager.Instance.GetAudioClips("Audio/DIA/CH2/Sammy/Puzzle/Piano/"), ref text, ref num5, ref list);
			}
		}
		list.Add(GameManager.Instance.GetAudioClip("Audio/DIA/CH2/Sammy/Puzzle/DIA_Sammy_Puzzle_Diary_Outro_01"));
		string text2 = "AudioLog/SAMMY_MY_FAVORITE_SONG_FOOTER";
		if (LocalizationManager.TryGetTranslation(text2, out empty, true, 0, true, true, null, null))
		{
			text2 = empty;
		}
		text += text2;
		this.m_PuzzleLog = text;
		this.m_PuzzleClip = GameManager.Instance.AudioManager.Combine(list);
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x0001610C File Offset: 0x0001430C
	private void UpdatePuzzleAudioLog(string[] instrumentLog, AudioClip[] dialogueClips, ref string audioLog, ref int index, ref List<AudioClip> audioClips)
	{
		string empty = string.Empty;
		string text = instrumentLog[index];
		if (LocalizationManager.TryGetTranslation(text, out empty, true, 0, true, true, null, null))
		{
			text = empty;
		}
		audioLog += text;
		audioClips.Add(dialogueClips[index]);
		index++;
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00016158 File Offset: 0x00014358
	private void HandleAudioLogLostKeyOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogLostKeys.SetActive(false);
		this.m_AudioLogLostKeys.OnInteracted -= this.HandleAudioLogLostKeyOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogLostKeys.GetID());
		if (!this.m_HasKeyObjective)
		{
			this.m_HasKeyObjective = true;
			ObjectiveDataVO objectiveDataVO = ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_UNLOCK_CLOSET", "OBJECTIVES/CH2_OBJECTIVE_UNLOCK_CLOSET_TIP", 4f, false, 0f);
			objectiveDataVO.AddItemCounter(this.m_KeyController.KeySprite, 0);
			GameManager.Instance.ShowObjective(objectiveDataVO);
			this.OnLostKeyObjective.Send(this);
		}
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_WALLY",
			Log = "AudioLog/WALLY_LOST_KEYS",
			LogWorldPosition = this.m_AudioLogLostKeys.transform.position
		}, this.m_AudioLogLostKeys, this.m_LostKeysClip, new Action(this.HandleAudioLostKeyOnComplete));
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x0001624C File Offset: 0x0001444C
	private void HandleAudioLostKeyOnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_LostKeysClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogLostKeys.SetActive(true);
		this.m_AudioLogLostKeys.OnInteracted += this.HandleAudioLogLostKeyOnInteracted;
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x0001629C File Offset: 0x0001449C
	private void HandleAudioLogThePrayerOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogThePrayer.SetActive(false);
		this.m_AudioLogThePrayer.OnInteracted -= this.HandleAudioLogThePrayerOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogThePrayer.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SAMMY",
			Log = "AudioLog/SAMMY_THE_PRAYER",
			LogWorldPosition = this.m_AudioLogThePrayer.transform.position
		}, this.m_AudioLogThePrayer, this.m_ThePrayerClip, new Action(this.HandleAudioThePrayerOnComplete));
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x00016338 File Offset: 0x00014538
	private void HandleAudioThePrayerOnComplete()
	{
		if (!this.m_IsSammyScareComplete && Vector3.Distance(GameManager.Instance.Player.transform.position, this.m_AudioLogThePrayer.transform.position) < 15f)
		{
			this.m_IsSammyScareComplete = true;
			Vector3 vector = GameManager.Instance.Player.transform.position;
			vector -= GameManager.Instance.Player.transform.forward * 4f;
			this.m_AudioObjectThePrayerFinale = GameManager.Instance.AudioManager.PlayAtPosition(this.m_ThePrayerFinaleClip, vector, AudioObjectType.DIALOGUE, 0, false, GameManager.Instance.Player.transform);
		}
		if (this.m_ActiveAudioClip == this.m_ThePrayerClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogThePrayer.SetActive(true);
		this.m_AudioLogThePrayer.OnInteracted += this.HandleAudioLogThePrayerOnInteracted;
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x00016430 File Offset: 0x00014630
	private void HandleAudioLogDistractionsOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogDistractions.SetActive(false);
		this.m_AudioLogDistractions.OnInteracted -= this.HandleAudioLogDistractionsOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogDistractions.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SAMMY",
			Log = "AudioLog/SAMMY_DISTRACTIONS",
			LogWorldPosition = this.m_AudioLogDistractions.transform.position
		}, this.m_AudioLogDistractions, this.m_DistractionsClip, new Action(this.HandleAudioDistractionsOnComplete));
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x000164CC File Offset: 0x000146CC
	private void HandleAudioDistractionsOnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_DistractionsClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogDistractions.SetActive(true);
		this.m_AudioLogDistractions.OnInteracted += this.HandleAudioLogDistractionsOnInteracted;
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x0001651C File Offset: 0x0001471C
	private void HandleAudioLogTheProjectionistOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogTheProjectionist.SetActive(false);
		this.m_AudioLogTheProjectionist.OnInteracted -= this.HandleAudioLogTheProjectionistOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogTheProjectionist.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_NORMAN",
			Log = "AudioLog/NORMAN_THE_PROJECTIONIST",
			LogWorldPosition = this.m_AudioLogTheProjectionist.transform.position
		}, this.m_AudioLogTheProjectionist, this.m_ProjectionistClip, new Action(this.HandleAudioTheProjectionistOnComplete));
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x000165B8 File Offset: 0x000147B8
	private void HandleAudioTheProjectionistOnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_ProjectionistClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogTheProjectionist.SetActive(true);
		this.m_AudioLogTheProjectionist.OnInteracted += this.HandleAudioLogTheProjectionistOnInteracted;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00016608 File Offset: 0x00014808
	private void HandleAudioLogTheNewVoiceAcressOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogTheNewVoiceAcress.SetActive(false);
		this.m_AudioLogTheNewVoiceAcress.OnInteracted -= this.HandleAudioLogTheNewVoiceAcressOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogTheNewVoiceAcress.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SUSIE",
			Log = "AudioLog/SUSIE_THE_NEW_VOICE_ACTRESS",
			LogWorldPosition = this.m_AudioLogTheNewVoiceAcress.transform.position
		}, this.m_AudioLogTheNewVoiceAcress, this.m_TheNewVoiceActressClip, new Action(this.HandleAudioTheNewVoiceAcressOnComplete));
	}

	// Token: 0x060003BB RID: 955 RVA: 0x000166A4 File Offset: 0x000148A4
	private void HandleAudioTheNewVoiceAcressOnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_TheNewVoiceActressClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogTheNewVoiceAcress.SetActive(true);
		this.m_AudioLogTheNewVoiceAcress.OnInteracted += this.HandleAudioLogTheNewVoiceAcressOnInteracted;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x000166F4 File Offset: 0x000148F4
	private void HandleAudioLogJackFainOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogJackFain.SetActive(false);
		this.m_AudioLogJackFain.OnInteracted -= this.HandleAudioLogJackFainOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogJackFain.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_JACK",
			Log = "AudioLog/JACK_NOSE_CLOSED",
			LogWorldPosition = this.m_AudioLogJackFain.transform.position
		}, this.m_AudioLogJackFain, this.m_JackFainClip, new Action(this.HandleAudioLogJackFainOnComplete));
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00016790 File Offset: 0x00014990
	private void HandleAudioLogJackFainOnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_JackFainClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogJackFain.SetActive(true);
		this.m_AudioLogJackFain.OnInteracted += this.HandleAudioLogJackFainOnInteracted;
	}

	// Token: 0x060003BE RID: 958 RVA: 0x000167E0 File Offset: 0x000149E0
	private void HandleAudioLogFavoriteSongOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogFavoriteSong.SetActive(false);
		this.m_AudioLogFavoriteSong.OnInteracted -= this.HandleAudioLogFavoriteSongOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogFavoriteSong.GetID());
		if (!this.m_HasFavoriteSongObjective)
		{
			this.m_HasFavoriteSongObjective = true;
			this.OnFavoriteSongObjective.Send(this);
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH2_OBJECTIVE_SANCTUARY", "OBJECTIVES/CH2_OBJECTIVE_SANCTUARY_TIP", 4f, false, 0f));
			this.m_PuzzleController.EnableTip();
		}
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SAMMY",
			LogString = this.m_PuzzleLog,
			LogWorldPosition = this.m_AudioLogFavoriteSong.transform.position
		}, this.m_AudioLogFavoriteSong, this.m_PuzzleClip, new Action(this.HandleAudioFavoriteSongOnComplete));
	}

	// Token: 0x060003BF RID: 959 RVA: 0x000168C8 File Offset: 0x00014AC8
	private void HandleAudioFavoriteSongOnComplete()
	{
		if (this.m_ActiveAudioClip == this.m_PuzzleClip)
		{
			this.m_AudioLogController.PlayOut();
		}
		this.m_AudioLogFavoriteSong.SetActive(true);
		this.m_AudioLogFavoriteSong.OnInteracted += this.HandleAudioLogFavoriteSongOnInteracted;
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00016918 File Offset: 0x00014B18
	private void TryAudioLogAchievement(int id)
	{
		if (!GameManager.Instance.GameData.CH2AchievementData.AudioLogs.Contains(id))
		{
			GameManager.Instance.GameData.CH2AchievementData.AudioLogs.Add(id);
		}
		if (GameManager.Instance.GameData.CH2AchievementData.AudioLogs.Count >= 7)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.OLD_PROBLEMS);
		}
		AudioLogAllAchievements.Check();
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0001698D File Offset: 0x00014B8D
	private void PlayAudioLog(AudioLogDataVO vo, AudioLog audioLog, AudioClip audioClip, Action onComplete)
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = audioClip;
		this.m_AudioLogController = GameManager.Instance.UIManager.Show<AudioLogModalController>("UI/Modals/AudioLogModalController", "MODAL", vo);
		audioLog.Play(this.m_ActiveAudioClip, onComplete);
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x000169CA File Offset: 0x00014BCA
	private void AudioControllerReset()
	{
		if (this.m_AudioLogController != null)
		{
			this.m_AudioLogController.Dispose();
			this.m_AudioLogController = null;
		}
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x000169EC File Offset: 0x00014BEC
	protected override void OnDisposed()
	{
		this.AudioControllerReset();
		if (this.m_AudioLogThePrayer)
		{
			this.m_AudioLogThePrayer.OnInteracted -= this.HandleAudioLogThePrayerOnInteracted;
		}
		if (this.m_AudioLogDistractions)
		{
			this.m_AudioLogDistractions.OnInteracted -= this.HandleAudioLogDistractionsOnInteracted;
		}
		if (this.m_AudioLogTheProjectionist)
		{
			this.m_AudioLogTheProjectionist.OnInteracted -= this.HandleAudioLogTheProjectionistOnInteracted;
		}
		if (this.m_AudioLogTheNewVoiceAcress)
		{
			this.m_AudioLogTheNewVoiceAcress.OnInteracted -= this.HandleAudioLogTheNewVoiceAcressOnInteracted;
		}
		if (this.m_AudioLogFavoriteSong)
		{
			this.m_AudioLogFavoriteSong.OnInteracted -= this.HandleAudioLogFavoriteSongOnInteracted;
		}
		if (this.m_AudioLogLostKeys)
		{
			this.m_AudioLogLostKeys.OnInteracted -= this.HandleAudioLogLostKeyOnInteracted;
		}
		if (this.m_AudioLogJackFain)
		{
			this.m_AudioLogJackFain.OnInteracted -= this.HandleAudioLogJackFainOnInteracted;
		}
		if (this.m_AudioObjectThePrayerFinale != null)
		{
			this.m_AudioObjectThePrayerFinale.Clear();
			this.m_AudioObjectThePrayerFinale = null;
		}
		this.m_LostKeysClip = null;
		this.m_ThePrayerClip = null;
		this.m_ThePrayerFinaleClip = null;
		this.m_DistractionsClip = null;
		this.m_ProjectionistClip = null;
		this.m_TheNewVoiceActressClip = null;
		this.m_PuzzleClip = null;
		this.m_JackFainClip = null;
		base.OnDisposed();
	}

	// Token: 0x040002FB RID: 763
	[Header("<Controllers>")]
	[SerializeField]
	private CH2RecordingStudioController m_PuzzleController;

	// Token: 0x040002FC RID: 764
	[SerializeField]
	private CH2LostKeysController m_KeyController;

	// Token: 0x040002FD RID: 765
	[Header("<Audio Logs>")]
	[SerializeField]
	private AudioLog m_AudioLogLostKeys;

	// Token: 0x040002FE RID: 766
	[SerializeField]
	private AudioLog m_AudioLogThePrayer;

	// Token: 0x040002FF RID: 767
	[SerializeField]
	private AudioLog m_AudioLogDistractions;

	// Token: 0x04000300 RID: 768
	[SerializeField]
	private AudioLog m_AudioLogTheProjectionist;

	// Token: 0x04000301 RID: 769
	[SerializeField]
	private AudioLog m_AudioLogTheNewVoiceAcress;

	// Token: 0x04000302 RID: 770
	[SerializeField]
	private AudioLog m_AudioLogFavoriteSong;

	// Token: 0x04000303 RID: 771
	[SerializeField]
	private AudioLog m_AudioLogJackFain;

	// Token: 0x04000304 RID: 772
	private AudioObject m_AudioObjectThePrayerFinale;

	// Token: 0x04000305 RID: 773
	private AudioClip m_ActiveAudioClip;

	// Token: 0x04000306 RID: 774
	private AudioClip m_LostKeysClip;

	// Token: 0x04000307 RID: 775
	private AudioClip m_ThePrayerClip;

	// Token: 0x04000308 RID: 776
	private AudioClip m_ThePrayerFinaleClip;

	// Token: 0x04000309 RID: 777
	private AudioClip m_DistractionsClip;

	// Token: 0x0400030A RID: 778
	private AudioClip m_ProjectionistClip;

	// Token: 0x0400030B RID: 779
	private AudioClip m_TheNewVoiceActressClip;

	// Token: 0x0400030C RID: 780
	private AudioClip m_PuzzleClip;

	// Token: 0x0400030D RID: 781
	private AudioClip m_JackFainClip;

	// Token: 0x0400030E RID: 782
	private AudioLogModalController m_AudioLogController;

	// Token: 0x0400030F RID: 783
	private bool m_IsSammyScareComplete;

	// Token: 0x04000310 RID: 784
	private string m_PuzzleLog;

	// Token: 0x04000311 RID: 785
	private bool m_HasKeyObjective;

	// Token: 0x04000312 RID: 786
	private bool m_HasFavoriteSongObjective;
}
