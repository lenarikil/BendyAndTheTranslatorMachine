using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ai
{
	// Token: 0x0200022A RID: 554
	public class AiThoughtMachine : AiThoughtMachineBehaviour
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x0007AB86 File Offset: 0x00078D86
		// (set) Token: 0x060016EB RID: 5867 RVA: 0x0007AB8E File Offset: 0x00078D8E
		public bool IsActive { get; private set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x0007AB97 File Offset: 0x00078D97
		// (set) Token: 0x060016ED RID: 5869 RVA: 0x0007AB9F File Offset: 0x00078D9F
		public AiThought CurrentThought { get; private set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x0007ABA8 File Offset: 0x00078DA8
		// (set) Token: 0x060016EF RID: 5871 RVA: 0x0007ABB0 File Offset: 0x00078DB0
		public AiThought PreviousThought { get; private set; }

		// Token: 0x060016F0 RID: 5872 RVA: 0x0007ABB9 File Offset: 0x00078DB9
		public override void Activate()
		{
			base.Activate();
			this.IsActive = true;
			this.InitThoughtMachine();
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x0007ABCE File Offset: 0x00078DCE
		private void InitThoughtMachine()
		{
			this.ClearThoughtCoroutines();
			this.m_ThoughtCoroutines = new List<IEnumerator>();
			this.m_ThoughtIndexCount = Enum.GetValues(typeof(AiThought)).Length;
			this.InitThoughtCoroutines();
			this.TriggerNextThoughtCoroutine();
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x0007AC08 File Offset: 0x00078E08
		private void InitThoughtCoroutines()
		{
			this.m_ThoughtCoroutines.Clear();
			this.m_ThoughtCoroutinesIndex = -1;
			for (int i = 0; i < this.m_ThoughtIndexCount; i++)
			{
				AiThought aiThought = (AiThought)i;
				string text = "T_Enter" + aiThought.ToString();
				string text2 = "T_" + aiThought.ToString();
				this.m_ThoughtCoroutines.Add(this.OnEnterThought(i, text, text2));
			}
			this.m_ThoughtCoroutines.Add(this.ResetThoughtCoroutines());
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x0007AC8F File Offset: 0x00078E8F
		private void TriggerNextThoughtCoroutine()
		{
			this.m_ThoughtCoroutinesIndex++;
			base.StartCoroutine(this.m_ThoughtCoroutines[this.m_ThoughtCoroutinesIndex]);
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0007ACB7 File Offset: 0x00078EB7
		private IEnumerator Thoughts()
		{
			while (!base.IsDisposed)
			{
				int num;
				for (int i = 0; i < this.m_ThoughtCoroutines.Count; i = num + 1)
				{
					yield return base.StartCoroutine(this.m_ThoughtCoroutines[i]);
					num = i;
				}
				yield return new WaitForEndOfFrame();
			}
			yield break;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x0007ACC6 File Offset: 0x00078EC6
		private IEnumerator OnEnterThought(int _currentThought, string _enter, string _behaviour)
		{
			bool hasEnteredThought = true;
			while (this.CurrentThought == (AiThought)_currentThought)
			{
				while (GameManager.Instance.isPaused)
				{
					yield return null;
				}
				if (!this.IsActive || base.IsDisposed)
				{
					yield break;
				}
				if (hasEnteredThought)
				{
					base.Invoke(_enter, 0f);
					hasEnteredThought = false;
				}
				base.Invoke(_behaviour, 0f);
				if (this.CurrentThought == AiThought.Die || _currentThought == 10)
				{
					yield break;
				}
				yield return new WaitForEndOfFrame();
			}
			this.TriggerNextThoughtCoroutine();
			yield break;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x0007ACEA File Offset: 0x00078EEA
		private IEnumerator ResetThoughtCoroutines()
		{
			this.InitThoughtCoroutines();
			this.TriggerNextThoughtCoroutine();
			yield return null;
			yield break;
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x0007ACF9 File Offset: 0x00078EF9
		public void SetThought(int _index)
		{
			this.SetThought((AiThought)_index);
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x0007AD02 File Offset: 0x00078F02
		public void SetThought(AiThought _thought)
		{
			if (_thought != this.CurrentThought)
			{
				this.PreviousThought = this.CurrentThought;
				this.CurrentThought = _thought;
			}
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x0007AD20 File Offset: 0x00078F20
		public void RevertToPreviousThought()
		{
			this.SetThought(this.PreviousThought);
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x0007AD2E File Offset: 0x00078F2E
		public bool IsInThought(int _index)
		{
			return this.IsInThought((AiThought)_index);
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x0007AD37 File Offset: 0x00078F37
		public bool IsInThought(AiThought _thought)
		{
			return _thought == this.CurrentThought;
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x0007AD42 File Offset: 0x00078F42
		public bool WasInThought(int _index)
		{
			return this.WasInThought((AiThought)_index);
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x0007AD4B File Offset: 0x00078F4B
		public bool WasInThought(AiThought _thought)
		{
			return _thought == this.PreviousThought;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x0007AD56 File Offset: 0x00078F56
		public void StartStateMachine()
		{
			this.IsActive = true;
			this.TriggerNextThoughtCoroutine();
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x0007AD65 File Offset: 0x00078F65
		public void StopStateMachine()
		{
			this.IsActive = false;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x0007AD6E File Offset: 0x00078F6E
		private void ClearThoughtCoroutines()
		{
			if (this.m_ThoughtCoroutines != null)
			{
				this.m_ThoughtCoroutines.Clear();
				this.m_ThoughtCoroutines = null;
			}
		}

		// Token: 0x04001513 RID: 5395
		[Header("Debug Options")]
		[SerializeField]
		protected bool m_CanDebug = true;

		// Token: 0x04001517 RID: 5399
		private const string m_ThoughtEnterPrefix = "T_Enter";

		// Token: 0x04001518 RID: 5400
		private const string m_ThoughtBehaviourPrefix = "T_";

		// Token: 0x04001519 RID: 5401
		private List<IEnumerator> m_ThoughtCoroutines;

		// Token: 0x0400151A RID: 5402
		private int m_ThoughtCoroutinesIndex;

		// Token: 0x0400151B RID: 5403
		private int m_ThoughtIndexCount;
	}
}
