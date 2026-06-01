using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000236 RID: 566
	public class S13AudioScriptControl : S13AudioSource
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x0007E2D2 File Offset: 0x0007C4D2
		public override float Length
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0007E2D9 File Offset: 0x0007C4D9
		private void Awake()
		{
			this._audioSources = new AudioSource[0];
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0007E2E8 File Offset: 0x0007C4E8
		public override void Play()
		{
			this.startScript.UnitySource(0).pitch = S13AudioUtil.SemitoneToPitch(Random.Range(this.pitchMin, this.pitchMax));
			this.startScript.Play();
			this._randomLoop = Random.Range(0, this.loopScripts.Length);
			S13AudioSource s13AudioSource = this.loopScripts[this._randomLoop];
			s13AudioSource.UnitySource(0).pitch = S13AudioUtil.SemitoneToPitch(Random.Range(this.pitchMin, this.pitchMax));
			s13AudioSource.Play();
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0007E370 File Offset: 0x0007C570
		public override void Stop(bool ignoreFade)
		{
			this.loopScripts[this._randomLoop].Stop(ignoreFade);
			this.endScript.UnitySource(0).pitch = S13AudioUtil.SemitoneToPitch(Random.Range(this.pitchMin, this.pitchMax));
			this.endScript.audioEndedHandler = delegate(S13AudioSource audioSource)
			{
				if (this.audioEndedHandler != null)
				{
					this.audioEndedHandler(this);
				}
			};
			this.endScript.Play();
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0007E3D9 File Offset: 0x0007C5D9
		public override void Pause(bool ignoreFade)
		{
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0007E3DB File Offset: 0x0007C5DB
		public override void Resume()
		{
		}

		// Token: 0x040015A3 RID: 5539
		public S13AudioSource startScript;

		// Token: 0x040015A4 RID: 5540
		public S13AudioSource[] loopScripts;

		// Token: 0x040015A5 RID: 5541
		public S13AudioSource endScript;

		// Token: 0x040015A6 RID: 5542
		[AudioSlider("Pitch min (semitones)", -12f, 12f)]
		public float pitchMin;

		// Token: 0x040015A7 RID: 5543
		[AudioSlider("Pitch max (semitones)", -12f, 12f)]
		public float pitchMax;

		// Token: 0x040015A8 RID: 5544
		private int _randomLoop;
	}
}
