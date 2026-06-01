using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200015F RID: 351
public class PlankBreakController : TMGMonoBehaviour
{
	// Token: 0x060010E6 RID: 4326 RVA: 0x00060410 File Offset: 0x0005E610
	public override void Init()
	{
		base.Init();
		this.m_PlankCount = this.m_Planks.Count;
		for (int i = 0; i < this.m_PlankCount; i++)
		{
			this.m_Planks[i].BreakTrigger.OnEnter += this.HandleBreakTriggerOnEnter;
		}
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x00060468 File Offset: 0x0005E668
	private void HandleBreakTriggerOnEnter(object sender, EventArgs e)
	{
		int hashCode = sender.GetHashCode();
		for (int i = 0; i < this.m_PlankCount; i++)
		{
			PlankBreakController.Plank plank = this.m_Planks[i];
			if (plank.HashID == hashCode)
			{
				plank.BreakTrigger.OnEnter -= this.HandleBreakTriggerOnEnter;
				GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Weapons/Axe/SFX_Axe_Wood_Hit_Crack_06", plank.AudioPosition.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
				plank.BreakablePlank.Destroy(plank.BreakPosition.position);
				this.m_BrokenPlankCount++;
				break;
			}
		}
		if (this.m_BrokenPlankCount >= this.m_Planks.Count)
		{
			base.Dispose();
		}
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x00060520 File Offset: 0x0005E720
	protected override void OnDisposed()
	{
		for (int i = 0; i < this.m_PlankCount; i++)
		{
			this.m_Planks[i].BreakTrigger.OnEnter -= this.HandleBreakTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x04000E11 RID: 3601
	[Header("Breakable Planks")]
	[SerializeField]
	private List<PlankBreakController.Plank> m_Planks;

	// Token: 0x04000E12 RID: 3602
	private int m_PlankCount;

	// Token: 0x04000E13 RID: 3603
	private int m_BrokenPlankCount;

	// Token: 0x0200057A RID: 1402
	[Serializable]
	public class Plank
	{
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x001051D1 File Offset: 0x001033D1
		public int HashID
		{
			get
			{
				return this.BreakTrigger.GetHashCode();
			}
		}

		// Token: 0x040021F3 RID: 8691
		public EventTrigger BreakTrigger;

		// Token: 0x040021F4 RID: 8692
		public Transform AudioPosition;

		// Token: 0x040021F5 RID: 8693
		public Transform BreakPosition;

		// Token: 0x040021F6 RID: 8694
		public Breakable BreakablePlank;
	}
}
