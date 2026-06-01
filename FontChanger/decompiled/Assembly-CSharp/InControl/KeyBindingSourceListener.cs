using System;

namespace InControl
{
	// Token: 0x020002EE RID: 750
	public class KeyBindingSourceListener : BindingSourceListener
	{
		// Token: 0x06002020 RID: 8224 RVA: 0x000B3B08 File Offset: 0x000B1D08
		public void Reset()
		{
			this.detectFound.Clear();
			this.detectPhase = 0;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000B3B1C File Offset: 0x000B1D1C
		public BindingSource Listen(BindingListenOptions listenOptions, InputDevice device)
		{
			if (!listenOptions.IncludeKeys)
			{
				return null;
			}
			if (this.detectFound.IncludeCount > 0 && !this.detectFound.IsPressed && this.detectPhase == 2)
			{
				BindingSource bindingSource = new KeyBindingSource(this.detectFound);
				this.Reset();
				return bindingSource;
			}
			KeyCombo keyCombo = KeyCombo.Detect(listenOptions.IncludeModifiersAsFirstClassKeys);
			if (keyCombo.IncludeCount > 0)
			{
				if (this.detectPhase == 1)
				{
					this.detectFound = keyCombo;
					this.detectPhase = 2;
				}
			}
			else if (this.detectPhase == 0)
			{
				this.detectPhase = 1;
			}
			return null;
		}

		// Token: 0x04001B76 RID: 7030
		private KeyCombo detectFound;

		// Token: 0x04001B77 RID: 7031
		private int detectPhase;
	}
}
