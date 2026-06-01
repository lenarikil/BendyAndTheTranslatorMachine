using System;
using TMG.Core;

// Token: 0x0200017E RID: 382
public class SpriteLookupDataVO : TMGAbstractDisposable
{
	// Token: 0x0600113C RID: 4412 RVA: 0x00062551 File Offset: 0x00060751
	public static SpriteLookupDataVO Create(string lookup, string sprite)
	{
		return new SpriteLookupDataVO(lookup, sprite);
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0006255A File Offset: 0x0006075A
	public SpriteLookupDataVO(string lookup, string sprite)
	{
		this.Lookup = lookup;
		this.Sprite = sprite;
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x00062570 File Offset: 0x00060770
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001091 RID: 4241
	public string Lookup;

	// Token: 0x04001092 RID: 4242
	public string Sprite;
}
