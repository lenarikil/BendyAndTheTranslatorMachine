using System;
using UnityEngine;

// Token: 0x0200001B RID: 27
[AttributeUsage(AttributeTargets.Method)]
public class InspectorButton : PropertyAttribute
{
	// Token: 0x0600011B RID: 283 RVA: 0x0000699D File Offset: 0x00004B9D
	public InspectorButton(string buttonName = null)
	{
		this.buttonName = buttonName;
	}

	// Token: 0x040000D0 RID: 208
	public string buttonName;
}
