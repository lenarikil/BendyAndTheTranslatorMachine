using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200015E RID: 350
public class MeshDisablerController : TMGMonoBehaviour
{
	// Token: 0x060010E3 RID: 4323 RVA: 0x00060338 File Offset: 0x0005E538
	public void SetMeshEnabled(bool isEnabled)
	{
		if (this.m_renderer == null)
		{
			this.m_renderer = base.GetComponent<MeshRenderer>();
			if (this.m_renderer == null)
			{
				this.m_renderer = base.GetComponentInChildren<MeshRenderer>();
			}
			if (this.m_renderer != null)
			{
				this.m_renderer.enabled = isEnabled;
				return;
			}
		}
		else
		{
			this.m_renderer.enabled = isEnabled;
		}
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x000603A0 File Offset: 0x0005E5A0
	public void SetSkinnedMeshEnabled(bool isEnabled)
	{
		if (this.m_renderer == null)
		{
			this.m_renderer = base.GetComponent<SkinnedMeshRenderer>();
			if (this.m_renderer == null)
			{
				this.m_renderer = base.GetComponentInChildren<SkinnedMeshRenderer>();
			}
			if (this.m_renderer != null)
			{
				this.m_renderer.enabled = isEnabled;
				return;
			}
		}
		else
		{
			this.m_renderer.enabled = isEnabled;
		}
	}

	// Token: 0x04000E10 RID: 3600
	private Renderer m_renderer;
}
