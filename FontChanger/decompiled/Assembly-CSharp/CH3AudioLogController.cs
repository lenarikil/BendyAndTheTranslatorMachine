using System;
using UnityEngine;

// Token: 0x02000078 RID: 120
public class CH3AudioLogController : BaseController
{
	// Token: 0x0600050F RID: 1295 RVA: 0x000202CC File Offset: 0x0001E4CC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioClipGrantGenius = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_grant_thegeniusupstairs");
		this.m_AudioClipShawnCrooked = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_shawn_crookedsmiles");
		this.m_AudioClipNormanTrouble = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_norman_lookingfortrouble");
		this.m_AudioClipWallySmile = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_wally_crackasmile");
		this.m_AudioClipSusieApart = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_susie_everythingiscomingapart");
		this.m_AudioClipSusieLunch = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_susie_lunchwithjoey");
		this.m_AudioClipJoeyDrewBelief = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_joeydrew_timetobelieve");
		this.m_AudioClipHenry = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_henry");
		this.m_AudioClipThomams = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_Thomas_CuttingCorners");
		this.m_AudioClipWallyThomas = GameManager.Instance.GetAudioClip("Audio/DIA/CH3/AudioLogs/CH3_AudioLog_Wally_Thomas");
		this.m_AudioLogGrantGenius.OnInteracted += this.HandleAudioLogGrantGeniusOnInteracted;
		this.m_AudioLogShawnCrooked.OnInteracted += this.HandleAudioLogShawnCrookedOnInteracted;
		this.m_AudioLogNormanTrouble.OnInteracted += this.HandleAudioLogNormanTroubleOnInteracted;
		this.m_AudioLogWallySmile.OnInteracted += this.HandleAudioLogWallySmileOnInteracted;
		this.m_AudioLogSusieApart.OnInteracted += this.HandleAudioLogSusieApartOnInteracted;
		this.m_AudioLogSusieLunch.OnInteracted += this.HandleAudioLogSusieLunchOnInteracted;
		this.m_AudioLogJoeyDrewBelief.OnInteracted += this.HandleAudioLogJoeyDrewBeliefOnInteracted;
		this.m_AudioLogHenry.OnInteracted += this.HandleAudioLogHenryOnInteracted;
		this.m_AudioLogThomas.OnInteracted += this.HandleAudioLogThomasOnInteracted;
		this.m_AudioLogWallyThomas.OnInteracted += this.HandleAudioLogWallyThomasOnInteracted;
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x00020498 File Offset: 0x0001E698
	private void HandleAudioLogGrantGeniusOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogGrantGenius.SetActive(false);
		this.m_AudioLogGrantGenius.OnInteracted -= this.HandleAudioLogGrantGeniusOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogGrantGenius.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_GRANT",
			Log = "AudioLog/GRANT_THE_GENIUS_UPSTAIRS",
			LogWorldPosition = this.m_AudioLogGrantGenius.transform.position
		}, this.m_AudioLogGrantGenius, this.m_AudioClipGrantGenius, new Action(this.HandleAudioLogGrantGeniusOnComplete));
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x00020532 File Offset: 0x0001E732
	private void HandleAudioLogGrantGeniusOnComplete()
	{
		this.CheckClip(this.m_AudioClipGrantGenius);
		this.m_AudioLogGrantGenius.SetActive(true);
		this.m_AudioLogGrantGenius.OnInteracted += this.HandleAudioLogGrantGeniusOnInteracted;
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00020564 File Offset: 0x0001E764
	private void HandleAudioLogShawnCrookedOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogShawnCrooked.SetActive(false);
		this.m_AudioLogShawnCrooked.OnInteracted -= this.HandleAudioLogShawnCrookedOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogShawnCrooked.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SHAWN",
			Log = "AudioLog/SHAWN_CROOKED_SMILES",
			LogWorldPosition = this.m_AudioLogShawnCrooked.transform.position
		}, this.m_AudioLogShawnCrooked, this.m_AudioClipShawnCrooked, new Action(this.HandleAudioLogShawnCrookedOnComplete));
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x000205FE File Offset: 0x0001E7FE
	private void HandleAudioLogShawnCrookedOnComplete()
	{
		this.CheckClip(this.m_AudioClipShawnCrooked);
		this.m_AudioLogShawnCrooked.SetActive(true);
		this.m_AudioLogShawnCrooked.OnInteracted += this.HandleAudioLogShawnCrookedOnInteracted;
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00020630 File Offset: 0x0001E830
	private void HandleAudioLogNormanTroubleOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogNormanTrouble.SetActive(false);
		this.m_AudioLogNormanTrouble.OnInteracted -= this.HandleAudioLogNormanTroubleOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogNormanTrouble.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_NORMAN",
			Log = "AudioLog/NORMAN_LOOKING_FOR_TROUBLE",
			LogWorldPosition = this.m_AudioLogNormanTrouble.transform.position
		}, this.m_AudioLogNormanTrouble, this.m_AudioClipNormanTrouble, new Action(this.HandleAudioLogNormanTroubleOnComplete));
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x000206CA File Offset: 0x0001E8CA
	private void HandleAudioLogNormanTroubleOnComplete()
	{
		this.CheckClip(this.m_AudioClipNormanTrouble);
		this.m_AudioLogNormanTrouble.SetActive(true);
		this.m_AudioLogNormanTrouble.OnInteracted += this.HandleAudioLogNormanTroubleOnInteracted;
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x000206FC File Offset: 0x0001E8FC
	private void HandleAudioLogWallySmileOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogWallySmile.SetActive(false);
		this.m_AudioLogWallySmile.OnInteracted -= this.HandleAudioLogWallySmileOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogWallySmile.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_WALLY",
			Log = "AudioLog/WALLY_CRACK_A_SMILE",
			LogWorldPosition = this.m_AudioLogWallySmile.transform.position
		}, this.m_AudioLogWallySmile, this.m_AudioClipWallySmile, new Action(this.HandleAudioLogWallySmileOnComplete));
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00020796 File Offset: 0x0001E996
	private void HandleAudioLogWallySmileOnComplete()
	{
		this.CheckClip(this.m_AudioClipWallySmile);
		this.m_AudioLogWallySmile.SetActive(true);
		this.m_AudioLogWallySmile.OnInteracted += this.HandleAudioLogWallySmileOnInteracted;
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x000207C8 File Offset: 0x0001E9C8
	private void HandleAudioLogSusieApartOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogSusieApart.SetActive(false);
		this.m_AudioLogSusieApart.OnInteracted -= this.HandleAudioLogSusieApartOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogSusieApart.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SUSIE",
			Log = "AudioLog/SUSIE_EVERYTHING_IS_COMING_APART",
			LogWorldPosition = this.m_AudioLogSusieApart.transform.position
		}, this.m_AudioLogSusieApart, this.m_AudioClipSusieApart, new Action(this.HandleAudioLogSusieApartOnComplete));
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00020862 File Offset: 0x0001EA62
	private void HandleAudioLogSusieApartOnComplete()
	{
		this.CheckClip(this.m_AudioClipSusieApart);
		this.m_AudioLogSusieApart.SetActive(true);
		this.m_AudioLogSusieApart.OnInteracted += this.HandleAudioLogSusieApartOnInteracted;
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x00020894 File Offset: 0x0001EA94
	private void HandleAudioLogSusieLunchOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogSusieLunch.SetActive(false);
		this.m_AudioLogSusieLunch.OnInteracted -= this.HandleAudioLogSusieLunchOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogSusieLunch.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_SUSIE",
			Log = "AudioLog/SUSIE_LUNCH_WITH_JOEY",
			LogWorldPosition = this.m_AudioLogSusieLunch.transform.position
		}, this.m_AudioLogSusieLunch, this.m_AudioClipSusieLunch, new Action(this.HandleAudioLogSusieLunchOnComplete));
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x0002092E File Offset: 0x0001EB2E
	private void HandleAudioLogSusieLunchOnComplete()
	{
		this.CheckClip(this.m_AudioClipSusieLunch);
		this.m_AudioLogSusieLunch.SetActive(true);
		this.m_AudioLogSusieLunch.OnInteracted += this.HandleAudioLogSusieLunchOnInteracted;
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x00020960 File Offset: 0x0001EB60
	private void HandleAudioLogJoeyDrewBeliefOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogJoeyDrewBelief.SetActive(false);
		this.m_AudioLogJoeyDrewBelief.OnInteracted -= this.HandleAudioLogJoeyDrewBeliefOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogJoeyDrewBelief.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_JOEY",
			Log = "AudioLog/JOEY_BELIEF",
			LogWorldPosition = this.m_AudioLogJoeyDrewBelief.transform.position
		}, this.m_AudioLogJoeyDrewBelief, this.m_AudioClipJoeyDrewBelief, new Action(this.HandleAudioLogJoeyDrewBeliefOnComplete));
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x000209FA File Offset: 0x0001EBFA
	private void HandleAudioLogJoeyDrewBeliefOnComplete()
	{
		this.CheckClip(this.m_AudioClipJoeyDrewBelief);
		this.m_AudioLogJoeyDrewBelief.SetActive(true);
		this.m_AudioLogJoeyDrewBelief.OnInteracted += this.HandleAudioLogJoeyDrewBeliefOnInteracted;
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x00020A2C File Offset: 0x0001EC2C
	private void HandleAudioLogHenryOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogHenry.SetActive(false);
		this.m_AudioLogHenry.OnInteracted -= this.HandleAudioLogHenryOnInteracted;
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.LONG_FORGOTTEN_SELF);
		this.TryAudioLogAchievement(this.m_AudioLogHenry.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_HENRY",
			Log = "AudioLog/HENRY_NEW_CHARACTER",
			LogWorldPosition = this.m_AudioLogHenry.transform.position
		}, this.m_AudioLogHenry, this.m_AudioClipHenry, new Action(this.HandleAudioLogHenryOnComplete));
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x00020AD7 File Offset: 0x0001ECD7
	private void HandleAudioLogHenryOnComplete()
	{
		this.CheckClip(this.m_AudioClipHenry);
		this.m_AudioLogHenry.SetActive(true);
		this.m_AudioLogHenry.OnInteracted += this.HandleAudioLogHenryOnInteracted;
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00020B08 File Offset: 0x0001ED08
	private void HandleAudioLogThomasOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogThomas.SetActive(false);
		this.m_AudioLogThomas.OnInteracted -= this.HandleAudioLogThomasOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogThomas.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/NAME_THOMAS",
			Log = "AudioLog/THOMAS_CUTTING_CORNERS",
			LogWorldPosition = this.m_AudioLogThomas.transform.position
		}, this.m_AudioLogThomas, this.m_AudioClipThomams, new Action(this.HandleAudioLogThomasOnComplete));
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x00020BA2 File Offset: 0x0001EDA2
	private void HandleAudioLogThomasOnComplete()
	{
		this.CheckClip(this.m_AudioClipThomams);
		this.m_AudioLogThomas.SetActive(true);
		this.m_AudioLogThomas.OnInteracted += this.HandleAudioLogThomasOnInteracted;
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x00020BD4 File Offset: 0x0001EDD4
	private void HandleAudioLogWallyThomasOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLogWallyThomas.SetActive(false);
		this.m_AudioLogWallyThomas.OnInteracted -= this.HandleAudioLogWallyThomasOnInteracted;
		this.TryAudioLogAchievement(this.m_AudioLogWallyThomas.GetID());
		this.PlayAudioLog(new AudioLogDataVO
		{
			Name = "AudioLog/WALLY_AND_THOMAS_NAME",
			Log = "AudioLog/WALLY_AND_THOMAS_THE_CREATORS",
			LogWorldPosition = this.m_AudioLogWallyThomas.transform.position
		}, this.m_AudioLogWallyThomas, this.m_AudioClipWallyThomas, new Action(this.HandleAudioLogWallyThomasOnComplete));
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x00020C6E File Offset: 0x0001EE6E
	private void HandleAudioLogWallyThomasOnComplete()
	{
		this.CheckClip(this.m_AudioClipWallyThomas);
		this.m_AudioLogWallyThomas.SetActive(true);
		this.m_AudioLogWallyThomas.OnInteracted += this.HandleAudioLogWallyThomasOnInteracted;
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x00020C9F File Offset: 0x0001EE9F
	private void CheckClip(AudioClip clip)
	{
		if (this.m_ActiveAudioClip == clip)
		{
			this.m_AudioLogController.PlayOut();
		}
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00020CBA File Offset: 0x0001EEBA
	private void PlayAudioLog(AudioLogDataVO vo, AudioLog audioLog, AudioClip audioClip, Action onComplete)
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = audioClip;
		this.m_AudioLogController = GameManager.Instance.UIManager.Show<AudioLogModalController>("UI/Modals/AudioLogModalController", "MODAL", vo);
		audioLog.Play(this.m_ActiveAudioClip, onComplete);
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x00020CF7 File Offset: 0x0001EEF7
	private void AudioControllerReset()
	{
		if (this.m_AudioLogController != null)
		{
			this.m_AudioLogController.Dispose();
			this.m_AudioLogController = null;
		}
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x00020D1C File Offset: 0x0001EF1C
	private void TryAudioLogAchievement(int id)
	{
		if (!GameManager.Instance.GameData.CH3AchievementData.AudioLogs.Contains(id))
		{
			GameManager.Instance.GameData.CH3AchievementData.AudioLogs.Add(id);
		}
		if (GameManager.Instance.GameData.CH3AchievementData.AudioLogs.Count >= 10)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.HEARING_VOICES);
		}
		AudioLogAllAchievements.Check();
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x00020D94 File Offset: 0x0001EF94
	protected override void OnDisposed()
	{
		this.AudioControllerReset();
		this.m_ActiveAudioClip = null;
		this.m_AudioClipGrantGenius = null;
		this.m_AudioClipShawnCrooked = null;
		this.m_AudioClipNormanTrouble = null;
		this.m_AudioClipWallySmile = null;
		this.m_AudioClipSusieApart = null;
		this.m_AudioClipSusieLunch = null;
		this.m_AudioClipJoeyDrewBelief = null;
		this.m_AudioClipHenry = null;
		this.m_AudioClipWallyThomas = null;
		this.m_AudioClipThomams = null;
		base.OnDisposed();
	}

	// Token: 0x040004A4 RID: 1188
	[Header("Interactables")]
	[SerializeField]
	private AudioLog m_AudioLogGrantGenius;

	// Token: 0x040004A5 RID: 1189
	[SerializeField]
	private AudioLog m_AudioLogShawnCrooked;

	// Token: 0x040004A6 RID: 1190
	[SerializeField]
	private AudioLog m_AudioLogNormanTrouble;

	// Token: 0x040004A7 RID: 1191
	[SerializeField]
	private AudioLog m_AudioLogWallySmile;

	// Token: 0x040004A8 RID: 1192
	[SerializeField]
	private AudioLog m_AudioLogSusieApart;

	// Token: 0x040004A9 RID: 1193
	[SerializeField]
	private AudioLog m_AudioLogSusieLunch;

	// Token: 0x040004AA RID: 1194
	[SerializeField]
	private AudioLog m_AudioLogJoeyDrewBelief;

	// Token: 0x040004AB RID: 1195
	[SerializeField]
	private AudioLog m_AudioLogHenry;

	// Token: 0x040004AC RID: 1196
	[SerializeField]
	private AudioLog m_AudioLogThomas;

	// Token: 0x040004AD RID: 1197
	[SerializeField]
	private AudioLog m_AudioLogWallyThomas;

	// Token: 0x040004AE RID: 1198
	private AudioLogModalController m_AudioLogController;

	// Token: 0x040004AF RID: 1199
	private AudioClip m_ActiveAudioClip;

	// Token: 0x040004B0 RID: 1200
	private AudioClip m_AudioClipGrantGenius;

	// Token: 0x040004B1 RID: 1201
	private AudioClip m_AudioClipShawnCrooked;

	// Token: 0x040004B2 RID: 1202
	private AudioClip m_AudioClipNormanTrouble;

	// Token: 0x040004B3 RID: 1203
	private AudioClip m_AudioClipWallySmile;

	// Token: 0x040004B4 RID: 1204
	private AudioClip m_AudioClipSusieApart;

	// Token: 0x040004B5 RID: 1205
	private AudioClip m_AudioClipSusieLunch;

	// Token: 0x040004B6 RID: 1206
	private AudioClip m_AudioClipJoeyDrewBelief;

	// Token: 0x040004B7 RID: 1207
	private AudioClip m_AudioClipHenry;

	// Token: 0x040004B8 RID: 1208
	private AudioClip m_AudioClipThomams;

	// Token: 0x040004B9 RID: 1209
	private AudioClip m_AudioClipWallyThomas;
}
