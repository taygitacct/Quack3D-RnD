using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class AudioPoolObject : MonoBehaviour
{
	// Token: 0x1700000A RID: 10
	// (get) Token: 0x0600005C RID: 92 RVA: 0x000056A5 File Offset: 0x000038A5
	public float timePlayed
	{
		get
		{
			return this._timePlayed;
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x0600005D RID: 93 RVA: 0x000056AD File Offset: 0x000038AD
	// (set) Token: 0x0600005E RID: 94 RVA: 0x000056B5 File Offset: 0x000038B5
	public AudioSource MyAudioSource
	{
		get
		{
			return this.myAudioSource;
		}
		set
		{
			this.myAudioSource = value;
		}
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000056BE File Offset: 0x000038BE
	private void OnEnable()
	{
		if (!this.myAudioSource)
		{
			this.myAudioSource = base.GetComponent<AudioSource>();
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x000056D9 File Offset: 0x000038D9
	private void FixedUpdate()
	{
		if (this.isFollowing && this.toFollow != null)
		{
			base.transform.position = this.toFollow.position;
		}
		this.ApplyLowPassFilter(base.transform, true);
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000061 RID: 97 RVA: 0x00005714 File Offset: 0x00003914
	public bool IsLooping
	{
		get
		{
			return this.settings.IsLooping;
		}
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00005724 File Offset: 0x00003924
	private void ApplyLowPassFilter(Transform position, bool smoothChanges = false)
	{
		AudioLowPassFilter component = base.GetComponent<AudioLowPassFilter>();
		component.lowpassResonanceQ = 0f;
		if (!this.myAudioSource.spatialBlend.ApproximatelyEquals(1f) || Game.Instance == null || this.settings.BypassWaterEffects)
		{
			component.cutoffFrequency = 22000f;
			component.enabled = false;
			return;
		}
		Collider collider;
		bool flag = Game.Instance.IsUnderwater(position, out collider);
		Collider collider2;
		bool flag2 = Game.Instance.IsUnderwater(Game.Instance.cam.transform, out collider2);
		if (!flag && !flag2)
		{
			this.lowPassTarget = 22000f;
		}
		else if (flag && !flag2)
		{
			if (this.settings.BypassSurfaceWaterEffects)
			{
				this.lowPassTarget = 22000f;
			}
			else
			{
				float num = (collider.bounds.center.y + collider.bounds.extents.y - position.position.y) / 3f;
				num = Mathf.Clamp01(num);
				num = Mathf.Sin(num * 3.1415927f / 2f);
				this.lowPassTarget = Mathf.Lerp(22000f, 600f, num);
			}
		}
		else if (flag2 && !flag)
		{
			float num2 = (collider2.bounds.center.y + collider2.bounds.extents.y - Game.Instance.cam.transform.position.y) / 6f;
			num2 = Mathf.Clamp01(num2);
			num2 = Mathf.Sin(num2 * 3.1415927f / 2f);
			this.lowPassTarget = Mathf.Lerp(3666.6667f, 600f, num2);
		}
		else
		{
			this.lowPassTarget = 4500f;
		}
		component.enabled = true;
		if (!smoothChanges)
		{
			component.cutoffFrequency = this.lowPassTarget;
			return;
		}
		if (component.cutoffFrequency.ApproximatelyEquals(this.lowPassTarget))
		{
			if (this.lowPassTarget.ApproximatelyEquals(22000f))
			{
				component.enabled = false;
			}
			return;
		}
		float num3 = 15000f * Time.deltaTime;
		if (component.cutoffFrequency > 8000f)
		{
			num3 *= 4f;
		}
		if (Mathf.Abs(component.cutoffFrequency - this.lowPassTarget) < num3)
		{
			component.cutoffFrequency = this.lowPassTarget;
			return;
		}
		if (component.cutoffFrequency > this.lowPassTarget)
		{
			component.cutoffFrequency -= num3;
		}
		else
		{
			component.cutoffFrequency += num3;
		}
		if (component.cutoffFrequency > 22000f)
		{
			component.cutoffFrequency = 22000f;
		}
	}

	// Token: 0x06000063 RID: 99 RVA: 0x000059D4 File Offset: 0x00003BD4
	private static void SetAudioCurves(AudioSource targetAudioSource, AudioClipSettings settings)
	{
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, settings.Rolloff);
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix, settings.ReverbZone);
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.Spread, settings.Spread);
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.SpatialBlend, settings.SpatialBlendCurve);
		targetAudioSource.maxDistance = settings.AudioSourceMaxDistance;
		targetAudioSource.spatialBlend = settings.SpatialBlend;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00005A30 File Offset: 0x00003C30
	private static void SetAudioCurves(AudioSource targetAudioSource, AudioSource profile)
	{
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, profile.GetCustomCurve(AudioSourceCurveType.CustomRolloff));
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix, profile.GetCustomCurve(AudioSourceCurveType.ReverbZoneMix));
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.Spread, profile.GetCustomCurve(AudioSourceCurveType.Spread));
		targetAudioSource.SetCustomCurve(AudioSourceCurveType.SpatialBlend, profile.GetCustomCurve(AudioSourceCurveType.SpatialBlend));
		targetAudioSource.maxDistance = profile.maxDistance;
		targetAudioSource.spatialBlend = profile.spatialBlend;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00005A90 File Offset: 0x00003C90
	public void PlayAudioClip(AudioClip audioClip, AudioClipSettings settings)
	{
		this.settings = settings;
		float num = (float)(AudioSettings.dspTime + (double)settings.Delay);
		this._timePlayed = num;
		this.myAudioSource.clip = audioClip;
		this.myAudioSource.priority = (int)settings.SfxType;
		this.myAudioSource.pitch = settings.Pitch;
		this.myAudioSource.loop = settings.IsLooping;
		this.myAudioSource.panStereo = settings.Pan;
		this.myAudioSource.time = settings.Offset;
		this.myAudioSource.enabled = true;
		base.gameObject.SetActive(true);
		if (settings.SfxType == SFXType.Combat)
		{
			settings.Volume *= 0.7f;
		}
		else if (settings.SfxType == SFXType.Boss)
		{
			settings.Volume *= 1.6f;
		}
		else if (settings.SfxType == SFXType.Preview)
		{
			settings.Volume *= 0.1f;
			settings.SpatialBlend = 0f;
		}
		if (settings.Rolloff != null)
		{
			AudioPoolObject.SetAudioCurves(this.MyAudioSource, settings);
		}
		else if (settings.SfxType == SFXType.Boss)
		{
			AudioPoolObject.SetAudioCurves(this.MyAudioSource, AudioManager.BossPrefab.GetComponent<AudioSource>());
		}
		else if (settings.SfxType == SFXType.UI || settings.SfxType == SFXType.Cinematic)
		{
			AudioPoolObject.SetAudioCurves(this.MyAudioSource, AudioManager.NoReverbPrefab.GetComponent<AudioSource>());
		}
		else
		{
			AudioPoolObject.SetAudioCurves(this.MyAudioSource, AudioManager.AudioPrefab.GetComponent<AudioSource>());
		}
		if (settings.IsLooping)
		{
			this.volumeTarget = settings.Volume * settings.VolumeScale;
			this.myAudioSource.volume = 0f;
		}
		else
		{
			this.myAudioSource.volume = settings.Volume * settings.VolumeScale;
		}
		AudioManager.SetAudioSourceChannel(this.myAudioSource, settings.SfxType);
		if (settings.IsFollowing && settings.Position != null)
		{
			this.toFollow = settings.Position;
			this.isFollowing = true;
		}
		if (settings.Position != null && this.myAudioSource.spatialBlend > 0f)
		{
			base.transform.position = settings.Position.position;
			this.ApplyLowPassFilter(base.transform, false);
		}
		else
		{
			base.transform.position = Vector3.zero;
			this.myAudioSource.spatialBlend = 0f;
		}
		this.myAudioSource.PlayScheduled((double)num);
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
		if (!settings.IsLooping)
		{
			this.coroutine = base.StartCoroutine(this.WaitForClipToFinish(settings.Delay));
			return;
		}
		this.coroutine = base.StartCoroutine(this.VolumeRampUp(settings.VolumeOverTime));
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00005D48 File Offset: 0x00003F48
	public void VolumeUp(float volumeOverTime)
	{
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
		this.coroutine = base.StartCoroutine(this.VolumeRampUp(volumeOverTime));
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00005D78 File Offset: 0x00003F78
	private IEnumerator WaitForClipToFinish(float time = 0f)
	{
		yield return new WaitForSeconds(this.myAudioSource.clip.length * (1f / this.myAudioSource.pitch) + time);
		this.Complete(null);
		yield break;
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00005D8E File Offset: 0x00003F8E
	private IEnumerator VolumeRampUp(float volumeOverTime)
	{
		float elapsedTime = 0f;
		float currentVolume = this.myAudioSource.volume;
		while (!Mathf.Approximately(this.myAudioSource.volume, this.volumeTarget))
		{
			elapsedTime += Time.deltaTime / volumeOverTime;
			this.myAudioSource.volume = Mathf.Lerp(currentVolume, this.volumeTarget, elapsedTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00005DA4 File Offset: 0x00003FA4
	private IEnumerator VolumeRampDown(float volumeOverTime, Action onFinish)
	{
		float elapsedTime = 0f;
		float currentVolume = this.myAudioSource.volume;
		while (!Mathf.Approximately(this.myAudioSource.volume, 0f))
		{
			elapsedTime += Time.deltaTime / volumeOverTime;
			this.myAudioSource.volume = Mathf.Lerp(currentVolume, 0f, elapsedTime);
			yield return null;
		}
		if (onFinish != null)
		{
			onFinish();
		}
		yield break;
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00005DC1 File Offset: 0x00003FC1
	public void TryStopLoop()
	{
		if (this.settings.IsLooping)
		{
			this.Stop();
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00005DD6 File Offset: 0x00003FD6
	public void Stop()
	{
		if (this.stoppingLoop != null)
		{
			this.Complete(this.stoppingLoop);
		}
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
		this.Complete(null);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00005E10 File Offset: 0x00004010
	public void SoftStop(float volumeOverTime, AudioManager.AudioLoop loop = null)
	{
		if (this.stoppingLoop != null)
		{
			this.Complete(this.stoppingLoop);
		}
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
		if (this == null || !base.isActiveAndEnabled)
		{
			this.Complete(loop);
			return;
		}
		this.stoppingLoop = loop;
		this.coroutine = base.StartCoroutine(this.VolumeRampDown(volumeOverTime, delegate
		{
			this.Complete(loop);
		}));
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00005EAC File Offset: 0x000040AC
	public void RampDown(float volumeOverTime, Action onFinish)
	{
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
		if (this == null || !base.isActiveAndEnabled)
		{
			this.Complete(null);
			return;
		}
		this.coroutine = base.StartCoroutine(this.VolumeRampDown(volumeOverTime, onFinish));
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00005F04 File Offset: 0x00004104
	public void ResetAudioObject()
	{
		this.isFollowing = false;
		this.toFollow = null;
		this._timePlayed = 0f;
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
		AudioManager.ResetAudioSource(this.myAudioSource);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00005F50 File Offset: 0x00004150
	public void Complete(AudioManager.AudioLoop loop = null)
	{
		if (this == null)
		{
			return;
		}
		this.ResetAudioObject();
		AudioManager.OnPoolObjectComplete(this, this.settings, loop);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00005F6F File Offset: 0x0000416F
	private void OnDisable()
	{
		if (this.coroutine != null)
		{
			base.StopCoroutine(this.coroutine);
			this.coroutine = null;
		}
	}

	// Token: 0x04000062 RID: 98
	private AudioSource myAudioSource;

	// Token: 0x04000063 RID: 99
	private Coroutine coroutine;

	// Token: 0x04000064 RID: 100
	private bool isFollowing;

	// Token: 0x04000065 RID: 101
	private Transform toFollow;

	// Token: 0x04000066 RID: 102
	private float _timePlayed;

	// Token: 0x04000067 RID: 103
	private AudioClipSettings settings;

	// Token: 0x04000068 RID: 104
	private const float surfaceToWaterTransmissionLowerBound = 600f;

	// Token: 0x04000069 RID: 105
	private const float underwaterTransmission = 4500f;

	// Token: 0x0400006A RID: 106
	private const float airTransmission = 22000f;

	// Token: 0x0400006B RID: 107
	private const float surfaceToWaterTransitionHeight = 3f;

	// Token: 0x0400006C RID: 108
	private const float waterToSurfaceTransitionHeight = 6f;

	// Token: 0x0400006D RID: 109
	private const float hzChangePerSecond = 15000f;

	// Token: 0x0400006E RID: 110
	private float volumeTarget;

	// Token: 0x0400006F RID: 111
	private float lowPassTarget;

	// Token: 0x04000070 RID: 112
	private AudioManager.AudioLoop stoppingLoop;
}
