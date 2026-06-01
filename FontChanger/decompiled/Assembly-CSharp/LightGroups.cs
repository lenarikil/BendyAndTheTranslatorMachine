using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class LightGroups : MonoBehaviour
{
	// Token: 0x0600013C RID: 316 RVA: 0x0000750B File Offset: 0x0000570B
	private void OnValidate()
	{
		this.lightGroups.Clear();
		this.lightGroups.AddRange(base.GetComponentsInChildren<LightGroup>());
	}

	// Token: 0x0600013D RID: 317 RVA: 0x0000752C File Offset: 0x0000572C
	public void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		foreach (LightGroup lightGroup in this.lightGroups)
		{
			if (lightGroup)
			{
				lightGroup.OnDrawGizmosSelected();
			}
		}
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00007590 File Offset: 0x00005790
	public void TurnLightGroupOn(string groupName)
	{
		this.ToggleLightGroup(groupName, true);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000759A File Offset: 0x0000579A
	public void TrunLightGroupOff(string groupName)
	{
		this.ToggleLightGroup(groupName, false);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x000075A4 File Offset: 0x000057A4
	public void TurnLightGroupOn(GameObject groupParentObject)
	{
		this.ToggleLightGroup(groupParentObject, true);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x000075AE File Offset: 0x000057AE
	public void TurnLightGroupOff(GameObject groupParentObject)
	{
		this.ToggleLightGroup(groupParentObject, false);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000075B8 File Offset: 0x000057B8
	private void ToggleLightGroup(string groupName, bool turnOn = true)
	{
		foreach (LightGroup lightGroup in this.lightGroups)
		{
			if (lightGroup.name.ToLower() == groupName.ToLower())
			{
				lightGroup.ToggleLightGroup(turnOn);
				break;
			}
		}
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00007628 File Offset: 0x00005828
	private void ToggleLightGroup(GameObject groupParent, bool turnOn = true)
	{
		foreach (LightGroup lightGroup in this.lightGroups)
		{
			if (lightGroup.gameObject == groupParent)
			{
				lightGroup.ToggleLightGroup(turnOn);
				break;
			}
		}
	}

	// Token: 0x040000F7 RID: 247
	public List<LightGroup> lightGroups;
}
