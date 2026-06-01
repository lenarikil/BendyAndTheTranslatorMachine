using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class CH1GeneralController : TMGMonoBehaviour
{
	// Token: 0x060002FE RID: 766 RVA: 0x00011A34 File Offset: 0x0000FC34
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip08 = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_08");
		this.m_HenryClip11 = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_11");
		this.m_HenryClip12 = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_12");
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Inkwell.IsStarted)
		{
			this.m_HenryOldDesk.OnEnter += this.HandleHenryOldDeskOnEnter;
			this.m_HenryArtRoom.OnEnter += this.HandleHenryArtRoomOnEnter;
		}
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH1Data.Wrench.IsStarted)
		{
			this.m_BorisRoom.OnEnter += this.HandleBorisRoomOnEnter;
		}
		this.m_ProjectorInteract.OnInteracted += this.HandleProjectorOnInteract;
		this.m_Projector.FilmAudioObject = GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/SFX_Projector_Run_With_Film_01", this.m_Projector.AudioPosition.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		this.m_Projector.MusicAudioObject = GameManager.Instance.AudioManager.PlayAtPosition("Audio/MUS/CH1/MUS_Hellfire_Follies", this.m_Projector.MusicPosition.position, AudioObjectType.SOUND_EFFECT, -1, false, this.m_Projector.MusicPosition);
		this.m_Projector.InitTurnOn();
		this.m_IsProjectorOn = true;
	}

	// Token: 0x060002FF RID: 767 RVA: 0x00011BB3 File Offset: 0x0000FDB3
	private void HandleHenryOldDeskOnEnter(object sender, EventArgs e)
	{
		this.m_HenryOldDesk.OnEnter -= this.HandleHenryOldDeskOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip11, "DIACH1/DIA_CH1_HENRY_11", false));
	}

	// Token: 0x06000300 RID: 768 RVA: 0x00011BE8 File Offset: 0x0000FDE8
	private void HandleHenryArtRoomOnEnter(object sender, EventArgs e)
	{
		this.m_HenryArtRoom.OnEnter -= this.HandleHenryArtRoomOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip12, "DIACH1/DIA_CH1_HENRY_12", false));
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00011C1D File Offset: 0x0000FE1D
	private void HandleBorisRoomOnEnter(object sender, EventArgs e)
	{
		this.m_BorisRoom.OnEnter -= this.HandleBorisRoomOnEnter;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip08, "DIACH1/DIA_CH1_HENRY_08", false));
	}

	// Token: 0x06000302 RID: 770 RVA: 0x00011C54 File Offset: 0x0000FE54
	private void HandleProjectorOnInteract(object sender, EventArgs e)
	{
		if (this.m_IsProjectorOn)
		{
			this.TurnOff();
			this.m_IsProjectorOn = false;
			return;
		}
		this.m_Projector.FilmAudioObject = GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/SFX_Projector_Run_With_Film_01", this.m_Projector.AudioPosition.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		this.m_Projector.MusicAudioObject = GameManager.Instance.AudioManager.PlayAtPosition("Audio/MUS/CH1/MUS_Hellfire_Follies", this.m_Projector.MusicPosition.position, AudioObjectType.SOUND_EFFECT, -1, false, this.m_Projector.MusicPosition);
		this.TurnOn();
		this.m_IsProjectorOn = true;
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00011CF4 File Offset: 0x0000FEF4
	public void TurnOn()
	{
		this.m_Projector.TurnOn(false);
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00011D02 File Offset: 0x0000FF02
	public void TurnOff()
	{
		this.m_Projector.TurnOff();
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00011D0F File Offset: 0x0000FF0F
	public void ShutDown()
	{
		this.TurnOff();
		this.m_ProjectorInteract.OnInteracted -= this.HandleProjectorOnInteract;
		this.m_ProjectorInteract.SetActive(false);
		base.Dispose();
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00011D40 File Offset: 0x0000FF40
	protected override void OnDisposed()
	{
		this.m_ProjectorInteract.OnInteracted -= this.HandleProjectorOnInteract;
		if (this.m_BorisRoom != null)
		{
			this.m_BorisRoom.OnEnter -= this.HandleBorisRoomOnEnter;
			this.m_BorisRoom.Dispose();
		}
		if (this.m_HenryOldDesk != null)
		{
			this.m_HenryOldDesk.OnEnter -= this.HandleHenryOldDeskOnEnter;
			this.m_HenryOldDesk.Dispose();
		}
		if (this.m_HenryArtRoom != null)
		{
			this.m_HenryArtRoom.OnEnter -= this.HandleHenryArtRoomOnEnter;
			this.m_HenryArtRoom.Dispose();
		}
		this.m_HenryClip08 = null;
		this.m_HenryClip11 = null;
		this.m_HenryClip12 = null;
		base.OnDisposed();
	}

	// Token: 0x0400025E RID: 606
	[Header("Interactable")]
	[SerializeField]
	private Interactable m_ProjectorInteract;

	// Token: 0x0400025F RID: 607
	[SerializeField]
	private ProjectorController m_Projector;

	// Token: 0x04000260 RID: 608
	[Header("Audio")]
	[SerializeField]
	private EventTrigger m_HenryOldDesk;

	// Token: 0x04000261 RID: 609
	[SerializeField]
	private EventTrigger m_HenryArtRoom;

	// Token: 0x04000262 RID: 610
	[SerializeField]
	private EventTrigger m_BorisRoom;

	// Token: 0x04000263 RID: 611
	private AudioClip m_HenryClip08;

	// Token: 0x04000264 RID: 612
	private AudioClip m_HenryClip11;

	// Token: 0x04000265 RID: 613
	private AudioClip m_HenryClip12;

	// Token: 0x04000266 RID: 614
	private bool m_IsProjectorOn;
}
