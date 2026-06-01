using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000158 RID: 344
public class LightBulbController : TMGMonoBehaviour
{
	// Token: 0x1400007B RID: 123
	// (add) Token: 0x060010A7 RID: 4263 RVA: 0x0005F0D4 File Offset: 0x0005D2D4
	// (remove) Token: 0x060010A8 RID: 4264 RVA: 0x0005F10C File Offset: 0x0005D30C
	public event EventHandler OnTurnedOn;

	// Token: 0x1400007C RID: 124
	// (add) Token: 0x060010A9 RID: 4265 RVA: 0x0005F144 File Offset: 0x0005D344
	// (remove) Token: 0x060010AA RID: 4266 RVA: 0x0005F17C File Offset: 0x0005D37C
	public event EventHandler OnTurnedOff;

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x060010AB RID: 4267 RVA: 0x0005F1B1 File Offset: 0x0005D3B1
	public bool IsOn
	{
		get
		{
			return this.m_Light.enabled;
		}
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0005F1BE File Offset: 0x0005D3BE
	public override void InitOnComplete()
	{
		base.InitOnComplete();
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x0005F1C6 File Offset: 0x0005D3C6
	public void TurnOn()
	{
		this.m_LightRenderer.materials[this.m_MaterialIndex].SetInt("_LightOn", 1);
		this.m_Light.gameObject.SetActive(true);
		this.OnTurnedOn.Send(this);
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x0005F202 File Offset: 0x0005D402
	public void TurnOff()
	{
		this.m_LightRenderer.materials[this.m_MaterialIndex].SetInt("_LightOn", 0);
		this.m_Light.gameObject.SetActive(false);
		this.OnTurnedOff.Send(this);
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x0005F23E File Offset: 0x0005D43E
	protected override void OnDisposed()
	{
		this.OnTurnedOn = null;
		this.OnTurnedOff = null;
		base.OnDisposed();
	}

	// Token: 0x04000DEC RID: 3564
	[SerializeField]
	private Light m_Light;

	// Token: 0x04000DED RID: 3565
	[SerializeField]
	private MeshRenderer m_LightRenderer;

	// Token: 0x04000DEE RID: 3566
	[SerializeField]
	private int m_MaterialIndex = 1;
}
