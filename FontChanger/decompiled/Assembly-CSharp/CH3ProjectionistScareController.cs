using System;
using Ai;
using UnityEngine;

// Token: 0x0200008A RID: 138
public class CH3ProjectionistScareController : BaseController
{
	// Token: 0x06000627 RID: 1575 RVA: 0x00027ED2 File Offset: 0x000260D2
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HorrorCue = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_Horror_Cue_02");
		this.m_ProjectionistTrigger.SetActive(false);
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x00027EFB File Offset: 0x000260FB
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsSpeakeasyComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x00027F25 File Offset: 0x00026125
	private void InternalActivate()
	{
		this.m_Door.Lock();
		this.m_ProjectionistTrigger.SetActive(true);
		this.m_ProjectionistTrigger.OnEnter += this.HandleProjectionistTriggerOnEnter;
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x00027F55 File Offset: 0x00026155
	private void ForceComplete()
	{
		this.m_Door.Unlock();
		this.DisposeController();
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x00027F68 File Offset: 0x00026168
	private void HandleProjectionistTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ProjectionistTrigger.OnEnter -= this.HandleProjectionistTriggerOnEnter;
		GameManager.Instance.AudioManager.Play(this.m_HorrorCue, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.IsSpeakeasyComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_Door.Unlock();
		this.m_Door.OnInteracted += this.HandleDoorOnInteracted;
		this.m_Projectionist.gameObject.SetActive(true);
		this.m_Projectionist.OnWaypointComplete += this.HandleProjectionistWaypointOnComplete;
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x0002801A File Offset: 0x0002621A
	private void HandleDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		this.DisposeController();
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x00028039 File Offset: 0x00026239
	private void HandleProjectionistWaypointOnComplete(object sender, EventArgs e)
	{
		this.DisposeController();
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x00028041 File Offset: 0x00026241
	private void DisposeController()
	{
		if (this.m_IsPreppingDispose)
		{
			return;
		}
		this.m_IsPreppingDispose = true;
		this.KillProjectionist();
		base.Dispose();
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x00028060 File Offset: 0x00026260
	private void KillProjectionist()
	{
		if (this.m_Projectionist != null)
		{
			this.m_Projectionist.OnWaypointComplete -= this.HandleProjectionistWaypointOnComplete;
			if (!this.m_Projectionist.IsDisposed)
			{
				this.m_Projectionist.Dispose();
			}
			this.m_Projectionist = null;
		}
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x000280B4 File Offset: 0x000262B4
	protected override void OnDisposed()
	{
		if (this.m_ProjectionistTrigger)
		{
			this.m_ProjectionistTrigger.OnEnter -= this.HandleProjectionistTriggerOnEnter;
		}
		if (this.m_Door)
		{
			this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		}
		this.m_HorrorCue = null;
		this.KillProjectionist();
		base.OnDisposed();
	}

	// Token: 0x040005AA RID: 1450
	[Header("Ai")]
	[SerializeField]
	private BaseAiController m_Projectionist;

	// Token: 0x040005AB RID: 1451
	[Header("Event Trigger")]
	[SerializeField]
	private EventTrigger m_ProjectionistTrigger;

	// Token: 0x040005AC RID: 1452
	[Header("Door")]
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x040005AD RID: 1453
	private AudioClip m_HorrorCue;

	// Token: 0x040005AE RID: 1454
	private bool m_IsPreppingDispose;
}
