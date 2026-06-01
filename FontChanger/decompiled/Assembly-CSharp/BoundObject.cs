using System;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class BoundObject : MonoBehaviour
{
	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000147 RID: 327 RVA: 0x000076D3 File Offset: 0x000058D3
	public bool includeLightsInBounds
	{
		get
		{
			return this._includeLightsInBounds;
		}
	}

	// Token: 0x06000148 RID: 328 RVA: 0x000076DB File Offset: 0x000058DB
	private void OnValidate()
	{
		this.bounds.center = base.transform.position;
		this.bounds.size = base.transform.localScale;
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00007709 File Offset: 0x00005909
	private void OnDrawGizmosSelected()
	{
		if (Application.isPlaying)
		{
			return;
		}
		Gizmos.color = (this.includeLightsInBounds ? Color.yellow : Color.cyan);
		Gizmos.DrawWireCube(this.bounds.center, this.bounds.size);
	}

	// Token: 0x040000F9 RID: 249
	[SerializeField]
	private bool _includeLightsInBounds = true;

	// Token: 0x040000FA RID: 250
	[HideInInspector]
	public Bounds bounds;
}
