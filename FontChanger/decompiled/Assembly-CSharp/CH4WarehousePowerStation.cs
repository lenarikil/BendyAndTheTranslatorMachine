using System;
using UnityEngine;

// Token: 0x020000DD RID: 221
public class CH4WarehousePowerStation : BaseController
{
	// Token: 0x14000038 RID: 56
	// (add) Token: 0x06000A74 RID: 2676 RVA: 0x00041E00 File Offset: 0x00040000
	// (remove) Token: 0x06000A75 RID: 2677 RVA: 0x00041E38 File Offset: 0x00040038
	public event EventHandler OnPowerActivated;

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00041E6D File Offset: 0x0004006D
	public int ActiveLights
	{
		get
		{
			return this.m_ActiveLights;
		}
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x00041E78 File Offset: 0x00040078
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_PowerCables.Length; i++)
		{
			this.m_PowerCables[i].material.SetFloat("_Shimmer", 0f);
		}
		for (int j = 0; j < this.m_Levers.Length; j++)
		{
			this.m_Levers[j].Disable();
			this.m_Levers[j].TurnOnLights(true);
		}
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x00041EE8 File Offset: 0x000400E8
	public void ActivatePower()
	{
		if (this.m_IsComplete)
		{
			return;
		}
		this.m_PowerCables[this.m_ActiveLights].material.SetFloat("_Shimmer", 1f);
		CH3LeverLight ch3LeverLight = this.m_Levers[this.m_ActiveLights];
		ch3LeverLight.OnComplete += this.HandleLeverOnComplete;
		ch3LeverLight.Activate(false);
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x00041F44 File Offset: 0x00040144
	public void ForceActivatePower()
	{
		this.m_PowerCables[this.m_ActiveLights].material.SetFloat("_Shimmer", 0f);
		this.m_Levers[this.m_ActiveLights].ForceComplete();
		this.m_ActiveLights++;
		this.CheckComplete();
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x00041F98 File Offset: 0x00040198
	private void HandleLeverOnComplete(object sender, EventArgs e)
	{
		this.m_Levers[this.m_ActiveLights].OnComplete -= this.HandleLeverOnComplete;
		this.m_PowerCables[this.m_ActiveLights].material.SetFloat("_Shimmer", 0f);
		this.OnPowerActivated.Send(this);
		this.m_ActiveLights++;
		this.CheckComplete();
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00042004 File Offset: 0x00040204
	private void CheckComplete()
	{
		if (this.m_ActiveLights >= this.m_MaxLights)
		{
			this.m_IsComplete = true;
			base.Dispose();
		}
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x00042021 File Offset: 0x00040221
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400093B RID: 2363
	[SerializeField]
	private CH3LeverLight[] m_Levers;

	// Token: 0x0400093C RID: 2364
	[SerializeField]
	private MeshRenderer[] m_PowerCables;

	// Token: 0x0400093D RID: 2365
	private int m_ActiveLights;

	// Token: 0x0400093E RID: 2366
	private int m_MaxLights = 4;

	// Token: 0x0400093F RID: 2367
	private bool m_IsComplete;
}
