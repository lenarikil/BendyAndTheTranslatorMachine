using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A3 RID: 163
public class CH3CheckerPiece : TMGMonoBehaviour
{
	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x0600077F RID: 1919 RVA: 0x00030ED2 File Offset: 0x0002F0D2
	// (set) Token: 0x06000780 RID: 1920 RVA: 0x00030EDA File Offset: 0x0002F0DA
	public bool isPromoted { get; private set; }

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x06000781 RID: 1921 RVA: 0x00030EE3 File Offset: 0x0002F0E3
	// (set) Token: 0x06000782 RID: 1922 RVA: 0x00030EEB File Offset: 0x0002F0EB
	public bool isCaptured { get; private set; }

	// Token: 0x06000783 RID: 1923 RVA: 0x00030EF4 File Offset: 0x0002F0F4
	public void Initialize(CH3CheckerBoardSpace checkerBoardSpace, Transform parent, bool _isWhite)
	{
		this.CheckerBoardSpace = checkerBoardSpace;
		this.PieceColor = (_isWhite ? CheckerPieceColor.WHITE : CheckerPieceColor.BLACK);
		base.transform.SetParent(parent);
		base.transform.localPosition = this.CheckerBoardSpace.Position;
		base.transform.localEulerAngles = Vector3.zero;
		this.m_CheckerPiece = GameObject.CreatePrimitive(PrimitiveType.Cube);
		this.m_CheckerPiece.transform.SetParent(base.transform);
		this.m_CheckerPiece.transform.localPosition = Vector3.zero;
		this.m_CheckerPiece.transform.localEulerAngles = Vector3.zero;
		this.m_CheckerPiece.transform.localScale = new Vector3(0.2f, 0.04f, 0.2f);
		this.m_CheckerPiece.GetComponent<MeshRenderer>().material.color = (_isWhite ? Color.yellow : Color.black);
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x00030FDB File Offset: 0x0002F1DB
	public void Capture(float delay)
	{
		this.isCaptured = true;
		this.CheckerBoardSpace.CheckerPiece = null;
		Object.Destroy(this.m_CheckerPiece, delay);
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x00030FFC File Offset: 0x0002F1FC
	public void Promote()
	{
		if (this.isPromoted)
		{
			return;
		}
		this.isPromoted = true;
		this.m_CheckerPiece.transform.localScale += new Vector3(0f, 0.05f, 0f);
		this.m_CheckerPiece.GetComponent<MeshRenderer>().material.color = ((this.PieceColor == CheckerPieceColor.WHITE) ? Color.green : Color.red);
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x00031071 File Offset: 0x0002F271
	public void Reset(CH3CheckerBoardSpace originCheckerBoardSpace)
	{
		this.CheckerBoardSpace = originCheckerBoardSpace;
		base.transform.localPosition = this.CheckerBoardSpace.Position;
		this.m_CheckerPiece.SetActive(true);
		this.isCaptured = false;
		this.isPromoted = false;
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x000310AA File Offset: 0x0002F2AA
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006C4 RID: 1732
	public CH3CheckerBoardSpace CheckerBoardSpace;

	// Token: 0x040006C5 RID: 1733
	public CheckerPieceColor PieceColor;

	// Token: 0x040006C8 RID: 1736
	private GameObject m_CheckerPiece;

	// Token: 0x040006C9 RID: 1737
	private GameObject m_PromotedCheckerPiece;
}
