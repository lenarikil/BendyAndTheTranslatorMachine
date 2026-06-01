using System;
using System.Collections.Generic;
using S13Audio;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x02000141 RID: 321
[Serializable]
public class CharacterFootsteps : TMGAbstractDisposable
{
	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x0005B305 File Offset: 0x00059505
	public float StepInterval
	{
		get
		{
			return this.m_StepInterval;
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0005B30D File Offset: 0x0005950D
	public float RunstepLength
	{
		get
		{
			return this.m_RunstepLength;
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0005B315 File Offset: 0x00059515
	public FootstepTypes CurrentFootstepType
	{
		get
		{
			return this.m_CurrentFootstepType;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0005B31D File Offset: 0x0005951D
	// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x0005B325 File Offset: 0x00059525
	public S13Switch AudioSwitch { get; private set; }

	// Token: 0x06000FA8 RID: 4008 RVA: 0x0005B32E File Offset: 0x0005952E
	public void Init(List<FootstepsDataVO> dataVO)
	{
		if (!this.m_Active)
		{
			return;
		}
		this.m_FootstepDataVOs = dataVO;
		this.AudioSwitch = this.m_FootstepAudioPosition.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x0005B354 File Offset: 0x00059554
	public void SetFootstepType(FootstepTypes footstepType)
	{
		if (!this.m_Active)
		{
			return;
		}
		if (this.m_CurrentFootstepType == footstepType)
		{
			return;
		}
		int count = this.m_FootstepDataVOs.Count;
		for (int i = 0; i < count; i++)
		{
			FootstepsDataVO footstepsDataVO = this.m_FootstepDataVOs[i];
			if (footstepsDataVO.Type == footstepType)
			{
				this.m_CurrentFootstepType = footstepType;
				this.m_CurrentFootstepClips = footstepsDataVO.Clips;
				this.m_AudioID = footstepsDataVO.ID;
			}
		}
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x0005B3C4 File Offset: 0x000595C4
	public void ProgressStepCycle(float magnitude, float speed)
	{
		if (!this.m_Active)
		{
			return;
		}
		if (magnitude > 0f && (PlayerInput.MoveX() != 0f || PlayerInput.MoveY() != 0f))
		{
			this.m_IsMoving = true;
			this.m_StepCycle += (magnitude + speed) * Time.fixedDeltaTime;
		}
		else
		{
			this.PlayFootStepScuffAudio();
		}
		if (this.m_StepCycle <= this.m_NextStep)
		{
			return;
		}
		this.m_NextStep = this.m_StepCycle + this.m_StepInterval;
		this.AudioSwitch.Play(this.m_AudioID);
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x0005B452 File Offset: 0x00059652
	private void PlayFootStepScuffAudio()
	{
		if (!this.m_IsMoving)
		{
			return;
		}
		this.m_IsMoving = false;
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x0005B464 File Offset: 0x00059664
	public void PlayJumpAudio()
	{
		this.AudioSwitch.Play("jump");
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x0005B478 File Offset: 0x00059678
	public void PlayLandAudio()
	{
		string text = "land_wood";
		if (this.m_CurrentFootstepType == FootstepTypes.DIRT)
		{
			text = "land_dirt";
		}
		else if (this.m_CurrentFootstepType == FootstepTypes.METAL)
		{
			text = "land_metal";
		}
		else if (this.m_CurrentFootstepType == FootstepTypes.TILE)
		{
			text = "land_tile";
		}
		this.AudioSwitch.Play(text);
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x0005B4CC File Offset: 0x000596CC
	protected override void OnDisposed()
	{
		if (this.m_FootstepDataVOs != null)
		{
			for (int i = 0; i < this.m_FootstepDataVOs.Count; i++)
			{
				this.m_FootstepDataVOs[i].Dispose();
			}
			this.m_FootstepDataVOs.Clear();
			this.m_FootstepDataVOs = null;
		}
		if (this.m_CurrentFootstepClips != null)
		{
			this.m_CurrentFootstepClips = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000D3B RID: 3387
	[SerializeField]
	private Transform m_FootstepAudioPosition;

	// Token: 0x04000D3C RID: 3388
	[SerializeField]
	private bool m_Active;

	// Token: 0x04000D3D RID: 3389
	[SerializeField]
	private float m_StepInterval = 8f;

	// Token: 0x04000D3E RID: 3390
	[SerializeField]
	private float m_RunstepLength = 0.7f;

	// Token: 0x04000D3F RID: 3391
	[SerializeField]
	private List<CharacterFootsteps.LandClips> m_LandClips;

	// Token: 0x04000D40 RID: 3392
	private List<FootstepsDataVO> m_FootstepDataVOs;

	// Token: 0x04000D41 RID: 3393
	private FootstepTypes m_CurrentFootstepType;

	// Token: 0x04000D42 RID: 3394
	private AudioClip[] m_CurrentFootstepClips;

	// Token: 0x04000D43 RID: 3395
	private float m_StepCycle;

	// Token: 0x04000D44 RID: 3396
	private float m_NextStep;

	// Token: 0x04000D45 RID: 3397
	private bool m_IsMoving;

	// Token: 0x04000D47 RID: 3399
	private string m_AudioID;

	// Token: 0x02000572 RID: 1394
	[Serializable]
	public class LandClips
	{
		// Token: 0x040021D9 RID: 8665
		public FootstepTypes Type;

		// Token: 0x040021DA RID: 8666
		public List<AudioClip> Clips;

		// Token: 0x040021DB RID: 8667
		public string ID;
	}
}
