using System;

namespace System.Drawing.Printing
{
	// Token: 0x020000BA RID: 186
	public enum PaperKind
	{
		// Token: 0x0400066C RID: 1644
		Custom,
		// Token: 0x0400066D RID: 1645
		Letter,
		// Token: 0x0400066E RID: 1646
		Legal = 5,
		// Token: 0x0400066F RID: 1647
		A4 = 9,
		// Token: 0x04000670 RID: 1648
		CSheet = 24,
		// Token: 0x04000671 RID: 1649
		DSheet,
		// Token: 0x04000672 RID: 1650
		ESheet,
		// Token: 0x04000673 RID: 1651
		LetterSmall = 2,
		// Token: 0x04000674 RID: 1652
		Tabloid,
		// Token: 0x04000675 RID: 1653
		Ledger,
		// Token: 0x04000676 RID: 1654
		Statement = 6,
		// Token: 0x04000677 RID: 1655
		Executive,
		// Token: 0x04000678 RID: 1656
		A3,
		// Token: 0x04000679 RID: 1657
		A4Small = 10,
		// Token: 0x0400067A RID: 1658
		A5,
		// Token: 0x0400067B RID: 1659
		B4,
		// Token: 0x0400067C RID: 1660
		B5,
		// Token: 0x0400067D RID: 1661
		Folio,
		// Token: 0x0400067E RID: 1662
		Quarto,
		// Token: 0x0400067F RID: 1663
		Standard10x14,
		// Token: 0x04000680 RID: 1664
		Standard11x17,
		// Token: 0x04000681 RID: 1665
		Note,
		// Token: 0x04000682 RID: 1666
		Number9Envelope,
		// Token: 0x04000683 RID: 1667
		Number10Envelope,
		// Token: 0x04000684 RID: 1668
		Number11Envelope,
		// Token: 0x04000685 RID: 1669
		Number12Envelope,
		// Token: 0x04000686 RID: 1670
		Number14Envelope,
		// Token: 0x04000687 RID: 1671
		DLEnvelope = 27,
		// Token: 0x04000688 RID: 1672
		C5Envelope,
		// Token: 0x04000689 RID: 1673
		C3Envelope,
		// Token: 0x0400068A RID: 1674
		C4Envelope,
		// Token: 0x0400068B RID: 1675
		C6Envelope,
		// Token: 0x0400068C RID: 1676
		C65Envelope,
		// Token: 0x0400068D RID: 1677
		B4Envelope,
		// Token: 0x0400068E RID: 1678
		B5Envelope,
		// Token: 0x0400068F RID: 1679
		B6Envelope,
		// Token: 0x04000690 RID: 1680
		ItalyEnvelope,
		// Token: 0x04000691 RID: 1681
		MonarchEnvelope,
		// Token: 0x04000692 RID: 1682
		PersonalEnvelope,
		// Token: 0x04000693 RID: 1683
		USStandardFanfold,
		// Token: 0x04000694 RID: 1684
		GermanStandardFanfold,
		// Token: 0x04000695 RID: 1685
		GermanLegalFanfold,
		// Token: 0x04000696 RID: 1686
		IsoB4,
		// Token: 0x04000697 RID: 1687
		JapanesePostcard,
		// Token: 0x04000698 RID: 1688
		Standard9x11,
		// Token: 0x04000699 RID: 1689
		Standard10x11,
		// Token: 0x0400069A RID: 1690
		Standard15x11,
		// Token: 0x0400069B RID: 1691
		InviteEnvelope,
		// Token: 0x0400069C RID: 1692
		LetterExtra = 50,
		// Token: 0x0400069D RID: 1693
		LegalExtra,
		// Token: 0x0400069E RID: 1694
		TabloidExtra,
		// Token: 0x0400069F RID: 1695
		A4Extra,
		// Token: 0x040006A0 RID: 1696
		LetterTransverse,
		// Token: 0x040006A1 RID: 1697
		A4Transverse,
		// Token: 0x040006A2 RID: 1698
		LetterExtraTransverse,
		// Token: 0x040006A3 RID: 1699
		APlus,
		// Token: 0x040006A4 RID: 1700
		BPlus,
		// Token: 0x040006A5 RID: 1701
		LetterPlus,
		// Token: 0x040006A6 RID: 1702
		A4Plus,
		// Token: 0x040006A7 RID: 1703
		A5Transverse,
		// Token: 0x040006A8 RID: 1704
		B5Transverse,
		// Token: 0x040006A9 RID: 1705
		A3Extra,
		// Token: 0x040006AA RID: 1706
		A5Extra,
		// Token: 0x040006AB RID: 1707
		B5Extra,
		// Token: 0x040006AC RID: 1708
		A2,
		// Token: 0x040006AD RID: 1709
		A3Transverse,
		// Token: 0x040006AE RID: 1710
		A3ExtraTransverse,
		// Token: 0x040006AF RID: 1711
		JapaneseDoublePostcard,
		// Token: 0x040006B0 RID: 1712
		A6,
		// Token: 0x040006B1 RID: 1713
		JapaneseEnvelopeKakuNumber2,
		// Token: 0x040006B2 RID: 1714
		JapaneseEnvelopeKakuNumber3,
		// Token: 0x040006B3 RID: 1715
		JapaneseEnvelopeChouNumber3,
		// Token: 0x040006B4 RID: 1716
		JapaneseEnvelopeChouNumber4,
		// Token: 0x040006B5 RID: 1717
		LetterRotated,
		// Token: 0x040006B6 RID: 1718
		A3Rotated,
		// Token: 0x040006B7 RID: 1719
		A4Rotated,
		// Token: 0x040006B8 RID: 1720
		A5Rotated,
		// Token: 0x040006B9 RID: 1721
		B4JisRotated,
		// Token: 0x040006BA RID: 1722
		B5JisRotated,
		// Token: 0x040006BB RID: 1723
		JapanesePostcardRotated,
		// Token: 0x040006BC RID: 1724
		JapaneseDoublePostcardRotated,
		// Token: 0x040006BD RID: 1725
		A6Rotated,
		// Token: 0x040006BE RID: 1726
		JapaneseEnvelopeKakuNumber2Rotated,
		// Token: 0x040006BF RID: 1727
		JapaneseEnvelopeKakuNumber3Rotated,
		// Token: 0x040006C0 RID: 1728
		JapaneseEnvelopeChouNumber3Rotated,
		// Token: 0x040006C1 RID: 1729
		JapaneseEnvelopeChouNumber4Rotated,
		// Token: 0x040006C2 RID: 1730
		B6Jis,
		// Token: 0x040006C3 RID: 1731
		B6JisRotated,
		// Token: 0x040006C4 RID: 1732
		Standard12x11,
		// Token: 0x040006C5 RID: 1733
		JapaneseEnvelopeYouNumber4,
		// Token: 0x040006C6 RID: 1734
		JapaneseEnvelopeYouNumber4Rotated,
		// Token: 0x040006C7 RID: 1735
		Prc16K,
		// Token: 0x040006C8 RID: 1736
		Prc32K,
		// Token: 0x040006C9 RID: 1737
		Prc32KBig,
		// Token: 0x040006CA RID: 1738
		PrcEnvelopeNumber1,
		// Token: 0x040006CB RID: 1739
		PrcEnvelopeNumber2,
		// Token: 0x040006CC RID: 1740
		PrcEnvelopeNumber3,
		// Token: 0x040006CD RID: 1741
		PrcEnvelopeNumber4,
		// Token: 0x040006CE RID: 1742
		PrcEnvelopeNumber5,
		// Token: 0x040006CF RID: 1743
		PrcEnvelopeNumber6,
		// Token: 0x040006D0 RID: 1744
		PrcEnvelopeNumber7,
		// Token: 0x040006D1 RID: 1745
		PrcEnvelopeNumber8,
		// Token: 0x040006D2 RID: 1746
		PrcEnvelopeNumber9,
		// Token: 0x040006D3 RID: 1747
		PrcEnvelopeNumber10,
		// Token: 0x040006D4 RID: 1748
		Prc16KRotated,
		// Token: 0x040006D5 RID: 1749
		Prc32KRotated,
		// Token: 0x040006D6 RID: 1750
		Prc32KBigRotated,
		// Token: 0x040006D7 RID: 1751
		PrcEnvelopeNumber1Rotated,
		// Token: 0x040006D8 RID: 1752
		PrcEnvelopeNumber2Rotated,
		// Token: 0x040006D9 RID: 1753
		PrcEnvelopeNumber3Rotated,
		// Token: 0x040006DA RID: 1754
		PrcEnvelopeNumber4Rotated,
		// Token: 0x040006DB RID: 1755
		PrcEnvelopeNumber5Rotated,
		// Token: 0x040006DC RID: 1756
		PrcEnvelopeNumber6Rotated,
		// Token: 0x040006DD RID: 1757
		PrcEnvelopeNumber7Rotated,
		// Token: 0x040006DE RID: 1758
		PrcEnvelopeNumber8Rotated,
		// Token: 0x040006DF RID: 1759
		PrcEnvelopeNumber9Rotated,
		// Token: 0x040006E0 RID: 1760
		PrcEnvelopeNumber10Rotated
	}
}
