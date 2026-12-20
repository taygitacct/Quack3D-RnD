using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000349 RID: 841
public class SoundTracks : MonoBehaviour
{
	// Token: 0x170003CE RID: 974
	// (get) Token: 0x06001C8C RID: 7308 RVA: 0x000B1FFA File Offset: 0x000B01FA
	public static SoundTracks Instance
	{
		get
		{
			if (SoundTracks.instance == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(new GameObject());
				gameObject.name = "SoundTracks";
				SoundTracks.instance = gameObject.AddComponent<SoundTracks>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return SoundTracks.instance;
		}
	}

	// Token: 0x06001C8D RID: 7309 RVA: 0x000B2033 File Offset: 0x000B0233
	public void Clear()
	{
		if (this.currentMusicPlayer != null)
		{
			UnityEngine.Object.Destroy(this.currentMusicPlayer.gameObject);
			this.currentMusicPlayer = null;
		}
		this.soundTracks.Clear();
	}

	// Token: 0x06001C8E RID: 7310 RVA: 0x000B2065 File Offset: 0x000B0265
	public void Set(Dictionary<int, SoundTrack> soundTracks)
	{
		this.Clear();
		this.soundTracks = soundTracks;
	}

	// Token: 0x06001C8F RID: 7311 RVA: 0x000B2074 File Offset: 0x000B0274
	public bool Has(int soundTrackID)
	{
		return this.soundTracks.ContainsKey(soundTrackID);
	}

	// Token: 0x06001C90 RID: 7312 RVA: 0x000B2082 File Offset: 0x000B0282
	public List<SoundTrack> All()
	{
		return (from t in this.soundTracks.Values
		orderby t.prefab
		select t).ToList<SoundTrack>();
	}

	// Token: 0x06001C91 RID: 7313 RVA: 0x000B20B8 File Offset: 0x000B02B8
	public SoundTrack Get(int soundTrackID)
	{
		SoundTrack result;
		if (!this.soundTracks.TryGetValue(soundTrackID, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x06001C92 RID: 7314 RVA: 0x000B20D8 File Offset: 0x000B02D8
	public IEnumerator Play(string soundTrackName, string previousSoundTrackName = "")
	{
		this.previousSoundTrackName = previousSoundTrackName;
		SoundTrack soundTrack = this.soundTracks.Values.FirstOrDefault((SoundTrack x) => x.prefab == soundTrackName);
		if (soundTrack == null)
		{
			yield break;
		}
		if (this.soundTracks.ContainsKey(soundTrack.id))
		{
			yield return base.StartCoroutine(this.LoadSoundTrack(soundTrack.id, false));
			AudioManager.PlayBGMClip(this.currentMusicPlayer.Playlist[0].Clip);
		}
		yield break;
	}

	// Token: 0x06001C93 RID: 7315 RVA: 0x000B20F5 File Offset: 0x000B02F5
	public IEnumerator PlayPrevious()
	{
		if (string.IsNullOrEmpty(this.previousSoundTrackName))
		{
			yield break;
		}
		yield return this.Play(this.previousSoundTrackName, "");
		yield break;
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x000B2104 File Offset: 0x000B0304
	public IEnumerator Play(int soundTrackID, bool showLoader)
	{
		this.previousSoundTrackName = "";
		if (this.soundTracks.ContainsKey(soundTrackID))
		{
			yield return base.StartCoroutine(this.LoadSoundTrack(soundTrackID, showLoader));
			AudioManager.PlayBGMClip(this.currentMusicPlayer.Playlist[0].Clip);
		}
		yield break;
	}

	// Token: 0x06001C95 RID: 7317 RVA: 0x000B2121 File Offset: 0x000B0321
	private IEnumerator LoadSoundTrack(int soundTrackID, bool showLoader)
	{
		SoundTrack soundTrack = this.soundTracks[soundTrackID];
		AssetBundleLoader soundTrackLoader = AssetBundleManager.LoadAssetBundle(soundTrack.bundle, null);
		while (!soundTrackLoader.isDone)
		{
			if (showLoader)
			{
				Loader.show("Loading Sound Track..", soundTrackLoader.GetProgress());
			}
			yield return null;
		}
		if (!string.IsNullOrEmpty(soundTrackLoader.Error))
		{
			Debug.LogError(soundTrackLoader.Error);
			MessageBox.Show("Load Failure", "Sound Track asset bundle could not be loaded.", null);
			yield break;
		}
		AssetBundleRequest abr = soundTrackLoader.Asset.LoadAssetAsync<GameObject>(soundTrack.prefab);
		yield return abr;
		if (abr.asset == null)
		{
			MessageBox.Show("Load Failure", "Sound Track prefab could not be loaded from the assetbundle.", null);
			yield break;
		}
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_LoadSoundBundleOk);
		GameObject gameObject = UnityEngine.Object.Instantiate(abr.asset) as GameObject;
		this.currentMusicPlayer = gameObject.GetComponent<MusicPlayer>();
		gameObject.transform.parent = base.transform;
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_InstantiateSoundOk);
		abr = null;
		yield break;
	}

	// Token: 0x040015C7 RID: 5575
	private Dictionary<int, SoundTrack> soundTracks = new Dictionary<int, SoundTrack>();

	// Token: 0x040015C8 RID: 5576
	private MusicPlayer currentMusicPlayer;

	// Token: 0x040015C9 RID: 5577
	private static SoundTracks instance;

	// Token: 0x040015CA RID: 5578
	private string previousSoundTrackName;
}
