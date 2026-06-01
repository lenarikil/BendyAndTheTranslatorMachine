using System;
using System.Collections;
using I2.Loc;
using TMPro;
using UnityEngine;

// Token: 0x02000031 RID: 49
public class VerticalTextLayout : MonoBehaviour
{
	// Token: 0x06000182 RID: 386 RVA: 0x0000860D File Offset: 0x0000680D
	private void Start()
	{
		if (!this.textMeshPro)
		{
			this.textMeshPro = base.GetComponent<TextMeshPro>();
		}
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00008628 File Offset: 0x00006828
	public void DoLayout(Localize loc)
	{
		base.StartCoroutine(this.LayoutVertically());
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00008637 File Offset: 0x00006837
	private IEnumerator LayoutVertically()
	{
		yield return null;
		string text = "";
		for (int i = 0; i < this.textMeshPro.text.Length; i++)
		{
			text = text + this.textMeshPro.text[i].ToString() + "\n";
		}
		this.textMeshPro.text = text;
		yield break;
	}

	// Token: 0x04000111 RID: 273
	public TextMeshPro textMeshPro;
}
