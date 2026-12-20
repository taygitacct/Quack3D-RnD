using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003A7 RID: 935
public static class LiveEventPlayTag
{
	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000BDFB9 File Offset: 0x000BC1B9
	public static int SchemaID
	{
		get
		{
			return 8;
		}
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x000BDFBC File Offset: 0x000BC1BC
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventClientPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		int num = liveEvent.CommandTimes[commandIndex];
		DateTime d = player.GetStartTime().AddMilliseconds((double)num);
		double num2 = (GameTime.ServerTime - d).TotalSeconds;
		List<AudioSource> list;
		if (Game.Instance.LiveEventAudioSources.TryGetValue(@string, out list))
		{
			foreach (AudioSource audioSource in list)
			{
				if (num2 <= (double)audioSource.clip.length)
				{
					if (num2 < 0.0)
					{
						num2 = 0.0;
					}
					AudioManager.PlaySFXClip(audioSource.clip, new AudioClipSettings(audioSource.clip, audioSource, 0f, true, 0f, 1f, null, true, 1f, SFXType.LiveEvent, -1f, (float)num2, true));
					player.AddSfxClipName(audioSource.clip.name);
				}
			}
		}
		if (num2 > 2.0)
		{
			return;
		}
		List<ParticleSystem> list2;
		if (Game.Instance.LiveEventParticleSystems.TryGetValue(@string, out list2))
		{
			foreach (ParticleSystem particleSystem in list2)
			{
				if (particleSystem != null)
				{
					particleSystem.Play();
				}
			}
		}
	}
}
