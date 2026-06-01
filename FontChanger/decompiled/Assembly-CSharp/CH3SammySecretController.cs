using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200008C RID: 140
public class CH3SammySecretController : BaseController
{
	// Token: 0x06000651 RID: 1617 RVA: 0x00028FD3 File Offset: 0x000271D3
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SammySecretClip = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/DIA/CH3/Sammy/DIA_CH3_SAMMY_SECRET_01");
		this.Activate();
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x00028FFC File Offset: 0x000271FC
	public override void Activate()
	{
		for (int i = 0; i < this.m_OtherInstruments.Count; i++)
		{
			this.m_OtherInstruments[i].OnNotePlayed += this.HandleOtherInstrumentOnNotePlayed;
		}
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0002903C File Offset: 0x0002723C
	private void HandleOtherInstrumentOnNotePlayed(object sender, EventArgs e)
	{
		this.ClearInstruments();
		this.m_Drum.OnNotePlayed += this.HandleDrumOnNotePlayed;
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x0002905C File Offset: 0x0002725C
	private void HandleDrumOnNotePlayed(object sender, EventArgs e)
	{
		this.m_Drum.OnNotePlayed -= this.HandleDrumOnNotePlayed;
		this.ClearOtherInstruments();
		this.m_CancelInstruments.Add(this.m_Drum);
		this.m_CancelInstruments.Add(this.m_Piano);
		for (int i = 0; i < this.m_CancelInstruments.Count; i++)
		{
			this.m_CancelInstruments[i].OnNotePlayed += this.HandleOtherInstrumentOnNotePlayed;
		}
		for (int j = 0; j < this.m_Violin.Count; j++)
		{
			this.m_Violin[j].OnNotePlayed += this.HandleViolinOnNotePlayed;
		}
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x00029110 File Offset: 0x00027310
	private void HandleViolinOnNotePlayed(object sender, EventArgs e)
	{
		this.ClearOtherInstruments();
		this.m_CancelInstruments.Add(this.m_Drum);
		for (int i = 0; i < this.m_Violin.Count; i++)
		{
			this.m_Violin[i].OnNotePlayed -= this.HandleViolinOnNotePlayed;
			this.m_CancelInstruments.Add(this.m_Violin[i]);
		}
		for (int j = 0; j < this.m_CancelInstruments.Count; j++)
		{
			this.m_CancelInstruments[j].OnNotePlayed += this.HandleOtherInstrumentOnNotePlayed;
		}
		this.m_Piano.OnNotePlayed += this.HandlePianoOnNotePlayed;
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x000291C8 File Offset: 0x000273C8
	private void HandlePianoOnNotePlayed(object sender, EventArgs e)
	{
		this.m_Piano.OnNotePlayed -= this.HandlePianoOnNotePlayed;
		this.ClearOtherInstruments();
		this.m_CancelInstruments.Add(this.m_Piano);
		for (int i = 0; i < this.m_Violin.Count; i++)
		{
			this.m_CancelInstruments.Add(this.m_Violin[i]);
		}
		for (int j = 0; j < this.m_CancelInstruments.Count; j++)
		{
			this.m_CancelInstruments[j].OnNotePlayed += this.HandleOtherInstrumentOnNotePlayed;
		}
		this.m_Drum.OnNotePlayed += this.HandleDrumTwoOnNotePlayed;
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x0002927C File Offset: 0x0002747C
	private void HandleDrumTwoOnNotePlayed(object sender, EventArgs e)
	{
		this.m_Drum.OnNotePlayed -= this.HandleDrumTwoOnNotePlayed;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_SammySecretClip, this.m_SammyPosition.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		base.Dispose();
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x000292CC File Offset: 0x000274CC
	private void ClearOtherInstruments()
	{
		for (int i = 0; i < this.m_CancelInstruments.Count; i++)
		{
			this.m_CancelInstruments[i].OnNotePlayed -= this.HandleOtherInstrumentOnNotePlayed;
		}
		this.m_CancelInstruments.Clear();
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x00029318 File Offset: 0x00027518
	private void ClearInstruments()
	{
		for (int i = 0; i < this.m_Violin.Count; i++)
		{
			this.m_Violin[i].OnNotePlayed -= this.HandleViolinOnNotePlayed;
		}
		for (int j = 0; j < this.m_CancelInstruments.Count; j++)
		{
			this.m_CancelInstruments[j].OnNotePlayed -= this.HandleOtherInstrumentOnNotePlayed;
		}
		this.m_Drum.OnNotePlayed -= this.HandleDrumOnNotePlayed;
		this.m_Drum.OnNotePlayed -= this.HandleDrumTwoOnNotePlayed;
		this.m_Piano.OnNotePlayed -= this.HandlePianoOnNotePlayed;
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x000293D0 File Offset: 0x000275D0
	protected override void OnDisposed()
	{
		this.m_SammySecretClip = null;
		if (this.m_CancelInstruments != null)
		{
			this.m_CancelInstruments.Clear();
			this.m_CancelInstruments = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040005D6 RID: 1494
	[SerializeField]
	private Transform m_SammyPosition;

	// Token: 0x040005D7 RID: 1495
	[SerializeField]
	private List<InteractableMusicalInstrument> m_Violin;

	// Token: 0x040005D8 RID: 1496
	[SerializeField]
	private InteractableMusicalInstrument m_Drum;

	// Token: 0x040005D9 RID: 1497
	[SerializeField]
	private InteractableMusicalInstrument m_Piano;

	// Token: 0x040005DA RID: 1498
	[SerializeField]
	private List<InteractableMusicalInstrument> m_OtherInstruments;

	// Token: 0x040005DB RID: 1499
	private List<InteractableMusicalInstrument> m_CancelInstruments = new List<InteractableMusicalInstrument>();

	// Token: 0x040005DC RID: 1500
	private AudioClip m_SammySecretClip;
}
