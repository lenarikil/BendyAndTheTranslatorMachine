using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200005B RID: 91
public class CH1MovingPictures : TMGMonoBehaviour
{
	// Token: 0x06000379 RID: 889 RVA: 0x00014AD6 File Offset: 0x00012CD6
	public override void Init()
	{
		base.Init();
		this.m_NextIndex = this.GetNextIndex();
		this.m_Mesh.material.mainTexture = this.m_Textures[this.m_CurrentIndex];
	}

	// Token: 0x0600037A RID: 890 RVA: 0x00014B0C File Offset: 0x00012D0C
	public void Update()
	{
		if (!this.m_Mesh.isVisible)
		{
			if (!this.m_IsImageChanged)
			{
				this.m_ResetTimer += Time.deltaTime;
				if (this.m_ResetTimer > this.m_TimerMax)
				{
					this.m_IsImageChanged = true;
					this.m_ResetTimer = 0f;
					while (this.m_NextIndex == this.m_CurrentIndex)
					{
						this.m_NextIndex = this.GetNextIndex();
					}
					this.m_CurrentIndex = this.m_NextIndex;
					this.m_Mesh.material.mainTexture = this.m_Textures[this.m_CurrentIndex];
					return;
				}
			}
		}
		else if (this.m_IsImageChanged)
		{
			this.m_IsImageChanged = false;
			this.m_ResetTimer = 0f;
		}
	}

	// Token: 0x0600037B RID: 891 RVA: 0x00014BCA File Offset: 0x00012DCA
	private int GetNextIndex()
	{
		return Random.Range(0, this.m_Textures.Count - 1);
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00014BDF File Offset: 0x00012DDF
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040002DF RID: 735
	[SerializeField]
	private MeshRenderer m_Mesh;

	// Token: 0x040002E0 RID: 736
	[Header("Textures")]
	[SerializeField]
	private List<Texture> m_Textures;

	// Token: 0x040002E1 RID: 737
	private float m_ResetTimer;

	// Token: 0x040002E2 RID: 738
	private float m_TimerMax = 2f;

	// Token: 0x040002E3 RID: 739
	private bool m_IsImageChanged;

	// Token: 0x040002E4 RID: 740
	private int m_CurrentIndex;

	// Token: 0x040002E5 RID: 741
	private int m_NextIndex;
}
