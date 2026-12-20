using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020006EA RID: 1770
public static class ArtixRandom
{
	// Token: 0x060033C8 RID: 13256 RVA: 0x0016B4DC File Offset: 0x001696DC
	public static int Range(int min, int max)
	{
		if (min >= max)
		{
			return min;
		}
		object obj = ArtixRandom.randomLock;
		int result;
		lock (obj)
		{
			result = min + ArtixRandom.random.Next(max - min + 1);
		}
		return result;
	}

	// Token: 0x060033C9 RID: 13257 RVA: 0x0016B530 File Offset: 0x00169730
	public static float Range(float min, float max)
	{
		object obj = ArtixRandom.randomLock;
		float result;
		lock (obj)
		{
			result = (float)((double)min + ArtixRandom.random.NextDouble() * (double)(max - min));
		}
		return result;
	}

	// Token: 0x060033CA RID: 13258 RVA: 0x0016B580 File Offset: 0x00169780
	public static bool RandomBool()
	{
		return ArtixRandom.Range(0, 1) == 0;
	}

	// Token: 0x060033CB RID: 13259 RVA: 0x0016B58C File Offset: 0x0016978C
	public static float GetRandomFactor(float factor)
	{
		return ArtixRandom.Range(1f - factor, 1f + factor);
	}

	// Token: 0x060033CC RID: 13260 RVA: 0x0016B5A1 File Offset: 0x001697A1
	public static T GetEnumValue<T>()
	{
		return ArtixRandom.GetEnumValue<T>(0, Enum.GetNames(typeof(T)).Length - 1);
	}

	// Token: 0x060033CD RID: 13261 RVA: 0x0016B5BC File Offset: 0x001697BC
	public static T GetEnumValue<T>(int startIndex, int endIndex)
	{
		Array values = Enum.GetValues(typeof(T));
		startIndex = startIndex.Clamp(0, endIndex);
		endIndex = endIndex.Clamp(startIndex, values.Length - 1);
		return (T)((object)values.GetValue(ArtixRandom.Range(startIndex, endIndex)));
	}

	// Token: 0x060033CE RID: 13262 RVA: 0x0016B608 File Offset: 0x00169808
	public static T GetEnumValue<T>(List<T> excludedValues)
	{
		Array values = Enum.GetValues(typeof(T));
		List<T> list = new List<T>();
		for (int i = 0; i < values.Length; i++)
		{
			T item = (T)((object)values.GetValue(i));
			if (!excludedValues.Contains(item))
			{
				list.Add(item);
			}
		}
		return ArtixRandom.GetElementOfList<T>(list);
	}

	// Token: 0x060033CF RID: 13263 RVA: 0x0016B65F File Offset: 0x0016985F
	public static IList<T> ShuffleList<T>(IList<T> list)
	{
		return ArtixRandom.ShuffleList<T>(list, 0, list.Count - 1);
	}

	// Token: 0x060033D0 RID: 13264 RVA: 0x0016B670 File Offset: 0x00169870
	public static IList<T> ShuffleList<T>(IList<T> list, int startIndex, int endIndex)
	{
		IList<T> list2 = new List<T>(list.Count);
		foreach (T item in list)
		{
			list2.Add(item);
		}
		startIndex = startIndex.Clamp(0, endIndex);
		endIndex = endIndex.Clamp(startIndex, list.Count - 1);
		for (int i = startIndex; i < endIndex; i++)
		{
			int index = ArtixRandom.Range(i, endIndex);
			T value = list2[index];
			list2[index] = list2[i];
			list2[i] = value;
		}
		return list2;
	}

	// Token: 0x060033D1 RID: 13265 RVA: 0x0016B718 File Offset: 0x00169918
	public static T GetElementOfList<T>(List<T> list)
	{
		if (list == null || list.Count == 0)
		{
			return default(T);
		}
		return list[ArtixRandom.Range(0, list.Count - 1)];
	}

	// Token: 0x060033D2 RID: 13266 RVA: 0x0016B750 File Offset: 0x00169950
	public static T GetElementOfList<T>(T[] list)
	{
		if (list == null || list.Length == 0)
		{
			return default(T);
		}
		return list[ArtixRandom.Range(0, list.Length - 1)];
	}

	// Token: 0x060033D3 RID: 13267 RVA: 0x0016B780 File Offset: 0x00169980
	public static T GetElementOfList<T>(List<T> list, List<T> excludedValues)
	{
		return ArtixRandom.GetElementOfList<T>((from t in list
		where !excludedValues.Contains(t)
		select t).ToList<T>());
	}

	// Token: 0x060033D4 RID: 13268 RVA: 0x0016B7B6 File Offset: 0x001699B6
	public static T GetElementOfList<T>(T[] list, T[] excludedValues)
	{
		return ArtixRandom.GetElementOfList<T>(list.ToList<T>(), excludedValues.ToList<T>());
	}

	// Token: 0x060033D5 RID: 13269 RVA: 0x0016B7CC File Offset: 0x001699CC
	public static void RandomPositionInCircle(float radius, out float x, out float y)
	{
		double num = (double)radius * Math.Sqrt((double)ArtixRandom.Range(0f, 1f));
		double num2 = 6.283185307179586 * (double)ArtixRandom.Range(0f, 1f);
		x = (float)(num * Math.Cos(num2));
		y = (float)(num * Math.Sin(num2));
	}

	// Token: 0x0400319B RID: 12699
	private static readonly object randomLock = new object();

	// Token: 0x0400319C RID: 12700
	private static readonly Random random = new Random();
}
