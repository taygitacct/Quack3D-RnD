using System;
using System.Collections;
using System.Collections.Generic;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003A2 RID: 930
public static class LiveEventLookAtHandler
{
	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x000BDB98 File Offset: 0x000BBD98
	public static int SchemaID
	{
		get
		{
			return 10;
		}
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x000BDB9C File Offset: 0x000BBD9C
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		float @float = liveEvent.GetFloat(schema, commandIndex, 0);
		float float2 = liveEvent.GetFloat(schema, commandIndex, 1);
		float float3 = liveEvent.GetFloat(schema, commandIndex, 2);
		float float4 = liveEvent.GetFloat(schema, commandIndex, 3);
		Vector3 a = new Vector3(@float, float2, float3);
		int num = liveEvent.CommandTimes[commandIndex];
		DateTime d = player.GetStartTime().AddMilliseconds((double)num);
		double totalSeconds = (GameTime.ServerTime - d).TotalSeconds;
		if (totalSeconds > (double)(2f + float4))
		{
			return;
		}
		List<LiveEventTag> list;
		if (Game.Instance.LiveEventTags.TryGetValue(@string, out list))
		{
			if ((double)float4 < 0.01)
			{
				using (List<LiveEventTag>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						LiveEventTag liveEventTag = enumerator.Current;
						if (!liveEventTag.IncludeChildTags)
						{
							Vector3 vector = a - liveEventTag.transform.position;
							if (!(vector == Vector3.zero))
							{
								liveEventTag.transform.rotation = Quaternion.LookRotation(vector);
							}
						}
					}
					return;
				}
			}
			if (totalSeconds > (double)float4)
			{
				using (List<LiveEventTag>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						LiveEventTag liveEventTag2 = enumerator.Current;
						if (!liveEventTag2.IncludeChildTags)
						{
							Vector3 vector2 = a - liveEventTag2.transform.position;
							if (!(vector2 == Vector3.zero))
							{
								liveEventTag2.transform.rotation = Quaternion.LookRotation(vector2);
							}
						}
					}
					return;
				}
			}
			foreach (LiveEventTag liveEventTag3 in list)
			{
				if (!liveEventTag3.IncludeChildTags)
				{
					Vector3 vector3 = a - liveEventTag3.transform.position;
					if (!(vector3 == Vector3.zero))
					{
						Quaternion targetRot = Quaternion.LookRotation(vector3);
						Game.Instance.StartCoroutine(LiveEventLookAtHandler.SmoothLook(liveEventTag3.transform, targetRot, float4));
					}
				}
			}
		}
	}

	// Token: 0x06001ECB RID: 7883 RVA: 0x000BDDD8 File Offset: 0x000BBFD8
	private static IEnumerator SmoothLook(Transform tform, Quaternion targetRot, float duration)
	{
		float elapsed = 0f;
		Quaternion startRotation = tform.rotation;
		while (elapsed < duration)
		{
			if (tform == null)
			{
				yield break;
			}
			float num = elapsed / duration;
			num = num * num * (3f - 2f * num);
			tform.rotation = Quaternion.Slerp(startRotation, targetRot, num);
			elapsed += Time.deltaTime;
			yield return null;
		}
		tform.rotation = targetRot;
		yield break;
	}
}
