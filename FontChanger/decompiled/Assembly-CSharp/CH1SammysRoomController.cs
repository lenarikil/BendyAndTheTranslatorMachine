using System;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class CH1SammysRoomController : BaseController
{
	// Token: 0x06000344 RID: 836 RVA: 0x000135BC File Offset: 0x000117BC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LightClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Light_Switch_Sammys_Room_01");
		this.m_RoomMusicAudioObject = GameManager.Instance.AudioManager.PlayAtPosition("Audio/MUS/CH1/MUS_Ode_To_Bendy_Loop_Through_Door_01", this.m_MusicPosition.position, AudioObjectType.SOUND_EFFECT, -1, false, null);
		this.m_Door.Lock();
		this.m_EventTrigger.SetActive(false);
	}

	// Token: 0x06000345 RID: 837 RVA: 0x00013624 File Offset: 0x00011824
	public override void Activate()
	{
		this.m_EventTrigger.SetActive(true);
		this.m_EventTrigger.OnEnter += this.HandleEventTriggerOnEnter;
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00013649 File Offset: 0x00011849
	private void HandleEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_LightClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.UnlockRoom();
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00013684 File Offset: 0x00011884
	public void UnlockRoom()
	{
		if (this.m_RoomMusicAudioObject != null)
		{
			this.m_RoomMusicAudioObject.Clear();
			this.m_RoomMusicAudioObject = null;
		}
		this.m_LightBar.SetActive(false);
		this.m_InnerLights.SetActive(true);
		this.m_Door.Unlock();
		base.Dispose();
	}

	// Token: 0x06000348 RID: 840 RVA: 0x000136DC File Offset: 0x000118DC
	public void ForceOpen()
	{
		if (this.m_RoomMusicAudioObject != null)
		{
			this.m_RoomMusicAudioObject.Clear();
			this.m_RoomMusicAudioObject = null;
		}
		this.m_LightBar.SetActive(false);
		this.m_InnerLights.SetActive(true);
		this.m_Door.ForceOpen(145f);
		this.m_Door.Lock();
		base.Dispose();
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00013744 File Offset: 0x00011944
	public void ForceClose()
	{
		if (this.m_EventTrigger != null)
		{
			this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		}
		if (this.m_RoomMusicAudioObject != null)
		{
			this.m_RoomMusicAudioObject.Clear();
			this.m_RoomMusicAudioObject = null;
		}
		this.m_LightBar.SetActive(false);
		this.m_Door.Lock();
		base.SendOnComplete();
	}

	// Token: 0x0600034A RID: 842 RVA: 0x000137B3 File Offset: 0x000119B3
	protected override void OnDisposed()
	{
		this.m_RoomMusicAudioObject = null;
		this.m_LightClip = null;
		this.m_EventTrigger.OnEnter -= this.HandleEventTriggerOnEnter;
		base.OnDisposed();
	}

	// Token: 0x0400029F RID: 671
	[Header("Transforms")]
	[SerializeField]
	private Transform m_MusicPosition;

	// Token: 0x040002A0 RID: 672
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_LightBar;

	// Token: 0x040002A1 RID: 673
	[SerializeField]
	private GameObject m_InnerLights;

	// Token: 0x040002A2 RID: 674
	[Header("Door")]
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x040002A3 RID: 675
	[Header("< Event Triggers >")]
	[SerializeField]
	private EventTrigger m_EventTrigger;

	// Token: 0x040002A4 RID: 676
	private AudioObject m_RoomMusicAudioObject;

	// Token: 0x040002A5 RID: 677
	private AudioClip m_LightClip;
}
