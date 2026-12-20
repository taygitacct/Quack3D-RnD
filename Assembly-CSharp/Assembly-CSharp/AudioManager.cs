using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200000C RID: 12
public static class AudioManager
{
	// Token: 0x06000036 RID: 54 RVA: 0x000047D4 File Offset: 0x000029D4
	private static void AddPlayingLoop(AudioClipSettings settings, AudioManager.AudioLoop loop)
	{
		if (settings.SourceEntity != null)
		{
			AudioManager.culledEntityLoops.Remove(settings.SourceEntity);
			AudioManager.playingEntityLoops[settings.SourceEntity] = loop;
			return;
		}
		if (settings.Position != null)
		{
			AudioManager.culledTransformLoops.Remove(settings.Position);
			AudioManager.playingTransformLoops[settings.Position] = loop;
		}
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0000483C File Offset: 0x00002A3C
	private static void AddCulledLoop(AudioClipSettings settings, AudioManager.AudioLoop loop)
	{
		if (settings.SourceEntity != null)
		{
			AudioManager.playingEntityLoops.Remove(settings.SourceEntity);
			AudioManager.culledEntityLoops[settings.SourceEntity] = loop;
			return;
		}
		if (settings.Position != null)
		{
			AudioManager.playingTransformLoops.Remove(settings.Position);
			AudioManager.culledTransformLoops[settings.Position] = loop;
		}
	}

	// Token: 0x06000038 RID: 56 RVA: 0x000048A4 File Offset: 0x00002AA4
	private static void RemoveLoop(AudioClipSettings settings)
	{
		if (settings.SourceEntity != null)
		{
			AudioManager.playingEntityLoops.Remove(settings.SourceEntity);
			AudioManager.culledEntityLoops.Remove(settings.SourceEntity);
			return;
		}
		if (settings.Position != null)
		{
			AudioManager.playingTransformLoops.Remove(settings.Position);
			AudioManager.culledTransformLoops.Remove(settings.Position);
		}
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0000490C File Offset: 0x00002B0C
	private static AudioManager.AudioLoop GetCulledAudioLoop(AudioClipSettings settings)
	{
		AudioManager.AudioLoop result = null;
		if (settings.SourceEntity != null)
		{
			AudioManager.culledEntityLoops.TryGetValue(settings.SourceEntity, out result);
		}
		else if (settings.Position != null)
		{
			AudioManager.culledTransformLoops.TryGetValue(settings.Position, out result);
		}
		return result;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0000495C File Offset: 0x00002B5C
	public static void OnPoolObjectComplete(AudioPoolObject poolObj, AudioClipSettings settings, AudioManager.AudioLoop loop)
	{
		AudioManager.AudioLoop audioLoop = (from x in AudioManager.culledTransformLoops.Values.Union(AudioManager.culledEntityLoops.Values)
		where x != loop && x.ShouldResume
		orderby (float)x.Priority * x.DistanceFromPlayer
		select x).FirstOrDefault<AudioManager.AudioLoop>();
		if (audioLoop != null)
		{
			audioLoop.Resume(poolObj);
			return;
		}
		AudioManager.AddToAudioQueue(poolObj.gameObject);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x000049E0 File Offset: 0x00002BE0
	public static void ResetAudioSource(AudioSource audioSource)
	{
		audioSource.Stop();
		audioSource.spatialBlend = 0f;
		audioSource.priority = 128;
		audioSource.loop = false;
		audioSource.clip = null;
		audioSource.volume = 0f;
		audioSource.enabled = false;
		AudioLowPassFilter component = audioSource.GetComponent<AudioLowPassFilter>();
		component.lowpassResonanceQ = 0f;
		component.cutoffFrequency = 22000f;
		component.enabled = false;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00004A4C File Offset: 0x00002C4C
	private static AudioPoolObject GetAvailablePoolObject(AudioClipSettings settings)
	{
		if (AudioManager.AudioObjectsQueue.Count != 0)
		{
			return AudioManager.RemoveFromAudioQueue();
		}
		AudioPoolObject audioPoolObject = AudioManager.CullClip(settings);
		if (audioPoolObject != null)
		{
			return audioPoolObject;
		}
		return AudioManager.CullLoop(settings);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00004A84 File Offset: 0x00002C84
	private static AudioPoolObject CullLoop(AudioClipSettings settings)
	{
		AudioManager.AudioLoop audioLoop = (from x in AudioManager.playingTransformLoops.Values.Union(AudioManager.playingEntityLoops.Values)
		where x.Priority > (int)settings.SfxType
		orderby x.Priority descending, x.DistanceFromPlayer descending
		select x).FirstOrDefault<AudioManager.AudioLoop>();
		return ((audioLoop != null) ? audioLoop.Cull() : null) ?? null;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00004B26 File Offset: 0x00002D26
	public static void AddToAudioQueue(GameObject newObject)
	{
		newObject.SetActive(false);
		AudioManager.AudioObjectsQueue.Add(newObject);
		if (AudioManager.AudioObjectsInUse.Contains(newObject.GetComponent<AudioSource>()))
		{
			AudioManager.AudioObjectsInUse.Remove(newObject.GetComponent<AudioSource>());
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00004B60 File Offset: 0x00002D60
	private static AudioPoolObject RemoveFromAudioQueue()
	{
		if (!AudioManager.AudioObjectsQueue.Any<GameObject>())
		{
			return null;
		}
		GameObject gameObject = AudioManager.AudioObjectsQueue.First<GameObject>();
		AudioManager.AudioObjectsQueue.Remove(gameObject);
		gameObject.SetActive(true);
		AudioManager.AudioObjectsInUse.Add(gameObject.GetComponent<AudioSource>());
		return gameObject.GetComponent<AudioPoolObject>();
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00004BB0 File Offset: 0x00002DB0
	public static void Init(SFXPlayer sfxPlayer)
	{
		AudioManager.playingTransformLoops = new Dictionary<Transform, AudioManager.AudioLoop>();
		AudioManager.culledTransformLoops = new Dictionary<Transform, AudioManager.AudioLoop>();
		AudioManager.playingEntityLoops = new Dictionary<Entity, AudioManager.AudioLoop>();
		AudioManager.culledEntityLoops = new Dictionary<Entity, AudioManager.AudioLoop>();
		AudioManager.audioSources = new GameObject("Audio Sources");
		AudioManager.AudioPrefab = (Resources.Load("Audio Objects/SFX Object") as GameObject);
		AudioManager.BossPrefab = (Resources.Load("Audio Objects/BossProfile") as GameObject);
		AudioManager.NoReverbPrefab = (Resources.Load("Audio Objects/NoReverbProfile") as GameObject);
		AudioManager.AudioObjectsQueue = new HashSet<GameObject>();
		AudioManager.AudioObjectsInUse = new List<AudioSource>();
		AudioManager.AudioPoolObjects = new List<AudioPoolObject>();
		for (int i = 0; i < AudioManager.maxCount; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(AudioManager.AudioPrefab, Vector3.zero, Quaternion.identity, AudioManager.audioSources.transform);
			AudioManager.AudioPoolObjects.Add(gameObject.GetComponent<AudioPoolObject>());
			AudioManager.AddToAudioQueue(gameObject);
		}
		AudioManager.backgroundAudioObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("Audio Objects/BGM Object") as GameObject, Vector3.zero, Quaternion.identity, AudioManager.audioSources.transform);
		AudioManager.loadAudioSettings = UnityEngine.Object.FindObjectOfType<LoadAudioSettings>();
		AudioManager.RegisterSFXPlayer(sfxPlayer);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00004CD0 File Offset: 0x00002ED0
	public static string GetRandomAudioClip(List<string> clips, ref int prevClipIndex)
	{
		if (clips.Count == 0)
		{
			return "";
		}
		int num;
		if (clips.Count == 1)
		{
			num = 0;
		}
		else if (prevClipIndex == -1 || prevClipIndex > clips.Count - 1)
		{
			num = ArtixRandom.Range(0, clips.Count - 1);
		}
		else
		{
			num = ArtixRandom.Range(0, clips.Count - 2);
			if (num >= prevClipIndex)
			{
				num++;
			}
		}
		prevClipIndex = num;
		return clips[num];
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00004D3C File Offset: 0x00002F3C
	public static void PlayNpcGreeting(NPC npc)
	{
		Game instance = Game.Instance;
		Dictionary<int, List<string>> dictionary;
		if (instance == null)
		{
			dictionary = null;
		}
		else
		{
			AreaData areaData = instance.AreaData;
			dictionary = ((areaData != null) ? areaData.NpcSfxGreetings : null);
		}
		Dictionary<int, List<string>> dictionary2 = dictionary;
		List<string> clips;
		if (dictionary2 != null && npc != null && dictionary2.TryGetValue(npc.NPCID, out clips))
		{
			AudioManager.GetRandomAudioClip(clips, ref AudioManager.greetingPrev);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00004D8C File Offset: 0x00002F8C
	public static void PlayNpcFarewell(NPC npc)
	{
		Game instance = Game.Instance;
		Dictionary<int, List<string>> dictionary;
		if (instance == null)
		{
			dictionary = null;
		}
		else
		{
			AreaData areaData = instance.AreaData;
			dictionary = ((areaData != null) ? areaData.NpcSfxFarewells : null);
		}
		Dictionary<int, List<string>> dictionary2 = dictionary;
		List<string> clips;
		if (dictionary2 != null && ((npc != null) ? npc.wrapperTransform : null) != null && dictionary2.TryGetValue(npc.NPCID, out clips))
		{
			AudioManager.GetRandomAudioClip(clips, ref AudioManager.farewellPrev);
		}
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00004DEC File Offset: 0x00002FEC
	public static void PlaySFXClip(AudioClip audioClip, AudioClipSettings settings)
	{
		if (!settings.PlayAtAnyDistance && settings.SpatialBlend > 0f && !settings.IsLooping && settings.InGame && (settings.Position.position - Entities.Instance.me.wrapper.transform.position).sqrMagnitude > AudioManager.thresholdDistance * AudioManager.thresholdDistance)
		{
			return;
		}
		if (settings.IsLooping)
		{
			if (settings.SourceEntity != null)
			{
				if (AudioManager.playingEntityLoops.ContainsKey(settings.SourceEntity))
				{
					return;
				}
			}
			else if (AudioManager.playingTransformLoops.ContainsKey(settings.Position))
			{
				return;
			}
		}
		AudioPoolObject availablePoolObject = AudioManager.GetAvailablePoolObject(settings);
		if (!settings.IsLooping)
		{
			if (availablePoolObject == null)
			{
				return;
			}
			availablePoolObject.PlayAudioClip(audioClip, settings);
			return;
		}
		else
		{
			if (!(availablePoolObject != null))
			{
				new AudioManager.AudioLoop().PlayCulled(audioClip, settings);
				return;
			}
			AudioManager.AudioLoop culledAudioLoop = AudioManager.GetCulledAudioLoop(settings);
			if (culledAudioLoop != null)
			{
				culledAudioLoop.Resume(availablePoolObject);
				return;
			}
			new AudioManager.AudioLoop().Play(availablePoolObject, audioClip, settings);
			return;
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00004EEC File Offset: 0x000030EC
	private static AudioPoolObject CullClip(AudioClipSettings settings)
	{
		int sfxType = (int)settings.SfxType;
		float num = 0f;
		float num2 = 0f;
		int index = 0;
		bool flag = false;
		int num3 = sfxType;
		float num4 = (float)AudioSettings.dspTime;
		bool flag2 = true;
		List<AudioSource> list = (from x in AudioManager.AudioObjectsInUse
		where !x.loop
		select x).ToList<AudioSource>();
		for (int i = 0; i < list.Count; i++)
		{
			AudioSource audioSource = list[i];
			float num5;
			if (settings.InGame && audioSource.transform != null)
			{
				num5 = (audioSource.transform.position - Entities.Instance.me.wrapper.transform.position).sqrMagnitude;
			}
			else
			{
				num5 = 0f;
			}
			float num6;
			if (audioSource.clip == null)
			{
				num6 = 1f;
			}
			else
			{
				num6 = (num4 - audioSource.GetComponent<AudioPoolObject>().timePlayed) / audioSource.clip.length;
			}
			if (audioSource.priority > num3)
			{
				num3 = audioSource.priority;
				flag2 = true;
				num2 = num5;
				num = num6;
				index = i;
				flag = true;
			}
			else if (audioSource.priority == num3 && num5 > AudioManager.closeThresholdDistance * AudioManager.closeThresholdDistance && num5 > num2)
			{
				num2 = num5;
				flag2 = false;
				index = i;
				flag = true;
			}
			else if (audioSource.priority == num3 && num6 > num && flag2)
			{
				num = num6;
				if (num > AudioManager.shortestClipPercent)
				{
					index = i;
					flag = true;
				}
			}
		}
		if (flag)
		{
			list[index].GetComponent<AudioPoolObject>().Complete(null);
			return AudioManager.RemoveFromAudioQueue();
		}
		return null;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x0000508F File Offset: 0x0000328F
	public static void PlayBGMClip(AudioClip audioClip)
	{
		AudioManager.backgroundAudioObject.GetComponent<AudioSourceUtilities>().PlayClip(audioClip);
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000050A1 File Offset: 0x000032A1
	public static string CurrentBGMClipName()
	{
		return AudioManager.backgroundAudioObject.GetComponent<AudioSourceUtilities>().CurrentClipName();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000050B4 File Offset: 0x000032B4
	public static void PlaySFXByMixerTrack(MixerTrack mt, AudioClipSettings settings)
	{
		if (settings.Volume.ApproximatelyEquals(0f))
		{
			settings.Volume = mt.Volume;
		}
		settings.Pitch = mt.Pitch;
		settings.IsLooping = mt.Loop;
		AudioManager.PlaySFXClip(mt.Clip, settings);
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00005108 File Offset: 0x00003308
	public static void PlaySFXByMixerTrack(MixerTrack mt)
	{
		AudioClipSettings audioClipSettings = new AudioClipSettings(mt.Clip.name, SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false);
		if (audioClipSettings.Volume.ApproximatelyEquals(0f))
		{
			audioClipSettings.Volume = mt.Volume;
		}
		AudioManager.PlaySFXClip(mt.Clip, audioClipSettings);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00005174 File Offset: 0x00003374
	public static void PlaySfx(string clipName)
	{
		AudioManager.PlaySFXByString(new AudioClipSettings(clipName, SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000051AE File Offset: 0x000033AE
	public static void PlaySfx(AudioClipSettings settings)
	{
		AudioManager.PlaySFXByString(settings);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000051B8 File Offset: 0x000033B8
	private static void PlaySFXByString(AudioClipSettings settings)
	{
		if (AudioManager.gameSFXPlayer == null)
		{
			return;
		}
		if (Session.MyPlayerData != null && Session.MyPlayerData.FartMode && (settings.SfxType == SFXType.Combat || settings.SfxType == SFXType.MyCombat))
		{
			settings.SfxName = ArtixRandom.GetElementOfList<string>(AudioManager.farts);
		}
		MixerTrack mixerTrack = AudioManager.gameSFXPlayer.MixerTracks.FirstOrDefault((MixerTrack x) => string.Compare(x.Name, settings.SfxName, StringComparison.OrdinalIgnoreCase) == 0);
		if (mixerTrack != null && mixerTrack.Clip != null)
		{
			AudioManager.PlaySFXByMixerTrack(mixerTrack, settings);
		}
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00005260 File Offset: 0x00003460
	public static void Stop(string clipname)
	{
		for (int i = AudioManager.AudioObjectsInUse.Count - 1; i >= 0; i--)
		{
			if (AudioManager.AudioObjectsInUse[i] == null)
			{
				Debug.LogError("Audio Manager: Object is null");
				return;
			}
			if (string.Equals(AudioManager.AudioObjectsInUse[i].clip.name, clipname, StringComparison.OrdinalIgnoreCase))
			{
				AudioPoolObject component = AudioManager.AudioObjectsInUse[i].GetComponent<AudioPoolObject>();
				if (component != null)
				{
					component.Complete(null);
				}
			}
		}
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000052DC File Offset: 0x000034DC
	public static void RegisterSFXPlayer(SFXPlayer sfx)
	{
		AudioManager.gameSFXPlayer = sfx;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000052E4 File Offset: 0x000034E4
	public static void AddTracks(List<MixerTrack> tracks)
	{
		foreach (MixerTrack track in tracks)
		{
			AudioManager.gameSFXPlayer.AddMixerTrack(track);
		}
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00005338 File Offset: 0x00003538
	public static void StopBGM()
	{
		AudioManager.backgroundAudioObject.GetComponent<AudioSourceUtilities>().FadeAndStop(1.5f);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00005350 File Offset: 0x00003550
	public static void CleanUp()
	{
		AudioManager.culledEntityLoops.Clear();
		AudioManager.culledTransformLoops.Clear();
		AudioManager.playingEntityLoops.Clear();
		AudioManager.playingTransformLoops.Clear();
		foreach (AudioPoolObject audioPoolObject in AudioManager.AudioPoolObjects)
		{
			audioPoolObject.TryStopLoop();
		}
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000053C8 File Offset: 0x000035C8
	public static void StopOrphanedLoops()
	{
		foreach (KeyValuePair<Transform, AudioManager.AudioLoop> keyValuePair in (from x in AudioManager.playingTransformLoops
		where x.Key == null
		select x).ToList<KeyValuePair<Transform, AudioManager.AudioLoop>>())
		{
			keyValuePair.Value.Stop();
		}
		foreach (KeyValuePair<Entity, AudioManager.AudioLoop> keyValuePair2 in (from x in AudioManager.playingEntityLoops
		where x.Key == null
		select x).ToList<KeyValuePair<Entity, AudioManager.AudioLoop>>())
		{
			keyValuePair2.Value.Stop();
		}
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000054B8 File Offset: 0x000036B8
	public static void StopLoop(Transform target)
	{
		AudioManager.AudioLoop audioLoop;
		AudioManager.playingTransformLoops.TryGetValue(target, out audioLoop);
		if (audioLoop != null)
		{
			audioLoop.Stop();
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x000054DC File Offset: 0x000036DC
	public static void StopLoop(Entity target)
	{
		AudioManager.AudioLoop audioLoop;
		AudioManager.playingEntityLoops.TryGetValue(target, out audioLoop);
		if (audioLoop != null)
		{
			audioLoop.Stop();
		}
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00005500 File Offset: 0x00003700
	public static void SetLoopMaxDistance(Transform target, float maxDistance, float volumeScale)
	{
		AudioManager.AudioLoop audioLoop;
		AudioManager.playingTransformLoops.TryGetValue(target, out audioLoop);
		if (audioLoop != null)
		{
			audioLoop.SetMaxDistance(maxDistance, volumeScale);
		}
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00005528 File Offset: 0x00003728
	public static void CullLoop(Transform target)
	{
		AudioManager.AudioLoop audioLoop;
		AudioManager.playingTransformLoops.TryGetValue(target, out audioLoop);
		if (audioLoop != null)
		{
			audioLoop.SoftCull();
		}
	}

	// Token: 0x06000057 RID: 87 RVA: 0x0000554C File Offset: 0x0000374C
	public static void CullLoop(Entity entity)
	{
		AudioManager.AudioLoop audioLoop;
		AudioManager.playingEntityLoops.TryGetValue(entity, out audioLoop);
		if (audioLoop != null)
		{
			audioLoop.SoftCull();
		}
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00005570 File Offset: 0x00003770
	public static void StopLoop(Transform target, Entity entity)
	{
		if (entity != null)
		{
			AudioManager.StopLoop(entity);
			return;
		}
		if (target != null)
		{
			AudioManager.StopLoop(target);
		}
	}

	// Token: 0x06000059 RID: 89 RVA: 0x0000558B File Offset: 0x0000378B
	public static void CullLoop(Transform target, Entity entity)
	{
		if (entity != null)
		{
			AudioManager.CullLoop(entity);
			return;
		}
		if (target != null)
		{
			AudioManager.CullLoop(target);
		}
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000055A8 File Offset: 0x000037A8
	public static void SetAudioSourceChannel(AudioSource audioSource, SFXType sfxType)
	{
		switch (sfxType)
		{
		case SFXType.Master:
			audioSource.outputAudioMixerGroup = AudioManager.loadAudioSettings.masterChannel;
			return;
		case SFXType.LiveEvent:
			break;
		case SFXType.BGM:
			audioSource.outputAudioMixerGroup = AudioManager.loadAudioSettings.backgroundMusicChannel;
			return;
		case SFXType.Cinematic:
			audioSource.outputAudioMixerGroup = AudioManager.loadAudioSettings.cinematicChannel;
			return;
		default:
			if (sfxType == SFXType.SFX)
			{
				audioSource.outputAudioMixerGroup = AudioManager.loadAudioSettings.soundEffectsChannel;
				return;
			}
			if (sfxType == SFXType.Ambient)
			{
				audioSource.outputAudioMixerGroup = AudioManager.loadAudioSettings.ambientChannel;
				return;
			}
			break;
		}
		audioSource.outputAudioMixerGroup = AudioManager.loadAudioSettings.soundEffectsChannel;
	}

	// Token: 0x0400003D RID: 61
	private static HashSet<GameObject> AudioObjectsQueue;

	// Token: 0x0400003E RID: 62
	private static GameObject backgroundAudioObject;

	// Token: 0x0400003F RID: 63
	public static GameObject AudioPrefab;

	// Token: 0x04000040 RID: 64
	public static GameObject NoReverbPrefab;

	// Token: 0x04000041 RID: 65
	public static GameObject BossPrefab;

	// Token: 0x04000042 RID: 66
	private static GameObject audioSources;

	// Token: 0x04000043 RID: 67
	private static float thresholdDistance = 50f;

	// Token: 0x04000044 RID: 68
	private static float closeThresholdDistance = 15f;

	// Token: 0x04000045 RID: 69
	private static float shortestClipPercent = 0.8f;

	// Token: 0x04000046 RID: 70
	private static int maxCount = 30;

	// Token: 0x04000047 RID: 71
	private static int greetingPrev = -1;

	// Token: 0x04000048 RID: 72
	private static int farewellPrev = -1;

	// Token: 0x04000049 RID: 73
	private static Dictionary<Transform, AudioManager.AudioLoop> playingTransformLoops;

	// Token: 0x0400004A RID: 74
	private static Dictionary<Transform, AudioManager.AudioLoop> culledTransformLoops;

	// Token: 0x0400004B RID: 75
	private static Dictionary<Entity, AudioManager.AudioLoop> playingEntityLoops;

	// Token: 0x0400004C RID: 76
	private static Dictionary<Entity, AudioManager.AudioLoop> culledEntityLoops;

	// Token: 0x0400004D RID: 77
	private static List<AudioSource> AudioObjectsInUse;

	// Token: 0x0400004E RID: 78
	private static List<AudioPoolObject> AudioPoolObjects;

	// Token: 0x0400004F RID: 79
	private static LoadAudioSettings loadAudioSettings;

	// Token: 0x04000050 RID: 80
	public static SFXPlayer gameSFXPlayer;

	// Token: 0x04000051 RID: 81
	private static readonly string[] farts = new string[]
	{
		"SFX_AF_ExplosiveGas",
		"SFX_AF_FreshGas",
		"SFX_AF_NoxiousGas",
		"SFX_AF_SparkleGas"
	};

	// Token: 0x020008E2 RID: 2274
	public class AudioLoop
	{
		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06003D6D RID: 15725 RVA: 0x00199C20 File Offset: 0x00197E20
		public bool ShouldResume
		{
			get
			{
				return !(this.poolObj != null) && !(this.settings.Position == null) && (!this.settings.IsEntity || (this.settings.SourceEntity != null && !(this.settings.SourceEntity.entitycontroller == null) && this.settings.SourceEntity.visualState != Entity.State.Dead)) && this.settings.ResumeDistance > 0f && (double)this.DistanceFromPlayer < (double)this.settings.ResumeDistance * 0.9;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06003D6E RID: 15726 RVA: 0x00199CCC File Offset: 0x00197ECC
		public float DistanceFromPlayer
		{
			get
			{
				if (this.settings.Position == null)
				{
					return 0f;
				}
				if (!this.settings.InGame)
				{
					return 0f;
				}
				return (this.settings.Position.position - Entities.Instance.me.wrapper.transform.position).sqrMagnitude;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06003D6F RID: 15727 RVA: 0x00199D3B File Offset: 0x00197F3B
		public int Priority
		{
			get
			{
				return (int)this.settings.SfxType;
			}
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x00199D48 File Offset: 0x00197F48
		public void Play(AudioPoolObject poolObj, AudioClip clip, AudioClipSettings settings)
		{
			AudioManager.AddPlayingLoop(settings, this);
			this.settings = settings;
			this.poolObj = poolObj;
			this.audioClip = clip;
			this.playTimestamp = DateTime.UtcNow;
			poolObj.PlayAudioClip(this.audioClip, settings);
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x00199D7E File Offset: 0x00197F7E
		public void PlayCulled(AudioClip clip, AudioClipSettings settings)
		{
			AudioManager.AddCulledLoop(settings, this);
			this.settings = settings;
			this.audioClip = clip;
			this.playTimestamp = DateTime.UtcNow;
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x00199DA0 File Offset: 0x00197FA0
		public void Resume(AudioPoolObject poolObj)
		{
			AudioManager.AddPlayingLoop(this.settings, this);
			this.poolObj = poolObj;
			float num = (float)(DateTime.UtcNow - this.playTimestamp).Ticks / 10000000f;
			this.settings.Offset = (num + this.settings.Offset) % this.audioClip.length;
			poolObj.PlayAudioClip(this.audioClip, this.settings);
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x00199E18 File Offset: 0x00198018
		public AudioPoolObject Cull()
		{
			AudioPoolObject result;
			try
			{
				AudioManager.AddCulledLoop(this.settings, this);
				this.poolObj.ResetAudioObject();
				result = this.poolObj;
			}
			finally
			{
				this.poolObj = null;
			}
			return result;
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x00199E60 File Offset: 0x00198060
		public void SoftCull()
		{
			AudioManager.RemoveLoop(this.settings);
			AudioPoolObject pObj = this.poolObj;
			this.poolObj.RampDown(this.settings.VolumeOverTime, delegate
			{
				AudioManager.AddCulledLoop(this.settings, this);
				pObj.Complete(this);
			});
			this.poolObj = null;
		}

		// Token: 0x06003D75 RID: 15733 RVA: 0x00199EBA File Offset: 0x001980BA
		public void Stop()
		{
			AudioManager.RemoveLoop(this.settings);
			this.poolObj.SoftStop(this.settings.VolumeOverTime, this);
			this.poolObj = null;
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x00199EE8 File Offset: 0x001980E8
		public void SetMaxDistance(float maxDistance, float volumeScale)
		{
			this.settings.AudioSourceMaxDistance = maxDistance;
			this.settings.VolumeScale = volumeScale;
			if (this.poolObj != null)
			{
				this.poolObj.MyAudioSource.maxDistance = maxDistance;
				this.poolObj.MyAudioSource.volume = this.settings.Volume * this.settings.VolumeScale;
			}
		}

		// Token: 0x04003B2D RID: 15149
		private AudioClipSettings settings;

		// Token: 0x04003B2E RID: 15150
		private AudioPoolObject poolObj;

		// Token: 0x04003B2F RID: 15151
		private AudioClip audioClip;

		// Token: 0x04003B30 RID: 15152
		private DateTime playTimestamp;
	}
}
