using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003B RID: 59
[ExecuteInEditMode]
public class PAExclusionZone : MonoBehaviour
{
	// Token: 0x060001CF RID: 463 RVA: 0x0000A344 File Offset: 0x00008544
	public static void RegisterZone(PAExclusionZone zone)
	{
		if (PAExclusionZone.exclusionZones == null)
		{
			PAExclusionZone.exclusionZones = new List<PAExclusionZone>();
		}
		if (!PAExclusionZone.exclusionZones.Contains(zone))
		{
			PAExclusionZone.exclusionZones.Add(zone);
		}
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000A370 File Offset: 0x00008570
	public static void UnregisterZone(PAExclusionZone zone)
	{
		if (PAExclusionZone.exclusionZones != null && PAExclusionZone.exclusionZones.Contains(zone))
		{
			PAExclusionZone.exclusionZones.Remove(zone);
		}
		PAExclusionZone.exclusionZones.RemoveAll((PAExclusionZone obj) => obj == null);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000A3C7 File Offset: 0x000085C7
	private void OnEnable()
	{
		PAExclusionZone.RegisterZone(this);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000A3CF File Offset: 0x000085CF
	private void OnDisable()
	{
		PAExclusionZone.UnregisterZone(this);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000A3D7 File Offset: 0x000085D7
	private void OnDrawGizmos()
	{
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000A3DC File Offset: 0x000085DC
	private Bounds bounds
	{
		get
		{
			Vector3 vector = Vector3.Max(base.transform.TransformPoint(Vector3.right * 0.5f), base.transform.TransformPoint(Vector3.left * 0.5f));
			vector = Vector3.Max(base.transform.TransformPoint(Vector3.up * 0.5f), vector);
			vector = Vector3.Max(base.transform.TransformPoint(Vector3.down * 0.5f), vector);
			vector = Vector3.Max(base.transform.TransformPoint(Vector3.forward * 0.5f), vector);
			vector = Vector3.Max(base.transform.TransformPoint(Vector3.back * 0.5f), vector);
			return new Bounds(base.transform.position, (vector - base.transform.position) * 2f);
		}
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000A4D2 File Offset: 0x000086D2
	private static Vector3 ClosestPointOnBounds(Bounds bounds, Vector3 point)
	{
		return bounds.ClosestPoint(point);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000A4DC File Offset: 0x000086DC
	public static bool GetExclusionZones(ref PAExclusionZone[] zones, Vector3 position, Bounds checkBounds, int layer)
	{
		bool flag = false;
		for (int i = 0; i < zones.Length; i++)
		{
			zones[i] = null;
		}
		if (PAExclusionZone.exclusionZones == null)
		{
			return flag;
		}
		for (int j = 0; j < PAExclusionZone.exclusionZones.Count; j++)
		{
			PAExclusionZone paexclusionZone = PAExclusionZone.exclusionZones[j];
			if (checkBounds.Intersects(paexclusionZone.bounds) && ((1 << layer) & paexclusionZone.affectsLayers) != 0)
			{
				flag = true;
				for (int k = 0; k < zones.Length; k++)
				{
					if (zones[k] == null)
					{
						zones[k] = paexclusionZone;
						break;
					}
					float num = Vector3.SqrMagnitude(PAExclusionZone.ClosestPointOnBounds(paexclusionZone.bounds, position) - position);
					float num2 = Vector3.SqrMagnitude(PAExclusionZone.ClosestPointOnBounds(zones[k].bounds, position) - position);
					if ((paexclusionZone.important && !zones[k].important) || (paexclusionZone.important == zones[k].important && num < num2))
					{
						for (int l = zones.Length - 1; l > k; l--)
						{
							zones[l] = zones[l - 1];
						}
						zones[k] = paexclusionZone;
						break;
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000A61B File Offset: 0x0000881B
	public static PAExclusionZone Create(string name)
	{
		return new GameObject(name).AddComponent<PAExclusionZone>();
	}

	// Token: 0x04000150 RID: 336
	public static List<PAExclusionZone> exclusionZones;

	// Token: 0x04000151 RID: 337
	public LayerMask affectsLayers = -1;

	// Token: 0x04000152 RID: 338
	public Vector3 edgeThreshold = new Vector3(0.9f, 0.9f, 0.9f);

	// Token: 0x04000153 RID: 339
	public bool important;
}
