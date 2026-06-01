using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class ProjectionPool
{
	// Token: 0x0600008F RID: 143 RVA: 0x00005032 File Offset: 0x00003232
	public static ProjectionPool GetPool(string Title)
	{
		return DynamicDecals.System.GetPool(Title);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0000503F File Offset: 0x0000323F
	public static ProjectionPool GetPool(int ID)
	{
		return DynamicDecals.System.GetPool(ID);
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000091 RID: 145 RVA: 0x0000504C File Offset: 0x0000324C
	public static ProjectionPool Default
	{
		get
		{
			if (ProjectionPool.defaultPool == null)
			{
				ProjectionPool.defaultPool = DynamicDecals.System.PoolFromInstance(DynamicDecals.System.Settings.pools[0]);
			}
			return ProjectionPool.defaultPool;
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000507A File Offset: 0x0000327A
	public ProjectionPool(PoolInstance Instance)
	{
		this.instance = Instance;
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000093 RID: 147 RVA: 0x00005089 File Offset: 0x00003289
	public string Title
	{
		get
		{
			return this.instance.title;
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000094 RID: 148 RVA: 0x00005096 File Offset: 0x00003296
	public int ID
	{
		get
		{
			return this.instance.id;
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000095 RID: 149 RVA: 0x000050A3 File Offset: 0x000032A3
	private int Limit
	{
		get
		{
			return this.instance.limits[QualitySettings.GetQualityLevel()];
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000096 RID: 150 RVA: 0x000050B6 File Offset: 0x000032B6
	internal Transform Parent
	{
		get
		{
			if (this.parent == null)
			{
				this.parent = new GameObject(this.instance.title + " Pool").transform;
			}
			return this.parent;
		}
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000050F4 File Offset: 0x000032F4
	internal void Update(float DeltaTime)
	{
		if (this.activePool != null && this.activePool.Count > 0)
		{
			for (int i = this.activePool.Count - 1; i >= 0; i--)
			{
				if (this.activePool[i].GameObject == null)
				{
					this.activePool.RemoveAt(i);
				}
				else
				{
					this.activePool[i].Update(DeltaTime);
				}
			}
		}
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00005168 File Offset: 0x00003368
	public bool CheckIntersecting(Vector3 Point, float intersectionStrength)
	{
		if (this.activePool != null && this.activePool.Count > 0)
		{
			for (int i = 0; i < this.activePool.Count; i++)
			{
				if (this.activePool[i].Projection.CheckIntersecting(Point) > intersectionStrength)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000051C0 File Offset: 0x000033C0
	public Projection Request(ProjectionType Type)
	{
		if (this.activePool == null)
		{
			this.activePool = new List<PoolItem>();
		}
		if (this.inactivePool != null && this.inactivePool.Count > 0)
		{
			PoolItem poolItem = this.inactivePool[0];
			this.inactivePool.RemoveAt(0);
			this.activePool.Add(poolItem);
			poolItem.Reset(Type);
			return poolItem.Projection;
		}
		if (this.activePool.Count < this.Limit)
		{
			PoolItem poolItem2 = new PoolItem(this);
			poolItem2.Reset(Type);
			this.activePool.Add(poolItem2);
			return poolItem2.Projection;
		}
		PoolItem poolItem3 = this.activePool[0];
		this.activePool.RemoveAt(0);
		this.activePool.Add(poolItem3);
		poolItem3.Reset(Type);
		return poolItem3.Projection;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00005290 File Offset: 0x00003490
	public Projection RequestCopy(Projection Projection)
	{
		if (Projection == null)
		{
			return null;
		}
		if (Projection.GetType() == typeof(Decal))
		{
			Decal decal = (Decal)this.Request(ProjectionType.Decal);
			decal.CopyAllProperties((Decal)Projection, true);
			return decal;
		}
		if (Projection.GetType() == typeof(Eraser))
		{
			Eraser eraser = (Eraser)this.Request(ProjectionType.Eraser);
			eraser.CopyAllProperties((Eraser)Projection);
			return eraser;
		}
		if (Projection.GetType() == typeof(OmniDecal))
		{
			OmniDecal omniDecal = (OmniDecal)this.Request(ProjectionType.OmniDecal);
			omniDecal.CopyAllProperties((OmniDecal)Projection, true);
			return omniDecal;
		}
		throw new NotImplementedException("Projection Type not recognized, If your implementing your own projection types, you need to implement a copy method like the projection types above");
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00005344 File Offset: 0x00003544
	public void Return(Projection Projection)
	{
		if (Projection.PoolItem != null)
		{
			this.Return(Projection.PoolItem);
		}
	}

	// Token: 0x0600009C RID: 156 RVA: 0x0000535C File Offset: 0x0000355C
	internal void Return(PoolItem Item)
	{
		if (this.inactivePool == null)
		{
			this.inactivePool = new List<PoolItem>();
		}
		this.activePool.Remove(Item);
		if (Item.GameObject != null)
		{
			Item.GameObject.SetActive(false);
		}
		this.inactivePool.Add(Item);
	}

	// Token: 0x04000072 RID: 114
	private static ProjectionPool defaultPool;

	// Token: 0x04000073 RID: 115
	private PoolInstance instance;

	// Token: 0x04000074 RID: 116
	private Transform parent;

	// Token: 0x04000075 RID: 117
	private List<PoolItem> activePool;

	// Token: 0x04000076 RID: 118
	private List<PoolItem> inactivePool;
}
