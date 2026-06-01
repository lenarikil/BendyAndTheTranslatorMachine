using System;

namespace InControl
{
	// Token: 0x020002FF RID: 767
	public class InputControl : OneAxisInputControl
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x000B764A File Offset: 0x000B584A
		// (set) Token: 0x0600210E RID: 8462 RVA: 0x000B7652 File Offset: 0x000B5852
		public string Handle { get; protected set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600210F RID: 8463 RVA: 0x000B765B File Offset: 0x000B585B
		// (set) Token: 0x06002110 RID: 8464 RVA: 0x000B7663 File Offset: 0x000B5863
		public InputControlType Target { get; protected set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x000B766C File Offset: 0x000B586C
		// (set) Token: 0x06002112 RID: 8466 RVA: 0x000B7674 File Offset: 0x000B5874
		public bool IsButton { get; protected set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x000B767D File Offset: 0x000B587D
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x000B7685 File Offset: 0x000B5885
		public bool IsAnalog { get; protected set; }

		// Token: 0x06002115 RID: 8469 RVA: 0x000B768E File Offset: 0x000B588E
		private InputControl()
		{
			this.Handle = "None";
			this.Target = InputControlType.None;
			this.Passive = false;
			this.IsButton = false;
			this.IsAnalog = false;
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x000B76BD File Offset: 0x000B58BD
		public InputControl(string handle, InputControlType target)
		{
			this.Handle = handle;
			this.Target = target;
			this.Passive = false;
			this.IsButton = Utility.TargetIsButton(target);
			this.IsAnalog = !this.IsButton;
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x000B76F5 File Offset: 0x000B58F5
		public InputControl(string handle, InputControlType target, bool passive)
			: this(handle, target)
		{
			this.Passive = passive;
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x000B7706 File Offset: 0x000B5906
		internal void SetZeroTick()
		{
			this.zeroTick = base.UpdateTick;
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x000B7714 File Offset: 0x000B5914
		internal bool IsOnZeroTick
		{
			get
			{
				return base.UpdateTick == this.zeroTick;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x000B7724 File Offset: 0x000B5924
		public bool IsStandard
		{
			get
			{
				return Utility.TargetIsStandard(this.Target);
			}
		}

		// Token: 0x04001BEC RID: 7148
		public static readonly InputControl Null = new InputControl
		{
			isNullControl = true
		};

		// Token: 0x04001BEF RID: 7151
		public bool Passive;

		// Token: 0x04001BF2 RID: 7154
		private ulong zeroTick;
	}
}
