using System;
using UnityEngine;

// Token: 0x02000019 RID: 25
[ExecuteInEditMode]
public class ProjectionMask : MonoBehaviour
{
	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000105 RID: 261 RVA: 0x0000671B File Offset: 0x0000491B
	public bool Enabled
	{
		get
		{
			return this.source && this.source.enabled;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x06000106 RID: 262 RVA: 0x00006737 File Offset: 0x00004937
	// (set) Token: 0x06000107 RID: 263 RVA: 0x00006741 File Offset: 0x00004941
	public bool Layer1
	{
		get
		{
			return this.layers[0];
		}
		set
		{
			this.layers[0] = value;
			this.Mark();
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000108 RID: 264 RVA: 0x00006752 File Offset: 0x00004952
	// (set) Token: 0x06000109 RID: 265 RVA: 0x0000675C File Offset: 0x0000495C
	public bool Layer2
	{
		get
		{
			return this.layers[1];
		}
		set
		{
			this.layers[1] = value;
			this.Mark();
		}
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x0600010A RID: 266 RVA: 0x0000676D File Offset: 0x0000496D
	// (set) Token: 0x0600010B RID: 267 RVA: 0x00006777 File Offset: 0x00004977
	public bool Layer3
	{
		get
		{
			return this.layers[2];
		}
		set
		{
			this.layers[2] = value;
			this.Mark();
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x0600010C RID: 268 RVA: 0x00006788 File Offset: 0x00004988
	// (set) Token: 0x0600010D RID: 269 RVA: 0x00006792 File Offset: 0x00004992
	public bool Layer4
	{
		get
		{
			return this.layers[3];
		}
		set
		{
			this.layers[3] = value;
			this.Mark();
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x0600010E RID: 270 RVA: 0x000067A3 File Offset: 0x000049A3
	public Renderer Renderer
	{
		get
		{
			if (this.source)
			{
				return this.source;
			}
			return null;
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x0600010F RID: 271 RVA: 0x000067BA File Offset: 0x000049BA
	public int SubMeshCount
	{
		get
		{
			return this.subMeshCount;
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000110 RID: 272 RVA: 0x000067C4 File Offset: 0x000049C4
	public Bounds Bounds
	{
		get
		{
			if (!this.source)
			{
				return default(Bounds);
			}
			return this.source.bounds;
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000111 RID: 273 RVA: 0x000067F3 File Offset: 0x000049F3
	public bool VertExMotion
	{
		get
		{
			if (this.vertExMotion == null)
			{
				this.vertExMotion = new bool?(false);
			}
			return this.vertExMotion.Value;
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000112 RID: 274 RVA: 0x0000681C File Offset: 0x00004A1C
	public Material Material
	{
		get
		{
			if (this.marked || !this.material)
			{
				this.material = DynamicDecals.System.GetMaskMaterial(new MaskValue(this.layers[0], this.layers[1], this.layers[2], this.layers[3]));
				this.marked = false;
			}
			return this.material;
		}
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00006880 File Offset: 0x00004A80
	public void Mark()
	{
		this.marked = true;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00006889 File Offset: 0x00004A89
	private void OnEnable()
	{
		this.Initialize();
		this.Register();
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00006897 File Offset: 0x00004A97
	private void OnDisable()
	{
		this.Deregister();
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000068A0 File Offset: 0x00004AA0
	private void Initialize()
	{
		if (base.GetComponent<MeshRenderer>() != null)
		{
			this.source = base.GetComponent<MeshRenderer>();
			MeshFilter component = base.GetComponent<MeshFilter>();
			if (component != null)
			{
				Mesh sharedMesh = component.sharedMesh;
				if (sharedMesh != null)
				{
					this.subMeshCount = sharedMesh.subMeshCount;
				}
			}
		}
		if (base.GetComponent<SkinnedMeshRenderer>() != null)
		{
			this.source = base.GetComponent<SkinnedMeshRenderer>();
			this.subMeshCount = ((SkinnedMeshRenderer)this.source).sharedMesh.subMeshCount;
		}
		if (base.GetComponent<SpriteRenderer>() != null)
		{
			this.source = base.GetComponent<SpriteRenderer>();
			this.subMeshCount = 1;
		}
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00006949 File Offset: 0x00004B49
	private void Register()
	{
		DynamicDecals.System.AddMask(this);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00006956 File Offset: 0x00004B56
	private void Deregister()
	{
		DynamicDecals.System.RemoveMask(this);
	}

	// Token: 0x040000C6 RID: 198
	[SerializeField]
	private bool[] layers = new bool[4];

	// Token: 0x040000C7 RID: 199
	private Renderer source;

	// Token: 0x040000C8 RID: 200
	private int subMeshCount;

	// Token: 0x040000C9 RID: 201
	private bool? vertExMotion;

	// Token: 0x040000CA RID: 202
	private Material material;

	// Token: 0x040000CB RID: 203
	private bool marked = true;
}
