using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200003C RID: 60
[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
public class PAParticleField : MonoBehaviour
{
	// Token: 0x1700006A RID: 106
	// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000A656 File Offset: 0x00008856
	// (set) Token: 0x060001DA RID: 474 RVA: 0x0000A65E File Offset: 0x0000885E
	public int seed
	{
		get
		{
			return this.mSeed;
		}
		set
		{
			if (this.mSeed != value)
			{
				this.mSeed = value;
				this.meshIsDirtyMask |= MeshFlags.Seed;
			}
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x060001DB RID: 475 RVA: 0x0000A67F File Offset: 0x0000887F
	// (set) Token: 0x060001DC RID: 476 RVA: 0x0000A687 File Offset: 0x00008887
	public PAParticleField.ParticleType generatorType
	{
		get
		{
			return this.mGeneratorType;
		}
		set
		{
			if (this.mGeneratorType != value)
			{
				this.mGeneratorType = value;
				this.meshIsDirtyMask |= MeshFlags.Generator;
			}
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x060001DD RID: 477 RVA: 0x0000A6A7 File Offset: 0x000088A7
	// (set) Token: 0x060001DE RID: 478 RVA: 0x0000A6B0 File Offset: 0x000088B0
	public int particleCount
	{
		get
		{
			return this.mParticleCount;
		}
		set
		{
			if (this.meshGenerator)
			{
				value = this.meshGenerator.GetClampedParticleCount(value);
			}
			else
			{
				value = Mathf.Clamp(value, 0, 16250);
			}
			if (this.mParticleCount != value)
			{
				this.mParticleCount = value;
				this.meshIsDirtyMask |= MeshFlags.Count;
			}
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x060001DF RID: 479 RVA: 0x0000A706 File Offset: 0x00008906
	// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000A70E File Offset: 0x0000890E
	public float particleCountMask
	{
		get
		{
			return this.mParticleCountMask;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.mParticleCountMask != value)
			{
				this.mParticleCountMask = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000A72F File Offset: 0x0000892F
	// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000A737 File Offset: 0x00008937
	public Vector3 fieldSize
	{
		get
		{
			return this.mFieldSize;
		}
		set
		{
			if (this.mFieldSize != value)
			{
				this.mFieldSize = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000A755 File Offset: 0x00008955
	// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000A760 File Offset: 0x00008960
	public Vector3 edgeThreshold
	{
		get
		{
			return this.mEdgeThreshold;
		}
		set
		{
			value.x = Mathf.Clamp01(value.x);
			value.y = Mathf.Clamp01(value.y);
			value.z = Mathf.Clamp01(value.z);
			if (this.mEdgeThreshold != value)
			{
				this.mEdgeThreshold = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000A7BF File Offset: 0x000089BF
	// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000A7C7 File Offset: 0x000089C7
	public PAParticleField.SimulationSpace simulationSpace
	{
		get
		{
			return this.mSimulationSpace;
		}
		set
		{
			if (this.mSimulationSpace != value)
			{
				this.mSimulationSpace = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000A7E0 File Offset: 0x000089E0
	// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000A7E8 File Offset: 0x000089E8
	public PAParticleField.Shape shape
	{
		get
		{
			return this.mShape;
		}
		set
		{
			if (this.mShape != value)
			{
				this.mShape = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000A801 File Offset: 0x00008A01
	// (set) Token: 0x060001EA RID: 490 RVA: 0x0000A809 File Offset: 0x00008A09
	public PAParticleField.EdgeMode edgeMode
	{
		get
		{
			return this.mEdgeMode;
		}
		set
		{
			if (this.mEdgeMode != value)
			{
				this.mEdgeMode = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x060001EB RID: 491 RVA: 0x0000A822 File Offset: 0x00008A22
	// (set) Token: 0x060001EC RID: 492 RVA: 0x0000A82A File Offset: 0x00008A2A
	public bool useExclusionZones
	{
		get
		{
			return this.mUseExclusionZones;
		}
		set
		{
			if (this.mUseExclusionZones != value)
			{
				this.mUseExclusionZones = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x060001ED RID: 493 RVA: 0x0000A843 File Offset: 0x00008A43
	// (set) Token: 0x060001EE RID: 494 RVA: 0x0000A84B File Offset: 0x00008A4B
	public Transform exclusionAnchorOverride
	{
		get
		{
			return this.mExclusionAnchorOverride;
		}
		set
		{
			if (this.mExclusionAnchorOverride != value)
			{
				this.mExclusionAnchorOverride = value;
			}
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060001EF RID: 495 RVA: 0x0000A862 File Offset: 0x00008A62
	// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000A86A File Offset: 0x00008A6A
	public Color color
	{
		get
		{
			return this.mColor;
		}
		set
		{
			if (this.mColor != value)
			{
				this.mColor = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000A888 File Offset: 0x00008A88
	// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000A898 File Offset: 0x00008A98
	public float alpha
	{
		get
		{
			return this.color.a;
		}
		set
		{
			if (this.color.a != value)
			{
				Color color = this.color;
				color.a = value;
				this.color = color;
			}
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000A8C9 File Offset: 0x00008AC9
	// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000A8D1 File Offset: 0x00008AD1
	public float speed
	{
		get
		{
			return this.mSpeed;
		}
		set
		{
			if (this.mSpeed != value)
			{
				this.mSpeed = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000A8EA File Offset: 0x00008AEA
	// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000A8F2 File Offset: 0x00008AF2
	public Vector3 speedMask
	{
		get
		{
			return this.mSpeedMask;
		}
		set
		{
			if (this.mSpeedMask != value)
			{
				this.mSpeedMask = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000A910 File Offset: 0x00008B10
	// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000A918 File Offset: 0x00008B18
	public Vector2 particleSize
	{
		get
		{
			return this.mParticleSize;
		}
		set
		{
			if (this.mParticleSize != value)
			{
				this.mParticleSize = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000A936 File Offset: 0x00008B36
	// (set) Token: 0x060001FA RID: 506 RVA: 0x0000A93E File Offset: 0x00008B3E
	public bool stretchedBillboard
	{
		get
		{
			return this.mStretchedBillboard;
		}
		set
		{
			if (this.mStretchedBillboard != value)
			{
				this.mStretchedBillboard = value;
				if (value)
				{
					this.mCustomUpDirection = false;
					this.mSpin = false;
				}
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x060001FB RID: 507 RVA: 0x0000A968 File Offset: 0x00008B68
	// (set) Token: 0x060001FC RID: 508 RVA: 0x0000A970 File Offset: 0x00008B70
	public float speedScaleMultiplier
	{
		get
		{
			return this.mSpeedScaleMultiplier;
		}
		set
		{
			if (this.mSpeedScaleMultiplier != value)
			{
				this.mSpeedScaleMultiplier = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060001FD RID: 509 RVA: 0x0000A989 File Offset: 0x00008B89
	// (set) Token: 0x060001FE RID: 510 RVA: 0x0000A991 File Offset: 0x00008B91
	public bool spin
	{
		get
		{
			return this.mSpin;
		}
		set
		{
			if (this.mSpin != value)
			{
				this.mSpin = value;
				if (value)
				{
					this.mStretchedBillboard = false;
					this.mCustomUpDirection = false;
				}
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060001FF RID: 511 RVA: 0x0000A9BB File Offset: 0x00008BBB
	// (set) Token: 0x06000200 RID: 512 RVA: 0x0000A9C3 File Offset: 0x00008BC3
	public float spinSpeed
	{
		get
		{
			return this.mSpinSpeed;
		}
		set
		{
			if (this.mSpinSpeed != value)
			{
				this.mSpinSpeed = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000201 RID: 513 RVA: 0x0000A9DC File Offset: 0x00008BDC
	// (set) Token: 0x06000202 RID: 514 RVA: 0x0000A9E4 File Offset: 0x00008BE4
	public float minSpinSpeed
	{
		get
		{
			return this.mMinSpinSpeed;
		}
		set
		{
			value = Mathf.Clamp(value, -1f, 1f);
			if (this.mMinSpinSpeed != value)
			{
				this.mMinSpinSpeed = value;
				this.meshIsDirtyMask |= MeshFlags.Speed;
			}
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000203 RID: 515 RVA: 0x0000AA16 File Offset: 0x00008C16
	// (set) Token: 0x06000204 RID: 516 RVA: 0x0000AA1E File Offset: 0x00008C1E
	public bool customRotationAxis
	{
		get
		{
			return this.mCustomRotationAxis;
		}
		set
		{
			if (this.mCustomRotationAxis != value)
			{
				this.mCustomRotationAxis = value;
				this.meshIsDirtyMask |= MeshFlags.Speed;
			}
		}
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x06000205 RID: 517 RVA: 0x0000AA3E File Offset: 0x00008C3E
	// (set) Token: 0x06000206 RID: 518 RVA: 0x0000AA46 File Offset: 0x00008C46
	public Vector3 rotationAxis
	{
		get
		{
			return this.mRotationAxis;
		}
		set
		{
			if (this.mRotationAxis != value)
			{
				this.mRotationAxis = value;
				this.meshIsDirtyMask |= MeshFlags.Speed;
			}
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x06000207 RID: 519 RVA: 0x0000AA6B File Offset: 0x00008C6B
	// (set) Token: 0x06000208 RID: 520 RVA: 0x0000AA73 File Offset: 0x00008C73
	public bool customFacingDirection
	{
		get
		{
			return this.mCustomFacingDirection;
		}
		set
		{
			if (this.mCustomFacingDirection != value)
			{
				this.mCustomFacingDirection = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x06000209 RID: 521 RVA: 0x0000AA8C File Offset: 0x00008C8C
	// (set) Token: 0x0600020A RID: 522 RVA: 0x0000AA94 File Offset: 0x00008C94
	public Vector3 facingDirection
	{
		get
		{
			return this.mFacingDirection;
		}
		set
		{
			if (this.mFacingDirection != value)
			{
				this.mFacingDirection = value;
				this.mStretchedBillboard = false;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x0600020B RID: 523 RVA: 0x0000AAB9 File Offset: 0x00008CB9
	// (set) Token: 0x0600020C RID: 524 RVA: 0x0000AAC1 File Offset: 0x00008CC1
	public bool customUpDirection
	{
		get
		{
			return this.mCustomUpDirection;
		}
		set
		{
			if (this.mCustomUpDirection != value)
			{
				this.mCustomUpDirection = value;
				if (value)
				{
					this.mSpin = false;
					this.mStretchedBillboard = false;
				}
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x0600020D RID: 525 RVA: 0x0000AAEB File Offset: 0x00008CEB
	// (set) Token: 0x0600020E RID: 526 RVA: 0x0000AAF3 File Offset: 0x00008CF3
	public Vector3 upDirection
	{
		get
		{
			return this.mUpDirection;
		}
		set
		{
			if (this.mUpDirection != value)
			{
				this.mUpDirection = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x0600020F RID: 527 RVA: 0x0000AB11 File Offset: 0x00008D11
	// (set) Token: 0x06000210 RID: 528 RVA: 0x0000AB1C File Offset: 0x00008D1C
	public PAParticleField.SoftParticleType softParticles
	{
		get
		{
			return this.mSoftParticles;
		}
		set
		{
			if (value == PAParticleField.SoftParticleType.NearClipAndCameraDepth && int.Parse(Application.unityVersion.Split('.', StringSplitOptions.None)[0]) < 5 && !Application.HasProLicense())
			{
				Debug.Log("Soft particles requires Unity Pro");
				if (this.mSoftParticles != PAParticleField.SoftParticleType.NearClipOnly)
				{
					this.mSoftParticles = PAParticleField.SoftParticleType.NearClipOnly;
					this.shaderIsDirty = true;
					return;
				}
			}
			else if (this.mSoftParticles != value)
			{
				this.mSoftParticles = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x06000211 RID: 529 RVA: 0x0000AB84 File Offset: 0x00008D84
	// (set) Token: 0x06000212 RID: 530 RVA: 0x0000AB8C File Offset: 0x00008D8C
	public float nearFadeDistance
	{
		get
		{
			return this.mNearFadeDistance;
		}
		set
		{
			if (this.mNearFadeDistance != value)
			{
				this.mNearFadeDistance = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x06000213 RID: 531 RVA: 0x0000ABA5 File Offset: 0x00008DA5
	// (set) Token: 0x06000214 RID: 532 RVA: 0x0000ABAD File Offset: 0x00008DAD
	public float nearFadeOffset
	{
		get
		{
			return this.mNearFadeOffset;
		}
		set
		{
			if (this.mNearFadeOffset != value)
			{
				this.mNearFadeOffset = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x06000215 RID: 533 RVA: 0x0000ABC6 File Offset: 0x00008DC6
	// (set) Token: 0x06000216 RID: 534 RVA: 0x0000ABCE File Offset: 0x00008DCE
	public float softness
	{
		get
		{
			return this.mSoftness;
		}
		set
		{
			if (this.mSoftness != value)
			{
				this.mSoftness = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x06000217 RID: 535 RVA: 0x0000ABE7 File Offset: 0x00008DE7
	// (set) Token: 0x06000218 RID: 536 RVA: 0x0000ABEF File Offset: 0x00008DEF
	public PAParticleField.TurbulenceType turbulenceType
	{
		get
		{
			return this.mTurbulenceType;
		}
		set
		{
			if (this.mTurbulenceType != value)
			{
				this.mTurbulenceType = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06000219 RID: 537 RVA: 0x0000AC08 File Offset: 0x00008E08
	// (set) Token: 0x0600021A RID: 538 RVA: 0x0000AC10 File Offset: 0x00008E10
	public float turbulenceFrequency
	{
		get
		{
			return this.mTurbulenceFrequency;
		}
		set
		{
			if (this.mTurbulenceFrequency != value)
			{
				this.mTurbulenceFrequency = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x0600021B RID: 539 RVA: 0x0000AC29 File Offset: 0x00008E29
	// (set) Token: 0x0600021C RID: 540 RVA: 0x0000AC31 File Offset: 0x00008E31
	public float turbulenceAmplitude
	{
		get
		{
			return this.mTurbulenceAmplitude;
		}
		set
		{
			if (this.mTurbulenceAmplitude != value)
			{
				this.mTurbulenceAmplitude = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x0600021D RID: 541 RVA: 0x0000AC4A File Offset: 0x00008E4A
	// (set) Token: 0x0600021E RID: 542 RVA: 0x0000AC52 File Offset: 0x00008E52
	public Vector3 turbulenceScale
	{
		get
		{
			return this.mTurbulenceScale;
		}
		set
		{
			if (this.mTurbulenceScale != value)
			{
				this.mTurbulenceScale = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x0600021F RID: 543 RVA: 0x0000AC70 File Offset: 0x00008E70
	// (set) Token: 0x06000220 RID: 544 RVA: 0x0000AC78 File Offset: 0x00008E78
	public Vector3 turbulenceOffsetSpeed
	{
		get
		{
			return this.mTurbulenceOffsetSpeed;
		}
		set
		{
			if (this.mTurbulenceOffsetSpeed != value)
			{
				this.mTurbulenceOffsetSpeed = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000221 RID: 545 RVA: 0x0000AC96 File Offset: 0x00008E96
	// (set) Token: 0x06000222 RID: 546 RVA: 0x0000ACB1 File Offset: 0x00008EB1
	public Gradient colorVariation
	{
		get
		{
			if (this.mColorVariation == null)
			{
				this.mColorVariation = new Gradient();
			}
			return this.mColorVariation;
		}
		set
		{
			if (this.mColorVariation != value)
			{
				this.mColorVariation = value;
				this.meshIsDirtyMask |= MeshFlags.Color;
			}
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x06000223 RID: 547 RVA: 0x0000ACD1 File Offset: 0x00008ED1
	// (set) Token: 0x06000224 RID: 548 RVA: 0x0000ACD9 File Offset: 0x00008ED9
	public float minimumSize
	{
		get
		{
			return this.mMinimumSize;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.mMinimumSize != value)
			{
				this.mMinimumSize = value;
				this.meshIsDirtyMask |= MeshFlags.Surface;
			}
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x06000225 RID: 549 RVA: 0x0000AD02 File Offset: 0x00008F02
	// (set) Token: 0x06000226 RID: 550 RVA: 0x0000AD0A File Offset: 0x00008F0A
	public float minimumSpeed
	{
		get
		{
			return this.mMinimumSpeed;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.mMinimumSpeed != value)
			{
				this.mMinimumSpeed = value;
				this.meshIsDirtyMask |= MeshFlags.Speed;
			}
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000227 RID: 551 RVA: 0x0000AD32 File Offset: 0x00008F32
	// (set) Token: 0x06000228 RID: 552 RVA: 0x0000AD3A File Offset: 0x00008F3A
	public Vector3 force
	{
		get
		{
			return this.mForce;
		}
		set
		{
			if (this.mForce != value)
			{
				this.mForce = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x06000229 RID: 553 RVA: 0x0000AD58 File Offset: 0x00008F58
	// (set) Token: 0x0600022A RID: 554 RVA: 0x0000AD60 File Offset: 0x00008F60
	public PAParticleField.MaterialType materialType
	{
		get
		{
			return this.mMaterialType;
		}
		set
		{
			if (this.mMaterialType != value)
			{
				this.material = null;
				this.mMaterialType = value;
				if (this.mMaterialType != PAParticleField.MaterialType.Custom)
				{
					this.shader = Shader.Find(PAParticleField.builtinShaderNames[(int)this.mMaterialType]);
					this.shaderIsDirty = true;
				}
			}
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x0600022B RID: 555 RVA: 0x0000ADA0 File Offset: 0x00008FA0
	// (set) Token: 0x0600022C RID: 556 RVA: 0x0000ADA8 File Offset: 0x00008FA8
	public Shader shader
	{
		get
		{
			return this.mShader;
		}
		private set
		{
			if (this.mShader != value)
			{
				this.mShader = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x0600022D RID: 557 RVA: 0x0000ADC6 File Offset: 0x00008FC6
	// (set) Token: 0x0600022E RID: 558 RVA: 0x0000ADCE File Offset: 0x00008FCE
	public Texture2D texture
	{
		get
		{
			return this.mTexture;
		}
		set
		{
			if (this.mTexture != value)
			{
				this.mTexture = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x0600022F RID: 559 RVA: 0x0000ADEC File Offset: 0x00008FEC
	// (set) Token: 0x06000230 RID: 560 RVA: 0x0000ADF4 File Offset: 0x00008FF4
	public PAParticleField.TextureType textureType
	{
		get
		{
			return this.mTextureType;
		}
		set
		{
			if (this.mTextureType != value)
			{
				this.mTextureType = value;
				this.shaderIsDirty = true;
				this.meshIsDirtyMask |= MeshFlags.Surface;
			}
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x06000231 RID: 561 RVA: 0x0000AE1C File Offset: 0x0000901C
	// (set) Token: 0x06000232 RID: 562 RVA: 0x0000AE24 File Offset: 0x00009024
	public int spriteColumns
	{
		get
		{
			return this.mSpriteColumns;
		}
		set
		{
			value = Mathf.Min(value, 1);
			if (this.mSpriteColumns != value)
			{
				this.mSpriteColumns = value;
				this.meshIsDirtyMask |= MeshFlags.Surface;
			}
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x06000233 RID: 563 RVA: 0x0000AE4E File Offset: 0x0000904E
	// (set) Token: 0x06000234 RID: 564 RVA: 0x0000AE56 File Offset: 0x00009056
	public int spriteRows
	{
		get
		{
			return this.mSpriteRows;
		}
		set
		{
			value = Mathf.Min(value, 1);
			if (this.mSpriteRows != value)
			{
				this.mSpriteRows = value;
				this.meshIsDirtyMask |= MeshFlags.Surface;
			}
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000235 RID: 565 RVA: 0x0000AE80 File Offset: 0x00009080
	// (set) Token: 0x06000236 RID: 566 RVA: 0x0000AE88 File Offset: 0x00009088
	public float framerate
	{
		get
		{
			return this.mFramerate;
		}
		set
		{
			if (this.mFramerate != value)
			{
				this.mFramerate = value;
			}
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000237 RID: 567 RVA: 0x0000AE9A File Offset: 0x0000909A
	// (set) Token: 0x06000238 RID: 568 RVA: 0x0000AEA2 File Offset: 0x000090A2
	public float cutOff
	{
		get
		{
			return this.mCutOff;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.mCutOff != value)
			{
				this.mCutOff = value;
				this.shaderIsDirty = true;
			}
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06000239 RID: 569 RVA: 0x0000AEC3 File Offset: 0x000090C3
	// (set) Token: 0x0600023A RID: 570 RVA: 0x0000AECB File Offset: 0x000090CB
	public Vector2 pivotOffset
	{
		get
		{
			return this.mPivotOffset;
		}
		set
		{
			if (this.mPivotOffset != value)
			{
				this.mPivotOffset = value;
				this.meshIsDirtyMask |= MeshFlags.Surface;
			}
		}
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x0600023B RID: 571 RVA: 0x0000AEF1 File Offset: 0x000090F1
	// (set) Token: 0x0600023C RID: 572 RVA: 0x0000AEF9 File Offset: 0x000090F9
	public Mesh inputMesh
	{
		get
		{
			return this.mInputMesh;
		}
		set
		{
			this.mInputMesh = value;
			this.meshIsDirtyMask |= MeshFlags.All;
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x0600023D RID: 573 RVA: 0x0000AF11 File Offset: 0x00009111
	// (set) Token: 0x0600023E RID: 574 RVA: 0x0000AF19 File Offset: 0x00009119
	public bool receiveShadows
	{
		get
		{
			return this.mReceiveShadows;
		}
		set
		{
			this.mReceiveShadows = value;
			if (this.meshRenderer)
			{
				this.meshRenderer.receiveShadows = value;
			}
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x0600023F RID: 575 RVA: 0x0000AF3B File Offset: 0x0000913B
	// (set) Token: 0x06000240 RID: 576 RVA: 0x0000AF43 File Offset: 0x00009143
	public ShadowCastingMode castShadows
	{
		get
		{
			return this.mCastShadows;
		}
		set
		{
			this.mCastShadows = value;
			if (this.meshRenderer)
			{
				this.meshRenderer.shadowCastingMode = value;
			}
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000241 RID: 577 RVA: 0x0000AF68 File Offset: 0x00009168
	// (set) Token: 0x06000242 RID: 578 RVA: 0x0000AFB8 File Offset: 0x000091B8
	private PAParticleMeshGenerator meshGenerator
	{
		get
		{
			if (this.m_MeshGenerator == null)
			{
				this.m_MeshGenerator = base.GetComponent<PAParticleMeshGenerator>();
				if (this.m_MeshGenerator == null && this.generatorType != PAParticleField.ParticleType.Custom)
				{
					this.UpdateGeneratorType(this.generatorType);
				}
			}
			return this.m_MeshGenerator;
		}
		set
		{
			this.m_MeshGenerator = value;
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000243 RID: 579 RVA: 0x0000AFC1 File Offset: 0x000091C1
	// (set) Token: 0x06000244 RID: 580 RVA: 0x0000AFC9 File Offset: 0x000091C9
	public MeshFlags meshIsDirtyMask { get; set; }

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000245 RID: 581 RVA: 0x0000AFD2 File Offset: 0x000091D2
	// (set) Token: 0x06000246 RID: 582 RVA: 0x0000AFDA File Offset: 0x000091DA
	public bool shaderIsDirty { get; set; }

	// Token: 0x06000247 RID: 583 RVA: 0x0000AFE4 File Offset: 0x000091E4
	private T GetOrAddComponent<T>() where T : Component
	{
		T t = base.GetComponent<T>();
		if (!t)
		{
			t = base.gameObject.AddComponent<T>();
		}
		return t;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000B014 File Offset: 0x00009214
	private void GetRenderingComponents()
	{
		this.meshFilter = this.GetOrAddComponent<MeshFilter>();
		this.meshFilter.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
		this.meshRenderer = this.GetOrAddComponent<MeshRenderer>();
		this.meshRenderer.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
		this.meshRenderer.receiveShadows = this.mReceiveShadows;
		this.meshRenderer.shadowCastingMode = this.mCastShadows;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000B074 File Offset: 0x00009274
	private void CreateAssetTypes()
	{
		if (!this.particleMesh)
		{
			this.particleMesh = new Mesh();
			this.particleMesh.name = base.gameObject.name + "_PAPF";
		}
		this.particleMesh.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector | HideFlags.DontSaveInEditor | HideFlags.NotEditable | HideFlags.DontSaveInBuild | HideFlags.DontUnloadUnusedAsset;
		this.meshFilter.sharedMesh = this.particleMesh;
		if (!this.shader)
		{
			this.shader = Shader.Find("PA/ParticleField/Transparent");
		}
		this.renderingMaterial = this.CreateInstanceMaterial();
		this.meshRenderer.sharedMaterial = this.renderingMaterial;
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000B114 File Offset: 0x00009314
	private Material CreateInstanceMaterial()
	{
		return new Material((this.materialType == PAParticleField.MaterialType.Custom && this.material) ? this.material.shader : this.shader)
		{
			name = base.gameObject.name + " (Instance)" + DateTime.Now.Millisecond.ToString(),
			hideFlags = (HideFlags.HideInHierarchy | HideFlags.HideInInspector | HideFlags.DontSaveInEditor | HideFlags.NotEditable | HideFlags.DontSaveInBuild | HideFlags.DontUnloadUnusedAsset)
		};
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000B188 File Offset: 0x00009388
	private void UpdateGeneratorType(PAParticleField.ParticleType newType)
	{
		if (this.m_MeshGenerator)
		{
			if (newType != PAParticleField.ParticleType.Custom)
			{
				Object.DestroyImmediate(this.m_MeshGenerator);
			}
			else
			{
				this.m_MeshGenerator.hideFlags = HideFlags.None;
			}
		}
		if (newType == PAParticleField.ParticleType.Billboard)
		{
			this.m_MeshGenerator = base.gameObject.AddComponent<PABillboardParticle>();
			this.m_MeshGenerator.hideFlags = HideFlags.HideInInspector;
		}
		else if (newType == PAParticleField.ParticleType.Mesh)
		{
			PAMeshParticle pameshParticle = base.gameObject.AddComponent<PAMeshParticle>();
			pameshParticle.inputMesh = this.inputMesh;
			this.m_MeshGenerator = pameshParticle;
			this.m_MeshGenerator.hideFlags = HideFlags.HideInInspector;
		}
		if (newType != PAParticleField.ParticleType.Custom && this.materialType != PAParticleField.MaterialType.Custom)
		{
			if (newType == PAParticleField.ParticleType.Mesh)
			{
				this.materialType = PAParticleField.MaterialType.MeshDefault;
			}
			else
			{
				this.materialType = PAParticleField.MaterialType.Transparent;
			}
			this.CreateAssetTypes();
		}
		this.mGeneratorType = newType;
		this.shaderIsDirty = true;
		this.meshIsDirtyMask = MeshFlags.All;
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000B250 File Offset: 0x00009450
	private void SetShaderValues()
	{
		PAPFHelper.GetPropertyIDs();
		if (this.materialType == PAParticleField.MaterialType.Custom && this.material != null)
		{
			if (this.renderingMaterial.shader != this.material.shader)
			{
				this.renderingMaterial.shader = this.material.shader;
			}
			this.renderingMaterial.CopyPropertiesFromMaterial(this.material);
		}
		else if (this.renderingMaterial.shader != this.shader)
		{
			this.renderingMaterial.shader = this.shader;
		}
		Vector3 vector = this.speed * this.speedMask;
		Vector3 vector2 = new Vector3(vector.x / this.fieldSize.x, vector.y / this.fieldSize.y, vector.z / this.fieldSize.z);
		Vector3 vector3 = new Vector3(-this.force.x / this.fieldSize.x, -this.force.y / this.fieldSize.y, -this.force.z / this.fieldSize.z);
		this.renderingMaterial.SetVector(PAPFHelper._DeltaSpeed, vector2);
		this.renderingMaterial.SetVector(PAPFHelper._DeltaForce, vector3);
		this.renderingMaterial.SetVector(PAPFHelper._TurbulenceDeltaOffset, this.turbulenceOffsetSpeed * 0.016666668f);
		Vector3 vector4 = Vector3.Scale(this.fieldSize, base.transform.lossyScale);
		Vector3 vector5 = ((this.simulationSpace == PAParticleField.SimulationSpace.LocalWithDelta) ? new Vector3(this.deltaPosition.x / vector4.x, this.deltaPosition.y / vector4.y, this.deltaPosition.z / vector4.z) : Vector3.zero);
		this.renderingMaterial.SetVector(PAPFHelper._DeltaPosition, vector5);
		if (this.materialType != PAParticleField.MaterialType.Custom)
		{
			this.renderingMaterial.SetColor(PAPFHelper._Color, this.color);
		}
		else if (this.material != null && this.material.HasProperty(PAPFHelper._Color))
		{
			this.renderingMaterial.SetColor(PAPFHelper._Color, this.material.color * this.color);
		}
		if (this.materialType != PAParticleField.MaterialType.Custom)
		{
			this.renderingMaterial.SetTexture(PAPFHelper._MainTex, this.texture);
			this.renderingMaterial.SetFloat(PAPFHelper._CutOff, this.cutOff);
		}
		if (this.textureType != PAParticleField.TextureType.AnimatedRows)
		{
			this.renderingMaterial.SetFloat(PAPFHelper._UOffset, 0f);
		}
		this.renderingMaterial.SetFloat(PAPFHelper._CountMask, this.particleCountMask);
		this.renderingMaterial.SetFloat(PAPFHelper._ParticleCount, (float)this.particleCount);
		this.renderingMaterial.SetVector(PAPFHelper._FieldSize, Vector3.Scale(this.fieldSize, (this.simulationSpace == PAParticleField.SimulationSpace.World) ? base.transform.lossyScale : Vector3.one));
		this.renderingMaterial.SetVector(PAPFHelper._EdgeThreshold, Vector3.one - this.edgeThreshold);
		this.renderingMaterial.SetVector(PAPFHelper._InverseEdgeThreshold, new Vector3(1f / this.edgeThreshold.x, 1f / this.edgeThreshold.y, 1f / this.edgeThreshold.z));
		this.renderingMaterial.SetVector(PAPFHelper._ParticleSize, this.particleSize);
		this.renderingMaterial.SetFloat(PAPFHelper._SpeedScale, this.stretchedBillboard ? this.speedScaleMultiplier : 1f);
		this.renderingMaterial.SetVector(PAPFHelper._FaceDirection, this.customFacingDirection ? (this.facingDirection.normalized + Vector3.right * 0.001f) : Vector3.forward);
		this.renderingMaterial.SetVector(PAPFHelper._UpDirection, this.mCustomUpDirection ? this.upDirection.normalized : Vector3.up);
		this.renderingMaterial.SetFloat(PAPFHelper._NearFadeDistance, (this.softParticles != PAParticleField.SoftParticleType.None) ? this.nearFadeDistance : 0f);
		this.renderingMaterial.SetFloat(PAPFHelper._NearFadeOffset, (this.softParticles != PAParticleField.SoftParticleType.None) ? this.nearFadeOffset : 0f);
		this.renderingMaterial.SetFloat(PAPFHelper._Softness, this.softness);
		this.renderingMaterial.SetFloat(PAPFHelper._TurbulenceFrequency, this.turbulenceFrequency);
		this.renderingMaterial.SetVector(PAPFHelper._TurbulenceScale, this.turbulenceScale * this.turbulenceAmplitude);
		this.SetFloatKeyword(PAPFHelper._EdgeAlpha, this.edgeMode == PAParticleField.EdgeMode.Alpha || this.edgeMode == PAParticleField.EdgeMode.Both);
		this.SetFloatKeyword(PAPFHelper._EdgeScale, this.edgeMode == PAParticleField.EdgeMode.Scale || this.edgeMode == PAParticleField.EdgeMode.Both);
		this.SetFloatKeyword(PAPFHelper._UserFacing, this.customFacingDirection);
		this.SetFloatKeyword(PAPFHelper._Editor, !Application.isPlaying);
		this.SetKeyword("DIRECTIONAL_ON", this.stretchedBillboard);
		this.SetKeyword("WORLDSPACE_ON", this.simulationSpace == PAParticleField.SimulationSpace.World);
		this.SetKeyword("SPIN_ON", this.spin);
		this.SetKeyword("TURBULENCE_SIMPLEX2D", this.turbulenceType == PAParticleField.TurbulenceType.Simplex2D);
		this.SetKeyword("TURBULENCE_SIMPLEX", this.turbulenceType == PAParticleField.TurbulenceType.Simplex);
		this.SetKeyword("SHAPE_SPHERE", this.shape == PAParticleField.Shape.Sphere);
		this.SetKeyword("SHAPE_CYLINDER", this.shape == PAParticleField.Shape.Cylinder);
		float num = ((this.generatorType == PAParticleField.ParticleType.Mesh) ? this.particleSize.x : Mathf.Max(this.particleSize.x, this.particleSize.y));
		if (this.particleMesh && this.meshGenerator)
		{
			this.particleMesh.bounds = new Bounds(Vector3.zero, this.fieldSize + num * this.meshGenerator.GetParticleBaseSize() * 2f * Vector3.one);
		}
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000B8AF File Offset: 0x00009AAF
	private void SetKeyword(string keyword, bool enable)
	{
		PAParticleField.SetMaterialKeyword(keyword, enable, this.renderingMaterial);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000B8BE File Offset: 0x00009ABE
	private static void SetMaterialKeyword(string keyword, bool enable, Material material)
	{
		if (!material)
		{
			return;
		}
		if (enable)
		{
			material.EnableKeyword(keyword);
			return;
		}
		material.DisableKeyword(keyword);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000B8DB File Offset: 0x00009ADB
	private void SetFloatKeyword(string keyword, bool enable)
	{
		this.renderingMaterial.SetFloat(keyword, (float)(enable ? 1 : 0));
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0000B8F1 File Offset: 0x00009AF1
	private void SetFloatKeyword(int keywordID, bool enable)
	{
		this.renderingMaterial.SetFloat(keywordID, (float)(enable ? 1 : 0));
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000B907 File Offset: 0x00009B07
	public void UpdateParticleField()
	{
		this.UpdateMesh();
		this.UpdateShader();
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0000B915 File Offset: 0x00009B15
	public void UpdateMesh()
	{
		if ((this.meshIsDirtyMask & MeshFlags.Generator) != MeshFlags.None)
		{
			this.UpdateGeneratorType(this.generatorType);
		}
		if (this.meshGenerator != null)
		{
			this.meshGenerator.UpdateMesh(this.particleMesh, this);
		}
		this.meshIsDirtyMask = MeshFlags.None;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0000B954 File Offset: 0x00009B54
	public void UpdateShader()
	{
		this.SetShaderValues();
		this.shaderIsDirty = false;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000B963 File Offset: 0x00009B63
	private void UpdateAnimationValues()
	{
		if (Application.isPlaying)
		{
			this.Simulate(Time.deltaTime, false);
		}
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000B978 File Offset: 0x00009B78
	public void Simulate(float t, bool restart = false)
	{
		if (restart)
		{
			this.ResetTimers();
		}
		this.time += t;
		this.speedTime += this.speed * this.speedMask * t;
		this.forceTime += this.force * -t;
		this.spinTime += this.spinSpeed * t;
		this.turbulenceOffsetTime += this.turbulenceOffsetSpeed * t;
		this.frameTime += t * this.framerate;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000BA2C File Offset: 0x00009C2C
	private void UpdateExclusionZoneValues()
	{
		if (this.useExclusionZones)
		{
			this.foundExclusionZones = PAExclusionZone.GetExclusionZones(ref this.zones, this.exclusionAnchorOverride ? this.exclusionAnchorOverride.position : base.transform.position, new Bounds(base.transform.position, this.fieldSize), base.gameObject.layer);
		}
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000BA98 File Offset: 0x00009C98
	private void SetShaderAnimationValues()
	{
		if (Application.isPlaying)
		{
			this.renderingMaterial.SetVector(PAPFHelper._Speed, new Vector3(this.speedTime.x / this.fieldSize.x, this.speedTime.y / this.fieldSize.y, this.speedTime.z / this.fieldSize.z));
			this.renderingMaterial.SetVector(PAPFHelper._Force, new Vector3(this.forceTime.x / this.fieldSize.x, this.forceTime.y / this.fieldSize.y, this.forceTime.z / this.fieldSize.z));
			this.renderingMaterial.SetFloat(PAPFHelper._SpinSpeed, this.spinTime * 0.5f * 3.145f / 180f);
			this.renderingMaterial.SetFloat(PAPFHelper._TotalTime, this.time);
			this.renderingMaterial.SetVector(PAPFHelper._TurbulenceOffset, this.turbulenceOffsetTime);
			if (this.textureType == PAParticleField.TextureType.AnimatedRows)
			{
				int num = (int)Mathf.Repeat(this.frameTime, (float)this.spriteColumns);
				this.renderingMaterial.SetFloat(PAPFHelper._UOffset, (float)num / (float)this.spriteColumns);
				return;
			}
		}
		else
		{
			Vector3 vector = this.speed * this.speedMask;
			Vector3 vector2 = new Vector3(vector.x / this.fieldSize.x, vector.y / this.fieldSize.y, vector.z / this.fieldSize.z);
			Vector3 vector3 = new Vector3(-this.force.x / this.fieldSize.x, -this.force.y / this.fieldSize.y, -this.force.z / this.fieldSize.z);
			this.renderingMaterial.SetVector(PAPFHelper._Speed, vector2);
			this.renderingMaterial.SetVector(PAPFHelper._Force, vector3);
			this.renderingMaterial.SetFloat(PAPFHelper._SpinSpeed, this.spinSpeed * 0.5f * 3.14159f / 180f);
			this.renderingMaterial.SetFloat(PAPFHelper._TotalTime, Time.timeSinceLevelLoad);
			this.renderingMaterial.SetVector(PAPFHelper._TurbulenceOffset, this.turbulenceOffsetSpeed);
			if (this.textureType == PAParticleField.TextureType.AnimatedRows)
			{
				int num2 = (int)Mathf.Repeat(Time.timeSinceLevelLoad * this.framerate, (float)this.spriteColumns);
				this.renderingMaterial.SetFloat(PAPFHelper._UOffset, (float)num2 / (float)this.spriteColumns);
			}
		}
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000BD64 File Offset: 0x00009F64
	private void SetShaderExclusionZoneValues()
	{
		if (!this.useExclusionZones || !this.foundExclusionZones)
		{
			this.renderingMaterial.DisableKeyword("EXCLUSION_ON");
			return;
		}
		this.renderingMaterial.EnableKeyword("EXCLUSION_ON");
		for (int i = 0; i < this.zones.Length; i++)
		{
			if (this.zones[i] != null)
			{
				this.zones[i].transform.localScale *= 0.5f;
				Matrix4x4 matrix4x = ((this.simulationSpace == PAParticleField.SimulationSpace.World) ? this.zones[i].transform.worldToLocalMatrix : (this.zones[i].transform.worldToLocalMatrix * base.transform.localToWorldMatrix));
				this.zones[i].transform.localScale *= 2f;
				Vector3 vector = Vector3.Min(this.zones[i].edgeThreshold, Vector3.one * 0.9999f);
				Vector3 vector2 = new Vector3(1f / (1f - vector.x), 1f / (1f - vector.y), 1f / (1f - vector.z));
				this.renderingMaterial.SetMatrix(PAPFHelper._ExclusionMatrix[i], matrix4x);
				this.renderingMaterial.SetVector(PAPFHelper._ExclusionThreshold[i], vector);
				this.renderingMaterial.SetVector(PAPFHelper._InverseExclusionThreshold[i], vector2);
			}
			else
			{
				this.renderingMaterial.SetMatrix(PAPFHelper._ExclusionMatrix[i], Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * 100000f));
				this.renderingMaterial.SetVector(PAPFHelper._ExclusionThreshold[i], Vector3.zero);
				this.renderingMaterial.SetVector(PAPFHelper._InverseExclusionThreshold[i], Vector3.one * float.PositiveInfinity);
			}
		}
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000BF67 File Offset: 0x0000A167
	private void Start()
	{
		this.meshIsDirtyMask = MeshFlags.None;
		this.isOpenGL = SystemInfo.graphicsDeviceVersion.ToLower().Contains("opengl");
		this.GetRenderingComponents();
		this.CreateAssetTypes();
		this.UpdateParticleField();
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000BF9C File Offset: 0x0000A19C
	private void OnDisable()
	{
		this.ResetTimers();
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
	public void ResetTimers()
	{
		this.time = 0f;
		this.spinTime = 0f;
		this.speedTime = Vector3.zero;
		this.forceTime = Vector3.zero;
		this.turbulenceOffsetTime = Vector3.zero;
		this.frameTime = 0f;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
	private void Update()
	{
		if (base.transform.position != this.position)
		{
			Vector3 vector = base.transform.InverseTransformDirection(base.transform.position - this.position);
			this.deltaPosition += vector;
			this.position = base.transform.position;
			this.shaderIsDirty = true;
		}
		if (base.transform.lossyScale != this.scale)
		{
			this.scale = base.transform.lossyScale;
			this.shaderIsDirty = true;
		}
		this.UpdateAnimationValues();
		this.UpdateExclusionZoneValues();
		if (this.meshIsDirtyMask != MeshFlags.None)
		{
			this.UpdateMesh();
		}
		if (this.materialType != PAParticleField.MaterialType.Custom)
		{
			if (this.shaderIsDirty)
			{
				this.UpdateShader();
			}
			this.SetShaderAnimationValues();
			this.SetShaderExclusionZoneValues();
		}
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
	private void OnWillRenderObject()
	{
		if (!this.renderingMaterial)
		{
			return;
		}
		if (this.materialType == PAParticleField.MaterialType.Custom)
		{
			this.UpdateShader();
			this.SetShaderExclusionZoneValues();
			this.SetShaderAnimationValues();
		}
		if (this.isOpenGL)
		{
			this.renderingMaterial.SetFloat(PAPFHelper._NearFadeDistance, Camera.current.orthographic ? 0f : this.mNearFadeDistance);
		}
		bool flag = this.softParticles == PAParticleField.SoftParticleType.NearClipAndCameraDepth;
		flag &= Camera.current.depthTextureMode > DepthTextureMode.None;
		flag &= !Application.isMobilePlatform;
		this.SetKeyword("SOFTPARTICLES_ON", flag);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000C16C File Offset: 0x0000A36C
	private void OnDestroy()
	{
		if (this.renderingMaterial)
		{
			Object.DestroyImmediate(this.renderingMaterial);
		}
		if (this.particleMesh)
		{
			Object.DestroyImmediate(this.particleMesh);
		}
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000C19E File Offset: 0x0000A39E
	public int GetMaxCount()
	{
		if (this.meshGenerator != null)
		{
			return this.meshGenerator.GetMaximumParticleCount();
		}
		return 16250;
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
	public Bounds GetBounds()
	{
		if (this.meshRenderer)
		{
			return this.meshRenderer.bounds;
		}
		return new Bounds(base.transform.position, Vector3.Scale(this.fieldSize, base.transform.lossyScale));
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000C20C File Offset: 0x0000A40C
	public static PAParticleField Create(string name)
	{
		return new GameObject(name).AddComponent<PAParticleField>();
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000C21C File Offset: 0x0000A41C
	private void CreateTemporarySerializableMaterial()
	{
		this.temporarySerializableMaterial = new Material((this.mMaterialType != PAParticleField.MaterialType.Custom) ? this.shader : this.material.shader);
		PAParticleField.SetMaterialKeyword("DIRECTIONAL_ON", this.stretchedBillboard, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("WORLDSPACE_ON", this.simulationSpace == PAParticleField.SimulationSpace.World, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("SPIN_ON", this.spin, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("TURBULENCE_SIMPLEX2D", this.turbulenceType == PAParticleField.TurbulenceType.Simplex2D, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("TURBULENCE_SIMPLEX", this.turbulenceType == PAParticleField.TurbulenceType.Simplex, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("SOFTPARTICLES_ON", this.softParticles == PAParticleField.SoftParticleType.NearClipAndCameraDepth, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("SHAPE_SPHERE", this.shape == PAParticleField.Shape.Sphere, this.temporarySerializableMaterial);
		PAParticleField.SetMaterialKeyword("SHAPE_CYLINDER", this.shape == PAParticleField.Shape.Cylinder, this.temporarySerializableMaterial);
	}

	// Token: 0x04000154 RID: 340
	private static readonly string[] builtinShaderNames = new string[] { "PA/ParticleField/Transparent", "PA/ParticleField/TransparentLit", "PA/ParticleField/Additive", "PA/ParticleField/AdditiveLit", "PA/ParticleField/CutOff", "PA/ParticleField/CutOffLit", "DoNotUse", "PA/ParticleField/MeshDefault", "PA/ParticleField/MeshUnlit" };

	// Token: 0x04000155 RID: 341
	private const int MAX_PARTICLE_COUNT = 16250;

	// Token: 0x04000156 RID: 342
	public bool clearCacheInBuilds;

	// Token: 0x04000157 RID: 343
	private bool isOpenGL;

	// Token: 0x04000158 RID: 344
	[SerializeField]
	private int mSeed = 1234;

	// Token: 0x04000159 RID: 345
	[SerializeField]
	private PAParticleField.ParticleType mGeneratorType;

	// Token: 0x0400015A RID: 346
	[SerializeField]
	private Mesh mInputMesh;

	// Token: 0x0400015B RID: 347
	[SerializeField]
	private int mParticleCount = 1200;

	// Token: 0x0400015C RID: 348
	[SerializeField]
	private float mParticleCountMask = 1f;

	// Token: 0x0400015D RID: 349
	[SerializeField]
	private Vector3 mFieldSize = new Vector3(10f, 10f, 10f);

	// Token: 0x0400015E RID: 350
	[SerializeField]
	private Vector3 mEdgeThreshold = Vector3.one;

	// Token: 0x0400015F RID: 351
	[SerializeField]
	private PAParticleField.EdgeMode mEdgeMode;

	// Token: 0x04000160 RID: 352
	[SerializeField]
	private PAParticleField.SimulationSpace mSimulationSpace;

	// Token: 0x04000161 RID: 353
	[SerializeField]
	private PAParticleField.Shape mShape;

	// Token: 0x04000162 RID: 354
	[SerializeField]
	private bool mUseExclusionZones;

	// Token: 0x04000163 RID: 355
	[SerializeField]
	private Transform mExclusionAnchorOverride;

	// Token: 0x04000164 RID: 356
	[SerializeField]
	private Vector2 mParticleSize = new Vector2(0.1f, 0.1f);

	// Token: 0x04000165 RID: 357
	[SerializeField]
	private float mSpeed = 0.1f;

	// Token: 0x04000166 RID: 358
	[SerializeField]
	private Vector3 mSpeedMask = Vector3.one;

	// Token: 0x04000167 RID: 359
	[SerializeField]
	private Color mColor = Color.white;

	// Token: 0x04000168 RID: 360
	[SerializeField]
	private Vector3 mForce = Vector3.zero;

	// Token: 0x04000169 RID: 361
	[SerializeField]
	private bool mCustomFacingDirection;

	// Token: 0x0400016A RID: 362
	[SerializeField]
	private Vector3 mFacingDirection = Vector3.up;

	// Token: 0x0400016B RID: 363
	[SerializeField]
	private bool mCustomUpDirection;

	// Token: 0x0400016C RID: 364
	[SerializeField]
	private Vector3 mUpDirection = new Vector3(0f, 1f, 0f);

	// Token: 0x0400016D RID: 365
	[SerializeField]
	private bool mStretchedBillboard;

	// Token: 0x0400016E RID: 366
	[SerializeField]
	private float mSpeedScaleMultiplier = 10f;

	// Token: 0x0400016F RID: 367
	[SerializeField]
	private bool mSpin;

	// Token: 0x04000170 RID: 368
	[SerializeField]
	private float mSpinSpeed;

	// Token: 0x04000171 RID: 369
	[SerializeField]
	private float mMinSpinSpeed = -1f;

	// Token: 0x04000172 RID: 370
	[SerializeField]
	private bool mCustomRotationAxis;

	// Token: 0x04000173 RID: 371
	[SerializeField]
	private Vector3 mRotationAxis = new Vector3(0f, 1f, 0f);

	// Token: 0x04000174 RID: 372
	[SerializeField]
	private PAParticleField.SoftParticleType mSoftParticles = PAParticleField.SoftParticleType.NearClipOnly;

	// Token: 0x04000175 RID: 373
	[SerializeField]
	private float mNearFadeDistance = 1f;

	// Token: 0x04000176 RID: 374
	[SerializeField]
	private float mNearFadeOffset;

	// Token: 0x04000177 RID: 375
	[SerializeField]
	private float mSoftness = 0.5f;

	// Token: 0x04000178 RID: 376
	[SerializeField]
	private PAParticleField.TurbulenceType mTurbulenceType;

	// Token: 0x04000179 RID: 377
	[SerializeField]
	private float mTurbulenceFrequency = 1f;

	// Token: 0x0400017A RID: 378
	[SerializeField]
	private float mTurbulenceAmplitude = 1f;

	// Token: 0x0400017B RID: 379
	[SerializeField]
	private Vector3 mTurbulenceScale = Vector3.one;

	// Token: 0x0400017C RID: 380
	[SerializeField]
	private Vector3 mTurbulenceOffsetSpeed = new Vector3(0f, 0.25f, 0f);

	// Token: 0x0400017D RID: 381
	[SerializeField]
	private Gradient mColorVariation = new Gradient();

	// Token: 0x0400017E RID: 382
	[SerializeField]
	private float mMinimumSize = 1f;

	// Token: 0x0400017F RID: 383
	[SerializeField]
	private float mMinimumSpeed = 1f;

	// Token: 0x04000180 RID: 384
	[SerializeField]
	private PAParticleField.MaterialType mMaterialType;

	// Token: 0x04000181 RID: 385
	[SerializeField]
	private Shader mShader;

	// Token: 0x04000182 RID: 386
	[SerializeField]
	private Texture2D mTexture;

	// Token: 0x04000183 RID: 387
	[SerializeField]
	private Vector2 mPivotOffset = new Vector2(0f, 0f);

	// Token: 0x04000184 RID: 388
	[SerializeField]
	private PAParticleField.TextureType mTextureType;

	// Token: 0x04000185 RID: 389
	[SerializeField]
	private int mSpriteColumns = 1;

	// Token: 0x04000186 RID: 390
	[SerializeField]
	private int mSpriteRows = 1;

	// Token: 0x04000187 RID: 391
	[SerializeField]
	private float mFramerate = 16f;

	// Token: 0x04000188 RID: 392
	[SerializeField]
	private float mCutOff = 0.01f;

	// Token: 0x04000189 RID: 393
	[SerializeField]
	private bool mReceiveShadows;

	// Token: 0x0400018A RID: 394
	[SerializeField]
	private ShadowCastingMode mCastShadows;

	// Token: 0x0400018B RID: 395
	private Mesh particleMesh;

	// Token: 0x0400018C RID: 396
	private MeshFilter meshFilter;

	// Token: 0x0400018D RID: 397
	private MeshRenderer meshRenderer;

	// Token: 0x0400018E RID: 398
	[SerializeField]
	private PAParticleMeshGenerator m_MeshGenerator;

	// Token: 0x0400018F RID: 399
	[SerializeField]
	public Material material;

	// Token: 0x04000190 RID: 400
	private Material renderingMaterial;

	// Token: 0x04000191 RID: 401
	private float time;

	// Token: 0x04000192 RID: 402
	private Vector3 speedTime = Vector3.zero;

	// Token: 0x04000193 RID: 403
	private Vector3 forceTime = Vector3.zero;

	// Token: 0x04000194 RID: 404
	private float spinTime;

	// Token: 0x04000195 RID: 405
	private Vector3 turbulenceOffsetTime = Vector3.zero;

	// Token: 0x04000196 RID: 406
	private float frameTime;

	// Token: 0x04000197 RID: 407
	private Vector3 position;

	// Token: 0x04000198 RID: 408
	private Vector3 deltaPosition;

	// Token: 0x04000199 RID: 409
	private Vector3 scale;

	// Token: 0x0400019C RID: 412
	private bool foundExclusionZones;

	// Token: 0x0400019D RID: 413
	private PAExclusionZone[] zones = new PAExclusionZone[3];

	// Token: 0x0400019E RID: 414
	[SerializeField]
	private Material temporarySerializableMaterial;

	// Token: 0x020004F4 RID: 1268
	public enum ParticleType
	{
		// Token: 0x0400206C RID: 8300
		Billboard,
		// Token: 0x0400206D RID: 8301
		Mesh,
		// Token: 0x0400206E RID: 8302
		Custom
	}

	// Token: 0x020004F5 RID: 1269
	public enum SimulationSpace
	{
		// Token: 0x04002070 RID: 8304
		World,
		// Token: 0x04002071 RID: 8305
		Local,
		// Token: 0x04002072 RID: 8306
		LocalWithDelta
	}

	// Token: 0x020004F6 RID: 1270
	public enum Shape
	{
		// Token: 0x04002074 RID: 8308
		Cube,
		// Token: 0x04002075 RID: 8309
		Sphere,
		// Token: 0x04002076 RID: 8310
		Cylinder
	}

	// Token: 0x020004F7 RID: 1271
	public enum EdgeMode
	{
		// Token: 0x04002078 RID: 8312
		Alpha,
		// Token: 0x04002079 RID: 8313
		Scale,
		// Token: 0x0400207A RID: 8314
		Both
	}

	// Token: 0x020004F8 RID: 1272
	public enum MaterialType
	{
		// Token: 0x0400207C RID: 8316
		Transparent,
		// Token: 0x0400207D RID: 8317
		TransparentLit,
		// Token: 0x0400207E RID: 8318
		Additive,
		// Token: 0x0400207F RID: 8319
		AdditiveLit,
		// Token: 0x04002080 RID: 8320
		CutOff,
		// Token: 0x04002081 RID: 8321
		CutOffLit,
		// Token: 0x04002082 RID: 8322
		Custom,
		// Token: 0x04002083 RID: 8323
		MeshDefault,
		// Token: 0x04002084 RID: 8324
		MeshUnlit
	}

	// Token: 0x020004F9 RID: 1273
	public enum TextureType
	{
		// Token: 0x04002086 RID: 8326
		Simple,
		// Token: 0x04002087 RID: 8327
		SpriteGrid,
		// Token: 0x04002088 RID: 8328
		AnimatedRows
	}

	// Token: 0x020004FA RID: 1274
	public enum SoftParticleType
	{
		// Token: 0x0400208A RID: 8330
		None,
		// Token: 0x0400208B RID: 8331
		NearClipOnly,
		// Token: 0x0400208C RID: 8332
		NearClipAndCameraDepth
	}

	// Token: 0x020004FB RID: 1275
	public enum TurbulenceType
	{
		// Token: 0x0400208E RID: 8334
		None,
		// Token: 0x0400208F RID: 8335
		Simplex2D,
		// Token: 0x04002090 RID: 8336
		Simplex
	}
}
