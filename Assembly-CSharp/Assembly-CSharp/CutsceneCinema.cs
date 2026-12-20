using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AQ3D.DialogueSystem;
using CinemaDirector;
using UnityEngine;

// Token: 0x0200029A RID: 666
[ExecuteInEditMode]
[Serializable]
public class CutsceneCinema : MonoBehaviour
{
	// Token: 0x06001322 RID: 4898 RVA: 0x00070185 File Offset: 0x0006E385
	private void Awake()
	{
		CutsceneCinema.Map[this.CutsceneName] = this;
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x00070198 File Offset: 0x0006E398
	private void OnDestroy()
	{
		CutsceneCinema.Map.Remove(this.CutsceneName);
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x000701AB File Offset: 0x0006E3AB
	public static List<string> Names()
	{
		return (from n in CutsceneCinema.Map.Keys
		orderby n
		select n).ToList<string>();
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x000701E0 File Offset: 0x0006E3E0
	public static List<int> MapActorNpcIDs()
	{
		return (from p in (from c in CutsceneCinema.Map.Values
		where c != null && c.AllCharacters != null
		select c).SelectMany((CutsceneCinema c) => c.AllCharacters)
		where p != null && p.NPCID > 0
		select p.NPCID).Distinct<int>().ToList<int>();
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x00070291 File Offset: 0x0006E491
	public static CutsceneCinema FindByName(string name)
	{
		if (!string.IsNullOrEmpty(name) && CutsceneCinema.Map.ContainsKey(name))
		{
			return CutsceneCinema.Map[name];
		}
		return null;
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x000702B8 File Offset: 0x0006E4B8
	public void PrepForBundle()
	{
		foreach (GameObject gameObject in this.CamerasList)
		{
			gameObject.SetActive(false);
		}
		this.ActiveCutscene.gameObject.SetActive(false);
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x0007031C File Offset: 0x0006E51C
	public void SetActorsAndGroups()
	{
		this.CinemaGroups = new List<TrackGroupSet>();
		this.CamerasList = (from p in base.GetComponentsInChildren<Camera>(true)
		select p.gameObject).ToList<GameObject>();
		this.NPCData = new List<NPCMapSet>();
		this.AllCharacters = new List<DialogueCharacter>();
		TrackGroup[] trackGroups = this.ActiveCutscene.TrackGroups;
		int i = 0;
		while (i < trackGroups.Length)
		{
			TrackGroup trackGroup = trackGroups[i];
			int instanceID = trackGroup.gameObject.GetInstanceID();
			this.CinemaGroups.Add(new TrackGroupSet
			{
				id = instanceID,
				Group = trackGroup
			});
			if (trackGroup is MultiActorTrackGroup)
			{
				using (List<Transform>.Enumerator enumerator = ((MultiActorTrackGroup)trackGroup).Actors.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Transform transform = enumerator.Current;
						GameObject gameObject = transform.gameObject;
						this.SetGameObject(instanceID, gameObject, true);
					}
					goto IL_11B;
				}
				goto IL_E8;
			}
			goto IL_E8;
			IL_11B:
			i++;
			continue;
			IL_E8:
			if (!(trackGroup is ActorTrackGroup))
			{
				goto IL_11B;
			}
			GameObject gameObject2 = ((ActorTrackGroup)trackGroup).Actor.gameObject;
			if (gameObject2.GetComponent<CutsceneNPC>() != null)
			{
				this.SetGameObject(instanceID, gameObject2, false);
				goto IL_11B;
			}
			goto IL_11B;
		}
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x00070464 File Offset: 0x0006E664
	private void SetGameObject(int instanceid, GameObject go, bool ismulti = false)
	{
		if (go != null)
		{
			int localid = go.GetInstanceID();
			int num = -1;
			try
			{
				num = this.NPCData.FindIndex((NPCMapSet x) => x.instanceid == localid);
			}
			catch
			{
			}
			if (num > -1)
			{
				this.NPCData[num].Info.NPCID = go.GetComponent<CutsceneNPC>().NPCID;
				if (this.NPCData[num].Info.GroupNumbers == null)
				{
					this.NPCData[num].Info.GroupNumbers = new List<float>();
				}
				if (!this.NPCData[num].Info.GroupNumbers.Contains((float)instanceid))
				{
					this.NPCData[num].Info.GroupNumbers.Add((float)instanceid);
				}
				if (ismulti)
				{
					this.AllCharacters.Add(go.GetComponent<CutsceneNPC>().CreateCharacterData(this.CutsceneName, this.NPCData[num].Info.NPCID, localid, ismulti));
					return;
				}
			}
			else
			{
				NPCMap npcmap = new NPCMap();
				npcmap.NPCID = go.GetComponent<CutsceneNPC>().NPCID;
				npcmap.GroupNumbers = new List<float>();
				npcmap.GroupNumbers.Add((float)instanceid);
				this.NPCData.Add(new NPCMapSet
				{
					instanceid = localid,
					Info = npcmap
				});
				this.AllCharacters.Add(go.GetComponent<CutsceneNPC>().CreateCharacterData(this.CutsceneName, npcmap.NPCID, localid, ismulti));
			}
		}
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00070610 File Offset: 0x0006E810
	public void GetAllCharacters(string name, Action<List<DialogueCharacter>> charAction)
	{
		if (charAction != null && name == this.CutsceneName)
		{
			charAction(this.AllCharacters);
		}
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x00070630 File Offset: 0x0006E830
	public void PrepareCutscene()
	{
		if (this._TempCutscene != null)
		{
			UnityEngine.Object.Destroy(this._TempCutscene);
		}
		this._TempCutscene = UnityEngine.Object.Instantiate<GameObject>(this.ActiveCutscene.gameObject, this.ActiveCutscene.transform.position, this.ActiveCutscene.transform.rotation, this.ActiveCutscene.gameObject.transform.parent);
		this._warm = false;
		TrackGroup[] componentsInChildren = this._TempCutscene.GetComponentsInChildren<TrackGroup>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].GetAllowedTrackTypes();
		}
		TimelineTrack[] componentsInChildren2 = this._TempCutscene.GetComponentsInChildren<TimelineTrack>(true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].GetAllowedCutsceneItems();
		}
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x000706F0 File Offset: 0x0006E8F0
	public IEnumerator WarmUp(List<GameObject> characters)
	{
		if (this._TempCutscene == null)
		{
			this.PrepareCutscene();
		}
		if (characters != null)
		{
			foreach (GameObject gameObject in characters)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(true);
				}
			}
		}
		this.ApplyCameraSettings();
		Cutscene component = this._TempCutscene.GetComponent<Cutscene>();
		this._TempCutscene.SetActive(true);
		component.Optimize();
		component.EnterPreviewMode(0f);
		CinemaAudio[] componentsInChildren = this._TempCutscene.GetComponentsInChildren<CinemaAudio>(true);
		int j;
		for (j = 0; j < componentsInChildren.Length; j++)
		{
			AudioSource component2 = componentsInChildren[j].GetComponent<AudioSource>();
			if (component2 != null && component2.clip != null && component2.clip.loadType != AudioClipLoadType.Streaming && component2.clip.loadState != AudioDataLoadState.Loaded)
			{
				component2.clip.LoadAudioData();
			}
		}
		this._warm = true;
		for (int i = 0; i < 3; i = j + 1)
		{
			yield return null;
			j = i;
		}
		yield break;
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x00070706 File Offset: 0x0006E906
	public void SetCameraLayers(int option)
	{
		this.cameraLayersOverride = option;
		if (this._TempCutscene != null)
		{
			this.ApplyCameraSettings();
		}
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x00070724 File Offset: 0x0006E924
	private void ApplyCameraSettings()
	{
		int cullingMask = 0;
		try
		{
			cullingMask = Layers.GetCutsceneMask((this.cameraLayersOverride >= 0) ? this.cameraLayersOverride : this.CameraCullingOption);
		}
		catch
		{
			Debug.LogError("Layers class not there");
		}
		foreach (GameObject gameObject in this.CamerasList)
		{
			Camera component = gameObject.GetComponent<Camera>();
			component.cullingMask = cullingMask;
			component.farClipPlane = Game.Instance.CurrentCell.CameraFarPlane;
		}
		foreach (Camera camera in this._TempCutscene.GetComponentsInChildren<Camera>(true))
		{
			camera.cullingMask = cullingMask;
			camera.farClipPlane = Game.Instance.CurrentCell.CameraFarPlane;
		}
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x00070804 File Offset: 0x0006EA04
	public void PlayCutscene(bool holdAtEnd = false)
	{
		if (this._TempCutscene == null)
		{
			this.PrepareCutscene();
		}
		this.ApplyCameraSettings();
		Cutscene component = this._TempCutscene.GetComponent<Cutscene>();
		this._TempCutscene.SetActive(true);
		component.IsLooping = this.ActiveCutscene.IsLooping;
		component.HoldAtEnd = (holdAtEnd && !this.ActiveCutscene.IsLooping);
		component.CutsceneFinished -= this.ActiveCutscene_CutsceneFinished;
		component.CutsceneFinished += this.ActiveCutscene_CutsceneFinished;
		this.isplaying = true;
		if (!this._warm)
		{
			component.Optimize();
			component.EnterPreviewMode(0f);
		}
		this._warm = false;
		base.StartCoroutine(this.StartClock(component));
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x000708C7 File Offset: 0x0006EAC7
	private IEnumerator StartClock(Cutscene director)
	{
		int num;
		for (int i = 0; i < 2; i = num + 1)
		{
			yield return null;
			num = i;
		}
		if (this.isplaying && director != null)
		{
			director.Play();
		}
		yield break;
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x000708E0 File Offset: 0x0006EAE0
	public CS_DialogueMarker NextMarker()
	{
		if (!this.isplaying || this._TempCutscene == null)
		{
			return null;
		}
		Cutscene director = this._TempCutscene.GetComponent<Cutscene>();
		if (director == null || director.State != Cutscene.CutsceneState.Playing)
		{
			return null;
		}
		float now = director.RunningTime + 0.05f;
		return (from m in this._TempCutscene.GetComponentsInChildren<CS_DialogueMarker>(true)
		where m.Firetime > now && m.Firetime < director.Duration
		orderby m.Firetime
		select m).FirstOrDefault<CS_DialogueMarker>();
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x00070998 File Offset: 0x0006EB98
	public void SeekTo(float time)
	{
		if (!this.isplaying || this._TempCutscene == null)
		{
			return;
		}
		Cutscene component = this._TempCutscene.GetComponent<Cutscene>();
		if (component != null && component.State == Cutscene.CutsceneState.Playing)
		{
			component.SetRunningTime(time);
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06001333 RID: 4915 RVA: 0x000709E1 File Offset: 0x0006EBE1
	public float Duration
	{
		get
		{
			if (!(this.ActiveCutscene != null))
			{
				return 0f;
			}
			return this.ActiveCutscene.Duration;
		}
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x00070A04 File Offset: 0x0006EC04
	public void PreviewAt(float time)
	{
		if (this._TempCutscene == null)
		{
			this.PrepareCutscene();
		}
		Cutscene component = this._TempCutscene.GetComponent<Cutscene>();
		if (!this.isplaying)
		{
			this.ApplyCameraSettings();
			this._TempCutscene.SetActive(true);
			component.CutsceneFinished -= this.ActiveCutscene_CutsceneFinished;
			if (!this._warm)
			{
				component.Optimize();
				component.EnterPreviewMode(0f);
			}
			this._warm = false;
			this.isplaying = true;
		}
		component.SetRunningTime(Mathf.Clamp(time, 0f, component.Duration));
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x00070A9C File Offset: 0x0006EC9C
	private void ActiveCutscene_CutsceneFinished(object sender, CutsceneEventArgs e)
	{
		if (!this.ActiveCutscene.IsLooping || !this.isplaying)
		{
			this.Cleanup();
			this._TempCutscene.GetComponent<Cutscene>().CutsceneFinished -= this.ActiveCutscene_CutsceneFinished;
			this._TempCutscene.SetActive(false);
			this.isplaying = false;
			if (this.CinematicComplete != null)
			{
				this.CinematicComplete();
			}
		}
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x00070B08 File Offset: 0x0006ED08
	public void StopCutscene()
	{
		this.isplaying = false;
		this._warm = false;
		if (this._TempCutscene == null)
		{
			this.ActiveCutscene.Stop();
		}
		else
		{
			Cutscene component = this._TempCutscene.GetComponent<Cutscene>();
			component.CutsceneFinished -= this.ActiveCutscene_CutsceneFinished;
			component.IsLooping = false;
			component.HoldAtEnd = false;
			component.Stop();
			this._TempCutscene.SetActive(false);
		}
		this.Cleanup();
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x00070B80 File Offset: 0x0006ED80
	public void Cleanup()
	{
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x00070B82 File Offset: 0x0006ED82
	private IEnumerator SetCharacter(CharacterTrackGroup tr, GameObject go)
	{
		float timeSinceLevelLoad = Time.timeSinceLevelLoad;
		float timerend = timeSinceLevelLoad + 30f;
		if (go.GetComponent<Animator>() == null)
		{
			if (go.GetComponent<PlayerAssetController>() != null)
			{
				bool found = true;
				while (go.GetComponent<PlayerAssetController>().currentAsset == null)
				{
					if (Time.timeSinceLevelLoad >= timerend)
					{
						found = false;
						break;
					}
					yield return null;
				}
				if (found)
				{
					tr.Actor = go.GetComponent<PlayerAssetController>().currentAsset.transform;
				}
				else
				{
					tr.Actor = go.transform;
				}
			}
			else if (go.GetComponent<NPCAssetController>() != null)
			{
				bool found = true;
				while (go.GetComponent<NPCAssetController>().currentAsset == null)
				{
					if (Time.timeSinceLevelLoad >= timerend)
					{
						found = false;
						break;
					}
					yield return null;
				}
				if (found)
				{
					tr.Actor = go.GetComponent<NPCAssetController>().currentAsset.transform;
				}
				else
				{
					tr.Actor = go.transform;
				}
			}
			else if (go.GetComponent<AssetController>() != null)
			{
				bool found = true;
				while (go.GetComponent<AssetController>().currentAsset == null)
				{
					if (Time.timeSinceLevelLoad >= timerend)
					{
						found = false;
						break;
					}
					yield return null;
				}
				if (found)
				{
					tr.Actor = go.GetComponent<AssetController>().currentAsset.transform;
				}
				else
				{
					tr.Actor = go.transform;
				}
			}
		}
		yield break;
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x00070B98 File Offset: 0x0006ED98
	public void AddCharacterToGroup(DialogueCharacter dchar, GameObject go)
	{
		int num = this.NPCData.FindIndex((NPCMapSet x) => x.instanceid == (int)dchar.OffsetY);
		if (num > -1)
		{
			Transform transform = go.GetComponent<AssetController>().currentAsset.transform;
			using (List<float>.Enumerator enumerator = this.NPCData[num].Info.GroupNumbers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					float gnumber = enumerator.Current;
					int num2 = this.CinemaGroups.FindIndex((TrackGroupSet x) => x.id == (int)gnumber);
					if (num2 > -1)
					{
						TrackGroup group = this.CinemaGroups[num2].Group;
						if (group is ActorTrackGroup)
						{
							((ActorTrackGroup)group).Actor = transform;
						}
						else if (group is MultiActorTrackGroup)
						{
							MultiActorTrackGroup multiActorTrackGroup = (MultiActorTrackGroup)group;
							if (multiActorTrackGroup.Actors == null)
							{
								multiActorTrackGroup.Actors = new List<Transform>();
							}
							multiActorTrackGroup.Actors.RemoveAll((Transform a) => a == null);
							if (!multiActorTrackGroup.Actors.Contains(transform))
							{
								multiActorTrackGroup.Actors.Add(transform);
							}
						}
						else if (group is CharacterTrackGroup)
						{
							((CharacterTrackGroup)group).Actor = transform;
						}
					}
				}
			}
			this.SetAnimatorState(go.GetComponentInChildren<Animator>(), this.animationMaps, dchar.NPCID);
		}
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x00070D48 File Offset: 0x0006EF48
	private void SetAnimatorState(Animator animator, List<AnimationMap> animationMaps, int currentNPCID)
	{
		if (animator != null)
		{
			RuntimeAnimatorController runtimeAnimatorController = animator.runtimeAnimatorController;
			AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController();
			if (animator.runtimeAnimatorController.GetType() == typeof(AnimatorOverrideController))
			{
				animatorOverrideController = (UnityEngine.Object.Instantiate<RuntimeAnimatorController>(runtimeAnimatorController) as AnimatorOverrideController);
			}
			else
			{
				animatorOverrideController.runtimeAnimatorController = runtimeAnimatorController;
			}
			foreach (AnimationMap animationMap in animationMaps)
			{
				if (currentNPCID == animationMap.NPCID)
				{
					animatorOverrideController[animationMap.originalClipName] = animationMap.clip;
				}
			}
			animator.runtimeAnimatorController = animatorOverrideController;
		}
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x00070DFC File Offset: 0x0006EFFC
	private bool HasAnimatorState(Animator animator, string animState)
	{
		if (animator == null)
		{
			return false;
		}
		for (int i = 0; i < animator.layerCount; i++)
		{
			if (animator.HasState(i, Animator.StringToHash(animState)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000E03 RID: 3587
	public Cutscene ActiveCutscene;

	// Token: 0x04000E04 RID: 3588
	private GameObject _TempCutscene;

	// Token: 0x04000E05 RID: 3589
	private bool _warm;

	// Token: 0x04000E06 RID: 3590
	private const int WarmUpFrames = 3;

	// Token: 0x04000E07 RID: 3591
	private const int StartDelayFrames = 2;

	// Token: 0x04000E08 RID: 3592
	public string CutsceneName;

	// Token: 0x04000E09 RID: 3593
	public int CameraCullingOption;

	// Token: 0x04000E0A RID: 3594
	private int cameraLayersOverride = -1;

	// Token: 0x04000E0B RID: 3595
	public List<TrackGroupSet> CinemaGroups;

	// Token: 0x04000E0C RID: 3596
	public List<NPCMapSet> NPCData;

	// Token: 0x04000E0D RID: 3597
	public List<DialogueCharacter> AllCharacters;

	// Token: 0x04000E0E RID: 3598
	public List<GameObject> CamerasList;

	// Token: 0x04000E0F RID: 3599
	private bool isplaying;

	// Token: 0x04000E10 RID: 3600
	public Action CinematicComplete;

	// Token: 0x04000E11 RID: 3601
	private static Dictionary<string, CutsceneCinema> Map = new Dictionary<string, CutsceneCinema>();

	// Token: 0x04000E12 RID: 3602
	public List<AnimationMap> animationMaps = new List<AnimationMap>();
}
