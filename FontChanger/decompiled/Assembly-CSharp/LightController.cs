using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class LightController : TMGMonoBehaviour
{
	// Token: 0x1400007D RID: 125
	// (add) Token: 0x060010B1 RID: 4273 RVA: 0x0005F264 File Offset: 0x0005D464
	// (remove) Token: 0x060010B2 RID: 4274 RVA: 0x0005F29C File Offset: 0x0005D49C
	public event EventHandler OnTurnedOn;

	// Token: 0x1400007E RID: 126
	// (add) Token: 0x060010B3 RID: 4275 RVA: 0x0005F2D4 File Offset: 0x0005D4D4
	// (remove) Token: 0x060010B4 RID: 4276 RVA: 0x0005F30C File Offset: 0x0005D50C
	public event EventHandler OnTurnedOff;

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0005F341 File Offset: 0x0005D541
	// (set) Token: 0x060010B6 RID: 4278 RVA: 0x0005F349 File Offset: 0x0005D549
	public bool IsOn { get; private set; }

	// Token: 0x060010B7 RID: 4279 RVA: 0x0005F352 File Offset: 0x0005D552
	public override void InitOnComplete()
	{
		base.InitOnComplete();
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x0005F35C File Offset: 0x0005D55C
	public void TurnOn()
	{
		this.m_LightRenderer.materials[this.m_MaterialIndex].SetInt("_LightOn", 1);
		this.IsOn = true;
		for (int i = 0; i < this.m_Lights.Length; i++)
		{
			this.m_Lights[i].gameObject.SetActive(true);
		}
		this.OnTurnedOn.Send(this);
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0005F3C0 File Offset: 0x0005D5C0
	public void TurnOff()
	{
		this.m_LightRenderer.materials[this.m_MaterialIndex].SetInt("_LightOn", 0);
		this.IsOn = false;
		for (int i = 0; i < this.m_Lights.Length; i++)
		{
			this.m_Lights[i].gameObject.SetActive(false);
		}
		this.OnTurnedOff.Send(this);
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0005F423 File Offset: 0x0005D623
	protected override void OnDisposed()
	{
		this.OnTurnedOn = null;
		this.OnTurnedOff = null;
		base.OnDisposed();
	}

	// Token: 0x04000DF1 RID: 3569
	[SerializeField]
	private Light[] m_Lights;

	// Token: 0x04000DF2 RID: 3570
	[SerializeField]
	private MeshRenderer m_LightRenderer;

	// Token: 0x04000DF3 RID: 3571
	[SerializeField]
	private int m_MaterialIndex = 1;
}
