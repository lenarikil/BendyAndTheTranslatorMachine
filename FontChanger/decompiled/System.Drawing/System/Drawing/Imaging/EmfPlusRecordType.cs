using System;

namespace System.Drawing.Imaging
{
	// Token: 0x020000FF RID: 255
	public enum EmfPlusRecordType
	{
		// Token: 0x04000873 RID: 2163
		WmfRecordBase = 65536,
		// Token: 0x04000874 RID: 2164
		WmfSetBkColor = 66049,
		// Token: 0x04000875 RID: 2165
		WmfSetBkMode = 65794,
		// Token: 0x04000876 RID: 2166
		WmfSetMapMode,
		// Token: 0x04000877 RID: 2167
		WmfSetROP2,
		// Token: 0x04000878 RID: 2168
		WmfSetRelAbs,
		// Token: 0x04000879 RID: 2169
		WmfSetPolyFillMode,
		// Token: 0x0400087A RID: 2170
		WmfSetStretchBltMode,
		// Token: 0x0400087B RID: 2171
		WmfSetTextCharExtra,
		// Token: 0x0400087C RID: 2172
		WmfSetTextColor = 66057,
		// Token: 0x0400087D RID: 2173
		WmfSetTextJustification,
		// Token: 0x0400087E RID: 2174
		WmfSetWindowOrg,
		// Token: 0x0400087F RID: 2175
		WmfSetWindowExt,
		// Token: 0x04000880 RID: 2176
		WmfSetViewportOrg,
		// Token: 0x04000881 RID: 2177
		WmfSetViewportExt,
		// Token: 0x04000882 RID: 2178
		WmfOffsetWindowOrg,
		// Token: 0x04000883 RID: 2179
		WmfScaleWindowExt = 66576,
		// Token: 0x04000884 RID: 2180
		WmfOffsetViewportOrg = 66065,
		// Token: 0x04000885 RID: 2181
		WmfScaleViewportExt = 66578,
		// Token: 0x04000886 RID: 2182
		WmfLineTo = 66067,
		// Token: 0x04000887 RID: 2183
		WmfMoveTo,
		// Token: 0x04000888 RID: 2184
		WmfExcludeClipRect = 66581,
		// Token: 0x04000889 RID: 2185
		WmfIntersectClipRect,
		// Token: 0x0400088A RID: 2186
		WmfArc = 67607,
		// Token: 0x0400088B RID: 2187
		WmfEllipse = 66584,
		// Token: 0x0400088C RID: 2188
		WmfFloodFill,
		// Token: 0x0400088D RID: 2189
		WmfPie = 67610,
		// Token: 0x0400088E RID: 2190
		WmfRectangle = 66587,
		// Token: 0x0400088F RID: 2191
		WmfRoundRect = 67100,
		// Token: 0x04000890 RID: 2192
		WmfPatBlt,
		// Token: 0x04000891 RID: 2193
		WmfSaveDC = 65566,
		// Token: 0x04000892 RID: 2194
		WmfSetPixel = 66591,
		// Token: 0x04000893 RID: 2195
		WmfOffsetCilpRgn = 66080,
		// Token: 0x04000894 RID: 2196
		WmfTextOut = 66849,
		// Token: 0x04000895 RID: 2197
		WmfBitBlt = 67874,
		// Token: 0x04000896 RID: 2198
		WmfStretchBlt = 68387,
		// Token: 0x04000897 RID: 2199
		WmfPolygon = 66340,
		// Token: 0x04000898 RID: 2200
		WmfPolyline,
		// Token: 0x04000899 RID: 2201
		WmfEscape = 67110,
		// Token: 0x0400089A RID: 2202
		WmfRestoreDC = 65831,
		// Token: 0x0400089B RID: 2203
		WmfFillRegion = 66088,
		// Token: 0x0400089C RID: 2204
		WmfFrameRegion = 66601,
		// Token: 0x0400089D RID: 2205
		WmfInvertRegion = 65834,
		// Token: 0x0400089E RID: 2206
		WmfPaintRegion,
		// Token: 0x0400089F RID: 2207
		WmfSelectClipRegion,
		// Token: 0x040008A0 RID: 2208
		WmfSelectObject,
		// Token: 0x040008A1 RID: 2209
		WmfSetTextAlign,
		// Token: 0x040008A2 RID: 2210
		WmfChord = 67632,
		// Token: 0x040008A3 RID: 2211
		WmfSetMapperFlags = 66097,
		// Token: 0x040008A4 RID: 2212
		WmfExtTextOut = 68146,
		// Token: 0x040008A5 RID: 2213
		WmfSetDibToDev = 68915,
		// Token: 0x040008A6 RID: 2214
		WmfSelectPalette = 66100,
		// Token: 0x040008A7 RID: 2215
		WmfRealizePalette = 65589,
		// Token: 0x040008A8 RID: 2216
		WmfAnimatePalette = 66614,
		// Token: 0x040008A9 RID: 2217
		WmfSetPalEntries = 65591,
		// Token: 0x040008AA RID: 2218
		WmfPolyPolygon = 66872,
		// Token: 0x040008AB RID: 2219
		WmfResizePalette = 65849,
		// Token: 0x040008AC RID: 2220
		WmfDibBitBlt = 67904,
		// Token: 0x040008AD RID: 2221
		WmfDibStretchBlt = 68417,
		// Token: 0x040008AE RID: 2222
		WmfDibCreatePatternBrush = 65858,
		// Token: 0x040008AF RID: 2223
		WmfStretchDib = 69443,
		// Token: 0x040008B0 RID: 2224
		WmfExtFloodFill = 66888,
		// Token: 0x040008B1 RID: 2225
		WmfSetLayout = 65865,
		// Token: 0x040008B2 RID: 2226
		WmfDeleteObject = 66032,
		// Token: 0x040008B3 RID: 2227
		WmfCreatePalette = 65783,
		// Token: 0x040008B4 RID: 2228
		WmfCreatePatternBrush = 66041,
		// Token: 0x040008B5 RID: 2229
		WmfCreatePenIndirect = 66298,
		// Token: 0x040008B6 RID: 2230
		WmfCreateFontIndirect,
		// Token: 0x040008B7 RID: 2231
		WmfCreateBrushIndirect,
		// Token: 0x040008B8 RID: 2232
		WmfCreateRegion = 67327,
		// Token: 0x040008B9 RID: 2233
		EmfHeader = 1,
		// Token: 0x040008BA RID: 2234
		EmfPolyBezier,
		// Token: 0x040008BB RID: 2235
		EmfPolygon,
		// Token: 0x040008BC RID: 2236
		EmfPolyline,
		// Token: 0x040008BD RID: 2237
		EmfPolyBezierTo,
		// Token: 0x040008BE RID: 2238
		EmfPolyLineTo,
		// Token: 0x040008BF RID: 2239
		EmfPolyPolyline,
		// Token: 0x040008C0 RID: 2240
		EmfPolyPolygon,
		// Token: 0x040008C1 RID: 2241
		EmfSetWindowExtEx,
		// Token: 0x040008C2 RID: 2242
		EmfSetWindowOrgEx,
		// Token: 0x040008C3 RID: 2243
		EmfSetViewportExtEx,
		// Token: 0x040008C4 RID: 2244
		EmfSetViewportOrgEx,
		// Token: 0x040008C5 RID: 2245
		EmfSetBrushOrgEx,
		// Token: 0x040008C6 RID: 2246
		EmfEof,
		// Token: 0x040008C7 RID: 2247
		EmfSetPixelV,
		// Token: 0x040008C8 RID: 2248
		EmfSetMapperFlags,
		// Token: 0x040008C9 RID: 2249
		EmfSetMapMode,
		// Token: 0x040008CA RID: 2250
		EmfSetBkMode,
		// Token: 0x040008CB RID: 2251
		EmfSetPolyFillMode,
		// Token: 0x040008CC RID: 2252
		EmfSetROP2,
		// Token: 0x040008CD RID: 2253
		EmfSetStretchBltMode,
		// Token: 0x040008CE RID: 2254
		EmfSetTextAlign,
		// Token: 0x040008CF RID: 2255
		EmfSetColorAdjustment,
		// Token: 0x040008D0 RID: 2256
		EmfSetTextColor,
		// Token: 0x040008D1 RID: 2257
		EmfSetBkColor,
		// Token: 0x040008D2 RID: 2258
		EmfOffsetClipRgn,
		// Token: 0x040008D3 RID: 2259
		EmfMoveToEx,
		// Token: 0x040008D4 RID: 2260
		EmfSetMetaRgn,
		// Token: 0x040008D5 RID: 2261
		EmfExcludeClipRect,
		// Token: 0x040008D6 RID: 2262
		EmfIntersectClipRect,
		// Token: 0x040008D7 RID: 2263
		EmfScaleViewportExtEx,
		// Token: 0x040008D8 RID: 2264
		EmfScaleWindowExtEx,
		// Token: 0x040008D9 RID: 2265
		EmfSaveDC,
		// Token: 0x040008DA RID: 2266
		EmfRestoreDC,
		// Token: 0x040008DB RID: 2267
		EmfSetWorldTransform,
		// Token: 0x040008DC RID: 2268
		EmfModifyWorldTransform,
		// Token: 0x040008DD RID: 2269
		EmfSelectObject,
		// Token: 0x040008DE RID: 2270
		EmfCreatePen,
		// Token: 0x040008DF RID: 2271
		EmfCreateBrushIndirect,
		// Token: 0x040008E0 RID: 2272
		EmfDeleteObject,
		// Token: 0x040008E1 RID: 2273
		EmfAngleArc,
		// Token: 0x040008E2 RID: 2274
		EmfEllipse,
		// Token: 0x040008E3 RID: 2275
		EmfRectangle,
		// Token: 0x040008E4 RID: 2276
		EmfRoundRect,
		// Token: 0x040008E5 RID: 2277
		EmfRoundArc,
		// Token: 0x040008E6 RID: 2278
		EmfChord,
		// Token: 0x040008E7 RID: 2279
		EmfPie,
		// Token: 0x040008E8 RID: 2280
		EmfSelectPalette,
		// Token: 0x040008E9 RID: 2281
		EmfCreatePalette,
		// Token: 0x040008EA RID: 2282
		EmfSetPaletteEntries,
		// Token: 0x040008EB RID: 2283
		EmfResizePalette,
		// Token: 0x040008EC RID: 2284
		EmfRealizePalette,
		// Token: 0x040008ED RID: 2285
		EmfExtFloodFill,
		// Token: 0x040008EE RID: 2286
		EmfLineTo,
		// Token: 0x040008EF RID: 2287
		EmfArcTo,
		// Token: 0x040008F0 RID: 2288
		EmfPolyDraw,
		// Token: 0x040008F1 RID: 2289
		EmfSetArcDirection,
		// Token: 0x040008F2 RID: 2290
		EmfSetMiterLimit,
		// Token: 0x040008F3 RID: 2291
		EmfBeginPath,
		// Token: 0x040008F4 RID: 2292
		EmfEndPath,
		// Token: 0x040008F5 RID: 2293
		EmfCloseFigure,
		// Token: 0x040008F6 RID: 2294
		EmfFillPath,
		// Token: 0x040008F7 RID: 2295
		EmfStrokeAndFillPath,
		// Token: 0x040008F8 RID: 2296
		EmfStrokePath,
		// Token: 0x040008F9 RID: 2297
		EmfFlattenPath,
		// Token: 0x040008FA RID: 2298
		EmfWidenPath,
		// Token: 0x040008FB RID: 2299
		EmfSelectClipPath,
		// Token: 0x040008FC RID: 2300
		EmfAbortPath,
		// Token: 0x040008FD RID: 2301
		EmfReserved069,
		// Token: 0x040008FE RID: 2302
		EmfGdiComment,
		// Token: 0x040008FF RID: 2303
		EmfFillRgn,
		// Token: 0x04000900 RID: 2304
		EmfFrameRgn,
		// Token: 0x04000901 RID: 2305
		EmfInvertRgn,
		// Token: 0x04000902 RID: 2306
		EmfPaintRgn,
		// Token: 0x04000903 RID: 2307
		EmfExtSelectClipRgn,
		// Token: 0x04000904 RID: 2308
		EmfBitBlt,
		// Token: 0x04000905 RID: 2309
		EmfStretchBlt,
		// Token: 0x04000906 RID: 2310
		EmfMaskBlt,
		// Token: 0x04000907 RID: 2311
		EmfPlgBlt,
		// Token: 0x04000908 RID: 2312
		EmfSetDIBitsToDevice,
		// Token: 0x04000909 RID: 2313
		EmfStretchDIBits,
		// Token: 0x0400090A RID: 2314
		EmfExtCreateFontIndirect,
		// Token: 0x0400090B RID: 2315
		EmfExtTextOutA,
		// Token: 0x0400090C RID: 2316
		EmfExtTextOutW,
		// Token: 0x0400090D RID: 2317
		EmfPolyBezier16,
		// Token: 0x0400090E RID: 2318
		EmfPolygon16,
		// Token: 0x0400090F RID: 2319
		EmfPolyline16,
		// Token: 0x04000910 RID: 2320
		EmfPolyBezierTo16,
		// Token: 0x04000911 RID: 2321
		EmfPolylineTo16,
		// Token: 0x04000912 RID: 2322
		EmfPolyPolyline16,
		// Token: 0x04000913 RID: 2323
		EmfPolyPolygon16,
		// Token: 0x04000914 RID: 2324
		EmfPolyDraw16,
		// Token: 0x04000915 RID: 2325
		EmfCreateMonoBrush,
		// Token: 0x04000916 RID: 2326
		EmfCreateDibPatternBrushPt,
		// Token: 0x04000917 RID: 2327
		EmfExtCreatePen,
		// Token: 0x04000918 RID: 2328
		EmfPolyTextOutA,
		// Token: 0x04000919 RID: 2329
		EmfPolyTextOutW,
		// Token: 0x0400091A RID: 2330
		EmfSetIcmMode,
		// Token: 0x0400091B RID: 2331
		EmfCreateColorSpace,
		// Token: 0x0400091C RID: 2332
		EmfSetColorSpace,
		// Token: 0x0400091D RID: 2333
		EmfDeleteColorSpace,
		// Token: 0x0400091E RID: 2334
		EmfGlsRecord,
		// Token: 0x0400091F RID: 2335
		EmfGlsBoundedRecord,
		// Token: 0x04000920 RID: 2336
		EmfPixelFormat,
		// Token: 0x04000921 RID: 2337
		EmfDrawEscape,
		// Token: 0x04000922 RID: 2338
		EmfExtEscape,
		// Token: 0x04000923 RID: 2339
		EmfStartDoc,
		// Token: 0x04000924 RID: 2340
		EmfSmallTextOut,
		// Token: 0x04000925 RID: 2341
		EmfForceUfiMapping,
		// Token: 0x04000926 RID: 2342
		EmfNamedEscpae,
		// Token: 0x04000927 RID: 2343
		EmfColorCorrectPalette,
		// Token: 0x04000928 RID: 2344
		EmfSetIcmProfileA,
		// Token: 0x04000929 RID: 2345
		EmfSetIcmProfileW,
		// Token: 0x0400092A RID: 2346
		EmfAlphaBlend,
		// Token: 0x0400092B RID: 2347
		EmfSetLayout,
		// Token: 0x0400092C RID: 2348
		EmfTransparentBlt,
		// Token: 0x0400092D RID: 2349
		EmfReserved117,
		// Token: 0x0400092E RID: 2350
		EmfGradientFill,
		// Token: 0x0400092F RID: 2351
		EmfSetLinkedUfis,
		// Token: 0x04000930 RID: 2352
		EmfSetTextJustification,
		// Token: 0x04000931 RID: 2353
		EmfColorMatchToTargetW,
		// Token: 0x04000932 RID: 2354
		EmfCreateColorSpaceW,
		// Token: 0x04000933 RID: 2355
		EmfMax = 122,
		// Token: 0x04000934 RID: 2356
		EmfMin = 1,
		// Token: 0x04000935 RID: 2357
		EmfPlusRecordBase = 16384,
		// Token: 0x04000936 RID: 2358
		Invalid = 16384,
		// Token: 0x04000937 RID: 2359
		Header,
		// Token: 0x04000938 RID: 2360
		EndOfFile,
		// Token: 0x04000939 RID: 2361
		Comment,
		// Token: 0x0400093A RID: 2362
		GetDC,
		// Token: 0x0400093B RID: 2363
		MultiFormatStart,
		// Token: 0x0400093C RID: 2364
		MultiFormatSection,
		// Token: 0x0400093D RID: 2365
		MultiFormatEnd,
		// Token: 0x0400093E RID: 2366
		Object,
		// Token: 0x0400093F RID: 2367
		Clear,
		// Token: 0x04000940 RID: 2368
		FillRects,
		// Token: 0x04000941 RID: 2369
		DrawRects,
		// Token: 0x04000942 RID: 2370
		FillPolygon,
		// Token: 0x04000943 RID: 2371
		DrawLines,
		// Token: 0x04000944 RID: 2372
		FillEllipse,
		// Token: 0x04000945 RID: 2373
		DrawEllipse,
		// Token: 0x04000946 RID: 2374
		FillPie,
		// Token: 0x04000947 RID: 2375
		DrawPie,
		// Token: 0x04000948 RID: 2376
		DrawArc,
		// Token: 0x04000949 RID: 2377
		FillRegion,
		// Token: 0x0400094A RID: 2378
		FillPath,
		// Token: 0x0400094B RID: 2379
		DrawPath,
		// Token: 0x0400094C RID: 2380
		FillClosedCurve,
		// Token: 0x0400094D RID: 2381
		DrawClosedCurve,
		// Token: 0x0400094E RID: 2382
		DrawCurve,
		// Token: 0x0400094F RID: 2383
		DrawBeziers,
		// Token: 0x04000950 RID: 2384
		DrawImage,
		// Token: 0x04000951 RID: 2385
		DrawImagePoints,
		// Token: 0x04000952 RID: 2386
		DrawString,
		// Token: 0x04000953 RID: 2387
		SetRenderingOrigin,
		// Token: 0x04000954 RID: 2388
		SetAntiAliasMode,
		// Token: 0x04000955 RID: 2389
		SetTextRenderingHint,
		// Token: 0x04000956 RID: 2390
		SetTextContrast,
		// Token: 0x04000957 RID: 2391
		SetInterpolationMode,
		// Token: 0x04000958 RID: 2392
		SetPixelOffsetMode,
		// Token: 0x04000959 RID: 2393
		SetCompositingMode,
		// Token: 0x0400095A RID: 2394
		SetCompositingQuality,
		// Token: 0x0400095B RID: 2395
		Save,
		// Token: 0x0400095C RID: 2396
		Restore,
		// Token: 0x0400095D RID: 2397
		BeginContainer,
		// Token: 0x0400095E RID: 2398
		BeginContainerNoParams,
		// Token: 0x0400095F RID: 2399
		EndContainer,
		// Token: 0x04000960 RID: 2400
		SetWorldTransform,
		// Token: 0x04000961 RID: 2401
		ResetWorldTransform,
		// Token: 0x04000962 RID: 2402
		MultiplyWorldTransform,
		// Token: 0x04000963 RID: 2403
		TranslateWorldTransform,
		// Token: 0x04000964 RID: 2404
		ScaleWorldTransform,
		// Token: 0x04000965 RID: 2405
		RotateWorldTransform,
		// Token: 0x04000966 RID: 2406
		SetPageTransform,
		// Token: 0x04000967 RID: 2407
		ResetClip,
		// Token: 0x04000968 RID: 2408
		SetClipRect,
		// Token: 0x04000969 RID: 2409
		SetClipPath,
		// Token: 0x0400096A RID: 2410
		SetClipRegion,
		// Token: 0x0400096B RID: 2411
		OffsetClip,
		// Token: 0x0400096C RID: 2412
		DrawDriverString,
		// Token: 0x0400096D RID: 2413
		Total,
		// Token: 0x0400096E RID: 2414
		Max = 16438,
		// Token: 0x0400096F RID: 2415
		Min = 16385
	}
}
