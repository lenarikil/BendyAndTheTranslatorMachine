using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000AA RID: 170
public class CH3LiftButton : TMGMonoBehaviour
{
	// Token: 0x1400001A RID: 26
	// (add) Token: 0x060007CE RID: 1998 RVA: 0x00032664 File Offset: 0x00030864
	// (remove) Token: 0x060007CF RID: 1999 RVA: 0x0003269C File Offset: 0x0003089C
	public event EventHandler OnPressed;

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060007D0 RID: 2000 RVA: 0x000326D1 File Offset: 0x000308D1
	public CH3LiftContainer Floor
	{
		get
		{
			return this.m_Floor;
		}
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x000326D9 File Offset: 0x000308D9
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Button.SetActive(false);
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x000326ED File Offset: 0x000308ED
	public void Enable()
	{
		this.m_Button.SetActive(true);
		this.m_Button.OnInteracted -= this.HandleButtonOnInteracted;
		this.m_Button.OnInteracted += this.HandleButtonOnInteracted;
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x00032729 File Offset: 0x00030929
	private void HandleButtonOnInteracted(object sender, EventArgs e)
	{
		base.DebugLog("[LIFT BUTTON] - (" + base.gameObject.name + ") OnPressed Sent");
		this.OnPressed.Send(this);
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x00032757 File Offset: 0x00030957
	public void Disable()
	{
		this.m_Button.SetActive(false);
		this.m_Button.OnInteracted -= this.HandleButtonOnInteracted;
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x0003277C File Offset: 0x0003097C
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006F6 RID: 1782
	[SerializeField]
	private Interactable m_Button;

	// Token: 0x040006F7 RID: 1783
	[SerializeField]
	private CH3LiftContainer m_Floor;
}
