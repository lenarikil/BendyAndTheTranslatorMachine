using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x020001CF RID: 463
public class LightFixtureController : TMGMonoBehaviour
{
	// Token: 0x060013E2 RID: 5090 RVA: 0x0006CF1F File Offset: 0x0006B11F
	public override void Init()
	{
		if (!this.m_StartOn)
		{
			this.TurnOff();
		}
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x0006CF30 File Offset: 0x0006B130
	public void TurnOn()
	{
		this.m_LightRenderer.material.SetFloat("_LightOn", 1f);
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].gameObject.SetActive(true);
		}
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x0006CF84 File Offset: 0x0006B184
	public void TurnOff()
	{
		this.m_LightRenderer.material.SetFloat("_LightOn", 0f);
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			if (this.m_Lights[i] != null)
			{
				this.m_Lights[i].gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x0006CFEC File Offset: 0x0006B1EC
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040012B8 RID: 4792
	[Header("Start")]
	[SerializeField]
	private bool m_StartOn = true;

	// Token: 0x040012B9 RID: 4793
	[Header("Lights")]
	[SerializeField]
	private List<Light> m_Lights;

	// Token: 0x040012BA RID: 4794
	[Header("Renderer")]
	[SerializeField]
	private Renderer m_LightRenderer;
}
