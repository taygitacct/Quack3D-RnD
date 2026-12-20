using System;
using System.Linq;

// Token: 0x020006E8 RID: 1768
public static class ArtixMath
{
	// Token: 0x060033B4 RID: 13236 RVA: 0x0016B2B0 File Offset: 0x001694B0
	public static T Clamp<T>(this T value, T min, T max) where T : IComparable
	{
		value = ((value.CompareTo(max) > 0) ? max : value);
		value = ((value.CompareTo(min) < 0) ? min : value);
		return value;
	}

	// Token: 0x060033B5 RID: 13237 RVA: 0x0016B2EB File Offset: 0x001694EB
	public static bool Between<T>(this T value, T min, T max) where T : IComparable
	{
		return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
	}

	// Token: 0x060033B6 RID: 13238 RVA: 0x0016B320 File Offset: 0x00169520
	public static int Mod(int a, int n)
	{
		if (n == 0)
		{
			throw new ArgumentOutOfRangeException("n", "(a mod 0) is undefined.");
		}
		int num = a % n;
		if ((n > 0 && num < 0) || (n < 0 && num > 0))
		{
			return num + n;
		}
		return num;
	}

	// Token: 0x060033B7 RID: 13239 RVA: 0x0016B359 File Offset: 0x00169559
	public static T Max<T>(params T[] values)
	{
		return values.Max<T>();
	}

	// Token: 0x060033B8 RID: 13240 RVA: 0x0016B361 File Offset: 0x00169561
	public static T Min<T>(params T[] values)
	{
		return values.Min<T>();
	}

	// Token: 0x060033B9 RID: 13241 RVA: 0x0016B369 File Offset: 0x00169569
	public static float Normalize(float value, float min, float max)
	{
		return (value - min) / (max - min);
	}

	// Token: 0x060033BA RID: 13242 RVA: 0x0016B372 File Offset: 0x00169572
	public static float RoundToNearest(float value, float roundTo)
	{
		return (float)(Math.Round((double)(value / roundTo)) * (double)roundTo);
	}

	// Token: 0x060033BB RID: 13243 RVA: 0x0016B381 File Offset: 0x00169581
	public static bool ApproximatelyEquals(this float value, float num)
	{
		return Math.Abs(value - num) < 0.02f;
	}

	// Token: 0x060033BC RID: 13244 RVA: 0x0016B392 File Offset: 0x00169592
	public static bool BitGet(long num, int index)
	{
		return (num & 1L << index - 1) != 0L;
	}

	// Token: 0x060033BD RID: 13245 RVA: 0x0016B3A3 File Offset: 0x001695A3
	public static long BitSet(long num, int index)
	{
		num |= 1L << index - 1;
		return num;
	}

	// Token: 0x060033BE RID: 13246 RVA: 0x0016B3B3 File Offset: 0x001695B3
	public static long BitClear(long num, int index)
	{
		num &= ~(1L << index - 1);
		return num;
	}

	// Token: 0x060033BF RID: 13247 RVA: 0x0016B3C4 File Offset: 0x001695C4
	public static bool DoSegmentsOverlap(float aStart, float aEnd, float bStart, float bEnd)
	{
		return ArtixMath.DoesAngleIntersectSegment(aStart, bStart, bEnd) || ArtixMath.DoesAngleIntersectSegment(aEnd, bStart, bEnd) || ArtixMath.DoesAngleIntersectSegment(bStart, aStart, aEnd) || ArtixMath.DoesAngleIntersectSegment(bEnd, aStart, aEnd);
	}

	// Token: 0x060033C0 RID: 13248 RVA: 0x0016B3F0 File Offset: 0x001695F0
	public static bool DoesAngleIntersectSegment(float angle, float segmentStart, float segmentEnd)
	{
		angle = (angle + 360f) % 360f;
		segmentStart = (segmentStart + 360f) % 360f;
		segmentEnd = (segmentEnd + 360f) % 360f;
		if (segmentStart > segmentEnd)
		{
			if (angle >= segmentStart || angle <= segmentEnd)
			{
				return true;
			}
		}
		else if (angle >= segmentStart && angle <= segmentEnd)
		{
			return true;
		}
		return false;
	}
}
