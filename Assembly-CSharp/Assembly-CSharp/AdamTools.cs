using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Token: 0x02000009 RID: 9
public class AdamTools : MonoBehaviour
{
	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600001A RID: 26 RVA: 0x00002457 File Offset: 0x00000657
	private static Entity SelectedEntity
	{
		get
		{
			return Entities.Instance.me.Target;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600001B RID: 27 RVA: 0x00002468 File Offset: 0x00000668
	private AdamTools.FlyCamSettings currentFlyCamSettings
	{
		get
		{
			return this.flyCamSettings[this.flyCamSettingsIndex];
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002478 File Offset: 0x00000678
	public static void GetEntityAnimationNames()
	{
		if (AdamTools.SelectedEntity == null)
		{
			Chat.Notify("No Entity Selected", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		string text = "";
		Animator assetAnimator = AdamTools.SelectedEntity.entitycontroller.AssetAnimator;
		RuntimeAnimatorController runtimeAnimatorController = assetAnimator.runtimeAnimatorController;
		if (!assetAnimator.gameObject.GetComponent<AnimationOverrides>())
		{
			List<AnimationClip> list = new List<AnimationClip>();
			foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
			{
				if (!list.Contains(animationClip))
				{
					list.Add(animationClip);
					if (!AdamTools.stringClip.ContainsKey(AdamTools.SelectedEntity.name + animationClip.name.ToLower()))
					{
						AdamTools.stringClip.Add(AdamTools.SelectedEntity.name + animationClip.name.ToLower(), animationClip);
					}
				}
				text = string.Concat(new string[]
				{
					text,
					"Name: ",
					animationClip.name,
					" FrameCount: ",
					(animationClip.length * animationClip.frameRate).ToString(),
					"\n"
				});
			}
			assetAnimator.gameObject.AddComponent<AnimationOverrides>().Animations = list.ToArray();
		}
		else
		{
			foreach (AnimationClip animationClip2 in assetAnimator.gameObject.GetComponent<AnimationOverrides>().Animations)
			{
				text = string.Concat(new string[]
				{
					text,
					"Name: ",
					animationClip2.name,
					" FrameCount: ",
					(animationClip2.length * animationClip2.frameRate).ToString(),
					"\n"
				});
			}
		}
		Chat.Notify(text, "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002648 File Offset: 0x00000848
	public static void GetMyAnimationNames()
	{
		if (Entities.Instance.me == null)
		{
			Chat.Notify("You don't exist somehow !?!?!?", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		string text = "";
		Animator assetAnimator = Entities.Instance.me.entitycontroller.AssetAnimator;
		RuntimeAnimatorController runtimeAnimatorController = assetAnimator.runtimeAnimatorController;
		if (!assetAnimator.gameObject.GetComponent<AnimationOverrides>())
		{
			List<AnimationClip> list = new List<AnimationClip>();
			foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
			{
				if (!list.Contains(animationClip))
				{
					list.Add(animationClip);
					if (!AdamTools.stringClip.ContainsKey("Player" + animationClip.name.ToLower()))
					{
						AdamTools.stringClip.Add("Player" + animationClip.name.ToLower(), animationClip);
					}
				}
				text = string.Concat(new string[]
				{
					text,
					"Name: ",
					animationClip.name,
					" FrameCount: ",
					(animationClip.length * animationClip.frameRate).ToString(),
					"\n"
				});
			}
			assetAnimator.gameObject.AddComponent<AnimationOverrides>().Animations = list.ToArray();
		}
		else
		{
			foreach (AnimationClip animationClip2 in assetAnimator.gameObject.GetComponent<AnimationOverrides>().Animations)
			{
				text = string.Concat(new string[]
				{
					text,
					"Name: ",
					animationClip2.name,
					" FrameCount: ",
					(animationClip2.length * animationClip2.frameRate).ToString(),
					"\n"
				});
			}
		}
		Chat.Notify(text, "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002818 File Offset: 0x00000A18
	public static void SetMyAnimation(string animationName, float time, float speed)
	{
		if (Entities.Instance.me == null)
		{
			Chat.Notify("You don't exist somehow !?!?!?", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Animator assetAnimator = Entities.Instance.me.entitycontroller.AssetAnimator;
		if (!assetAnimator.gameObject.GetComponent<AnimationOverrides>())
		{
			RuntimeAnimatorController runtimeAnimatorController = assetAnimator.runtimeAnimatorController;
			List<AnimationClip> list = new List<AnimationClip>();
			foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
			{
				if (!list.Contains(animationClip))
				{
					list.Add(animationClip);
					if (!AdamTools.stringClip.ContainsKey("Player" + animationClip.name.ToLower()))
					{
						AdamTools.stringClip.Add("Player" + animationClip.name.ToLower(), animationClip);
					}
				}
			}
			assetAnimator.gameObject.AddComponent<AnimationOverrides>().Animations = list.ToArray();
		}
		if (!AdamTools.stringClip.ContainsKey("Player" + animationName.ToLower()))
		{
			Chat.Notify("Can't find animation named " + animationName + " in Player", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (assetAnimator.runtimeAnimatorController != (AnimatorOverrideController)Resources.Load("AdamToolsOverride"))
		{
			AdamTools.playerruntimeAnimatorController = assetAnimator.runtimeAnimatorController;
			assetAnimator.runtimeAnimatorController = UnityEngine.Object.Instantiate<AnimatorOverrideController>((AnimatorOverrideController)Resources.Load("AdamToolsOverride"));
		}
		AnimatorOverrideController animatorOverrideController = assetAnimator.runtimeAnimatorController as AnimatorOverrideController;
		AnimationClip animationClip2 = AdamTools.stringClip["Player" + animationName.ToLower()];
		animatorOverrideController["AdamToolsMainState"] = animationClip2;
		float normalizedTime;
		if (time > animationClip2.length * animationClip2.frameRate)
		{
			normalizedTime = 1f;
		}
		else
		{
			normalizedTime = 1f / (animationClip2.length * animationClip2.frameRate) * time;
		}
		assetAnimator.Play("AdamToolsMainState", 0, normalizedTime);
		assetAnimator.speed = speed;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x000029F4 File Offset: 0x00000BF4
	public void CheatsOn()
	{
		this.isCheatsEnabled = !this.isCheatsEnabled;
		this.ToggleNamePlates(!this.isCheatsEnabled);
		this.Log(this.isCheatsEnabled ? "Cheats enabled." : "Cheats disabled.");
		if (this.isCheatsEnabled)
		{
			Chat.Notify("Y - Resubmit chat command\nC - Toggle character\nMouse Button 4/F2 - Take screenshot\nControl + Mouse Button 4/F2 - Take multiple hires screenshot\nG - Toggle green screen\nH - Cycle through camera transforms\nJ - Toggle name plate\nV - Toggle animators\nF - Toggle between look and player camera\nN - Toggle GUI\n/getanimationnames\n/setanimation <animationName> <time> <speed>\n/setentityface <eye x> <eye y> <mouth x> <mouth y>\n/getmyanimationnames\n/setmyanimation <animationName> <time> <speed>\n/resetmyanimations use this to reenable your characters animations\n/setmyface <eye x> <eye y> <mouth x> <mouth y>\n/movetome\n/greenscreendistance <distance>\n", "[ffffff]", Chat.FilterType.Notification);
		}
		bool flag = this.isCheatsEnabled;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002A58 File Offset: 0x00000C58
	public static void ResetMyController()
	{
		Animator assetAnimator = Entities.Instance.me.entitycontroller.AssetAnimator;
		assetAnimator.runtimeAnimatorController = AdamTools.playerruntimeAnimatorController;
		assetAnimator.speed = 1f;
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002A84 File Offset: 0x00000C84
	public static void SetAllEntityAnimations(string animationName, float time, float speed)
	{
		AdamTools.SetMyAnimation(animationName, time, speed);
		foreach (NPC npc in Entities.Instance.GetActiveNPCs())
		{
			Animator assetAnimator = npc.entitycontroller.AssetAnimator;
			if (!assetAnimator.gameObject.GetComponent<AnimationOverrides>())
			{
				RuntimeAnimatorController runtimeAnimatorController = assetAnimator.runtimeAnimatorController;
				List<AnimationClip> list = new List<AnimationClip>();
				foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
				{
					if (!list.Contains(animationClip))
					{
						list.Add(animationClip);
						if (!AdamTools.stringClip.ContainsKey(npc.name + animationClip.name.ToLower()))
						{
							AdamTools.stringClip.Add(npc.name + animationClip.name.ToLower(), animationClip);
						}
					}
				}
				assetAnimator.gameObject.AddComponent<AnimationOverrides>().Animations = list.ToArray();
			}
			if (!AdamTools.stringClip.ContainsKey(npc.name + animationName.ToLower()))
			{
				Chat.Notify("Can't find animation named " + animationName + " in " + npc.name, "[FFB71C]", Chat.FilterType.Notification);
				break;
			}
			if (assetAnimator.runtimeAnimatorController != (AnimatorOverrideController)Resources.Load("AdamToolsOverride"))
			{
				assetAnimator.runtimeAnimatorController = UnityEngine.Object.Instantiate<AnimatorOverrideController>((AnimatorOverrideController)Resources.Load("AdamToolsOverride"));
			}
			AnimatorOverrideController animatorOverrideController = assetAnimator.runtimeAnimatorController as AnimatorOverrideController;
			AnimationClip animationClip2 = AdamTools.stringClip[npc.name + animationName.ToLower()];
			animatorOverrideController["AdamToolsMainState"] = animationClip2;
			float normalizedTime;
			if (time > animationClip2.length * animationClip2.frameRate)
			{
				normalizedTime = 1f;
			}
			else
			{
				normalizedTime = 1f / (animationClip2.length * animationClip2.frameRate) * time;
			}
			assetAnimator.Play("AdamToolsMainState", 0, normalizedTime);
			assetAnimator.speed = speed;
		}
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002CA0 File Offset: 0x00000EA0
	public static void SetEntityAnimation(string animationName, float time, float speed)
	{
		if (AdamTools.SelectedEntity == null)
		{
			Chat.Notify("No Entity Selected", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Animator assetAnimator = AdamTools.SelectedEntity.entitycontroller.AssetAnimator;
		if (!assetAnimator.gameObject.GetComponent<AnimationOverrides>())
		{
			RuntimeAnimatorController runtimeAnimatorController = assetAnimator.runtimeAnimatorController;
			List<AnimationClip> list = new List<AnimationClip>();
			foreach (AnimationClip animationClip in runtimeAnimatorController.animationClips)
			{
				if (!list.Contains(animationClip))
				{
					list.Add(animationClip);
					if (!AdamTools.stringClip.ContainsKey(AdamTools.SelectedEntity.name + animationClip.name.ToLower()))
					{
						AdamTools.stringClip.Add(AdamTools.SelectedEntity.name + animationClip.name.ToLower(), animationClip);
					}
				}
			}
			assetAnimator.gameObject.AddComponent<AnimationOverrides>().Animations = list.ToArray();
		}
		if (!AdamTools.stringClip.ContainsKey(AdamTools.SelectedEntity.name + animationName.ToLower()))
		{
			Chat.Notify("Can't find animation named " + animationName + " in " + AdamTools.SelectedEntity.name, "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (assetAnimator.runtimeAnimatorController != (AnimatorOverrideController)Resources.Load("AdamToolsOverride"))
		{
			assetAnimator.runtimeAnimatorController = UnityEngine.Object.Instantiate<AnimatorOverrideController>((AnimatorOverrideController)Resources.Load("AdamToolsOverride"));
		}
		AnimatorOverrideController animatorOverrideController = assetAnimator.runtimeAnimatorController as AnimatorOverrideController;
		AnimationClip animationClip2 = AdamTools.stringClip[AdamTools.SelectedEntity.name + animationName.ToLower()];
		animatorOverrideController["AdamToolsMainState"] = animationClip2;
		float normalizedTime;
		if (time > animationClip2.length * animationClip2.frameRate)
		{
			normalizedTime = 1f;
		}
		else
		{
			normalizedTime = 1f / (animationClip2.length * animationClip2.frameRate) * time;
		}
		assetAnimator.Play("AdamToolsMainState", 0, normalizedTime);
		assetAnimator.speed = speed;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002E84 File Offset: 0x00001084
	public static void SetEntityFace(Vector4 faceOffset)
	{
		if (AdamTools.SelectedEntity == null)
		{
			Chat.Notify("No Entity Selected", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (AdamTools.SelectedEntity.assetController.GetType() == typeof(PlayerAssetController))
		{
			PlayerAssetController playerAssetController = AdamTools.SelectedEntity.assetController as PlayerAssetController;
			playerAssetController.StopBlink();
			playerAssetController.DisableFaceAnimationCurveInfluence();
			playerAssetController.SetFaceOffset(faceOffset);
			return;
		}
		foreach (Renderer renderer in AdamTools.SelectedEntity.assetController.GetComponentsInChildren<Renderer>())
		{
			if (renderer.material && renderer.material.HasProperty("_FaceOffset"))
			{
				renderer.material.SetVector("_FaceOffset", faceOffset);
			}
		}
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00002F3D File Offset: 0x0000113D
	public static void SetMyFace(Vector4 faceOffset)
	{
		PlayerAssetController playerAssetController = Entities.Instance.me.assetController as PlayerAssetController;
		playerAssetController.StopBlink();
		playerAssetController.DisableFaceAnimationCurveInfluence();
		playerAssetController.SetFaceOffset(faceOffset);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002F68 File Offset: 0x00001168
	public static void MoveEntity()
	{
		if (AdamTools.SelectedEntity == null)
		{
			Chat.Notify("No Entity Selected", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Vector3 position = Entities.Instance.me.position;
		float y = Entities.Instance.me.rotation.eulerAngles.y;
		AdamTools.SelectedEntity.Teleport(position.x, position.y, position.z, y);
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002FD4 File Offset: 0x000011D4
	public static void CreateDialogueBg(string imageType)
	{
		if (!Directory.Exists("C:/Screenshots"))
		{
			Directory.CreateDirectory("C:/Screenshots");
		}
		if (Camera.main.GetComponent<GetCubeMap>() == null)
		{
			Camera.main.gameObject.AddComponent<GetCubeMap>();
			AdamTools.myGetCubeMap = Camera.main.gameObject.GetComponent<GetCubeMap>();
		}
		AdamTools.myGetCubeMap.Location = "C:/Screenshots/";
		AdamTools.myGetCubeMap.Name = "DBG_" + Game.Instance.AreaData.displayName.Replace(" ", "") + "_" + DateTime.UtcNow.ToString("HHmm");
		AdamTools.myGetCubeMap.CreateDialogueCube(imageType);
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00003094 File Offset: 0x00001294
	public static void GreenScreenDistance(float value)
	{
		Color32 c = (value == 0f) ? new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0) : new Color32(31, byte.MaxValue, 46, byte.MaxValue);
		if (value == 0f)
		{
			value = 2500f;
		}
		GameObject.Find("Main Camera").GetComponent<Camera>().backgroundColor = c;
		GameObject.Find("Main Camera").GetComponent<Camera>().farClipPlane = value;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00003112 File Offset: 0x00001312
	public static bool HasAccess()
	{
		return Session.MyPlayerData != null && (Session.MyPlayerData.AccessLevel >= 100 || Session.MyPlayerData.CheckBitFlag("iu1", 52));
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000313E File Offset: 0x0000133E
	public void Awake()
	{
		this.Reset();
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00003148 File Offset: 0x00001348
	private void Reset()
	{
		this.dataPrefab = UnityEngine.Object.FindObjectOfType<DataPrefab>();
		this.currentCameraPositionIndex = -1;
		this.isGreenScreenOn = false;
		this.areAnimatorsOn = true;
		this.isCheatsEnabled = false;
		this.isFlyCamOn = false;
		this.gui = null;
		this.namePlate = null;
		this.meshRenderers.Clear();
		this.animators.Clear();
		this.flyCamSettingsIndex = 2;
		if (this.dataPrefab == null)
		{
			return;
		}
		this.mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
		this.layerMask = this.mainCamera.cullingMask;
		if (this.mainCamera == null)
		{
			return;
		}
		if (this.mainCamera.GetComponent<FlyCam>() == null)
		{
			return;
		}
		this.cameraParent = this.mainCamera.transform.parent;
		this.mainCamera.GetComponent<FlyCam>().mainSpeed = this.currentFlyCamSettings.MainSpeed;
		this.mainCamera.GetComponent<FlyCam>().shiftAdd = this.currentFlyCamSettings.ShiftAdd;
		this.mainCamera.GetComponent<FlyCam>().maxShift = this.currentFlyCamSettings.MaxShift;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00003274 File Offset: 0x00001474
	private void LateUpdate()
	{
		if (UICamera.inputHasFocus)
		{
			return;
		}
		if (this.dataPrefab == null)
		{
			this.Reset();
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F1))
		{
			this.isCheatsEnabled = !this.isCheatsEnabled;
			this.ToggleNamePlates(!this.isCheatsEnabled);
			this.Log(this.isCheatsEnabled ? "Cheats enabled." : "Cheats disabled.");
			if (this.isCheatsEnabled)
			{
				Chat.Notify("Y - Resubmit chat command\nC - Toggle character\nMouse Button 4/F2 - Take screenshot\nControl + Mouse Button 4/F2 - Take multiple hires screenshot\nG - Toggle green screen\nH - Cycle through camera transforms\nJ - Toggle name plate\nV - Toggle animators\nF - Toggle between look and player camera\nN - Toggle GUI\n/getanimationnames\n/setanimation <animationName> <time> <speed>\n/setentityface <eye x> <eye y> <mouth x> <mouth y>\n/getmyanimationnames\n/setmyanimation <animationName> <time> <speed>\n/resetmyanimations use this to reenable your characters animations\n/setmyface <eye x> <eye y> <mouth x> <mouth y>\n/movetome\n/greenscreendistance <distance>\n", "[ffffff]", Chat.FilterType.Notification);
			}
		}
		if (!this.isCheatsEnabled)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Y))
		{
			Chat.Instance.ResubmitLastCommand();
		}
		if (Input.GetKeyDown(KeyCode.C))
		{
			if (this.charRenderToggleState == 0 || this.charRenderToggleState == 1)
			{
				foreach (Renderer renderer in Entities.Instance.me.wrapper.GetComponentsInChildren<Renderer>(true))
				{
					renderer.enabled = !renderer.enabled;
				}
			}
			if (this.charRenderToggleState == 1 || this.charRenderToggleState == 2)
			{
				Renderer component = Entities.Instance.me.wrapper.transform.Find("charGO/Model").GetComponent<Renderer>();
				component.enabled = !component.enabled;
				Entities.Instance.me.wrapper.GetComponent<PlayerAssetController>().ToggleGloves(component.enabled);
			}
			this.charRenderToggleState = (this.charRenderToggleState + 1) % 3;
		}
		if (Input.GetKeyDown(KeyCode.F2) || Input.GetKeyDown(KeyCode.Mouse4))
		{
			UIRoot component2 = UnityEngine.Object.FindObjectOfType<NamePlates>().GetComponent<UIRoot>();
			component2.maximumHeight = 5000;
			component2.adjustByDPI = true;
			bool allowDynamicResolution = this.mainCamera.allowDynamicResolution;
			bool allowMSAA = this.mainCamera.allowMSAA;
			int width = Screen.width;
			int height = Screen.height;
			float num = 2160f / (float)height;
			int num2 = Mathf.RoundToInt((float)width * num);
			int num3 = 2160;
			if (!Directory.Exists("C:/Screenshots"))
			{
				Directory.CreateDirectory("C:/Screenshots");
			}
			if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftMeta) && !Input.GetKey(KeyCode.LeftShift))
			{
				Camera camera = new GameObject("HiResCamera").AddComponent<Camera>();
				camera.transform.parent = this.mainCamera.transform;
				camera.transform.localPosition = Vector3.zero;
				camera.transform.localRotation = Quaternion.identity;
				camera.fieldOfView = this.mainCamera.fieldOfView;
				camera.cullingMask = this.mainCamera.cullingMask;
				camera.farClipPlane = this.mainCamera.farClipPlane;
				camera.backgroundColor = this.mainCamera.backgroundColor;
				camera.allowMSAA = true;
				camera.allowDynamicResolution = true;
				RenderTexture renderTexture = new RenderTexture(num2, num3, 32);
				renderTexture.antiAliasing = 8;
				renderTexture.anisoLevel = 16;
				camera.targetTexture = renderTexture;
				Texture2D texture2D = new Texture2D(num2, num3, TextureFormat.RGB24, false);
				camera.Render();
				RenderTexture.active = renderTexture;
				texture2D.ReadPixels(new Rect(0f, 0f, (float)num2, (float)num3), 0, 0);
				camera.targetTexture = null;
				RenderTexture.active = null;
				UnityEngine.Object.Destroy(renderTexture);
				byte[] bytes = texture2D.EncodeToPNG();
				string text = string.Format("C:/Screenshots/HiResMainCamera_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), num2, num3);
				File.WriteAllBytes(text, bytes);
				this.Log("Hires Screenshot saved: " + text);
				UnityEngine.Object.Destroy(camera.gameObject);
			}
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.LeftMeta))
			{
				Camera camera2 = new GameObject("HiResCamera").AddComponent<Camera>();
				camera2.transform.parent = this.mainCamera.transform;
				camera2.transform.localPosition = Vector3.zero;
				camera2.transform.localRotation = Quaternion.identity;
				camera2.fieldOfView = this.mainCamera.fieldOfView;
				camera2.cullingMask = this.mainCamera.cullingMask;
				camera2.farClipPlane = this.mainCamera.farClipPlane;
				camera2.backgroundColor = this.mainCamera.backgroundColor;
				camera2.allowMSAA = true;
				camera2.allowDynamicResolution = true;
				RenderTexture renderTexture2 = new RenderTexture(num2, num3, 32);
				camera2.targetTexture = renderTexture2;
				Texture2D texture2D2 = new Texture2D(num2, num3, TextureFormat.RGB24, false);
				camera2.Render();
				RenderTexture.active = renderTexture2;
				texture2D2.ReadPixels(new Rect(0f, 0f, (float)num2, (float)num3), 0, 0);
				camera2.targetTexture = null;
				RenderTexture.active = null;
				UnityEngine.Object.Destroy(renderTexture2);
				byte[] bytes2 = texture2D2.EncodeToPNG();
				string text2 = string.Format("C:/Screenshots/HiResMainCamera_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), num2, num3);
				File.WriteAllBytes(text2, bytes2);
				this.Log("Hires Screenshot saved: " + text2);
				this.mainCamera.allowDynamicResolution = true;
				this.mainCamera.allowMSAA = true;
				text2 = string.Format("C:/Screenshots/Screenshot_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), width, height);
				ScreenCapture.CaptureScreenshot(text2, 1);
				this.mainCamera.allowDynamicResolution = allowDynamicResolution;
				this.mainCamera.allowMSAA = allowMSAA;
				this.Log("Multiple Screenshots saved: " + text2);
				Camera component3 = GameObject.Find("UICamera").GetComponent<Camera>();
				renderTexture2 = new RenderTexture(num2, num3, 32);
				component3.targetTexture = renderTexture2;
				Texture2D texture2D3 = new Texture2D(num2, num3);
				component3.Render();
				RenderTexture.active = renderTexture2;
				texture2D3.ReadPixels(new Rect(0f, 0f, (float)num2, (float)num3), 0, 0);
				component3.targetTexture = null;
				RenderTexture.active = null;
				UnityEngine.Object.Destroy(renderTexture2);
				byte[] bytes3 = texture2D3.EncodeToPNG();
				text2 = string.Format("C:/Screenshots/HiResUICamera_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), num2, num3);
				File.WriteAllBytes(text2, bytes3);
				this.Log("Multiple Screenshots saved: " + text2);
				Camera camera3 = new GameObject("AlphaCam").AddComponent<Camera>();
				camera3.transform.parent = this.mainCamera.transform;
				camera3.transform.localPosition = Vector3.zero;
				camera3.transform.localRotation = Quaternion.identity;
				camera3.fieldOfView = this.mainCamera.fieldOfView;
				camera3.cullingMask = LayerMask.GetMask(new string[]
				{
					LayerMask.LayerToName(Layers.PLAYER_ME),
					LayerMask.LayerToName(Layers.OTHER_PLAYERS),
					LayerMask.LayerToName(Layers.NPCS)
				});
				camera3.backgroundColor = new Color(0f, 0f, 0f, 0f);
				camera3.allowMSAA = true;
				camera3.allowDynamicResolution = true;
				renderTexture2 = new RenderTexture(num2, num3, 32);
				camera3.targetTexture = renderTexture2;
				Texture2D texture2D4 = new Texture2D(num2, num3);
				camera3.Render();
				RenderTexture.active = renderTexture2;
				texture2D4.ReadPixels(new Rect(0f, 0f, (float)num2, (float)num3), 0, 0);
				camera3.targetTexture = null;
				RenderTexture.active = null;
				UnityEngine.Object.Destroy(renderTexture2);
				byte[] bytes4 = texture2D4.EncodeToPNG();
				text2 = string.Format("C:/Screenshots/TransparentCharacters_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), num2, num3);
				File.WriteAllBytes(text2, bytes4);
				UnityEngine.Object.Destroy(camera3.gameObject);
				UnityEngine.Object.Destroy(camera2.gameObject);
				this.mainCamera.allowDynamicResolution = allowDynamicResolution;
				this.mainCamera.allowMSAA = allowMSAA;
				this.Log("Multiple Screenshots saved: " + text2);
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				AdamTools.TakeTransparentScreenshot();
			}
		}
		if (Input.GetKeyDown(KeyCode.G))
		{
			this.isGreenScreenOn = !this.isGreenScreenOn;
			this.Log(this.isGreenScreenOn ? "Green Screen enabled." : "Green Screen disabled.");
			if (this.isGreenScreenOn)
			{
				this.mainCamera.backgroundColor = new Color32(31, byte.MaxValue, 46, byte.MaxValue);
				this.mainCamera.cullingMask = LayerMask.GetMask(new string[]
				{
					LayerMask.LayerToName(Layers.PLAYER_ME),
					LayerMask.LayerToName(Layers.OTHER_PLAYERS),
					LayerMask.LayerToName(Layers.NPCS)
				});
			}
			else
			{
				this.mainCamera.cullingMask = this.layerMask;
			}
		}
		if (Input.GetKeyDown(KeyCode.H))
		{
			this.currentCameraPositionIndex = (this.currentCameraPositionIndex + 1) % this.cameraPositions.Length;
			Transform transform = this.mainCamera.transform;
			transform.localPosition = this.cameraPositions[this.currentCameraPositionIndex];
			transform.localRotation = new Quaternion
			{
				eulerAngles = this.cameraRotations[this.currentCameraPositionIndex]
			};
		}
		if (Input.GetKeyDown(KeyCode.J))
		{
			this.namePlatesActive = !this.namePlatesActive;
			this.ToggleNamePlates(this.namePlatesActive);
		}
		if (Input.GetKeyDown(KeyCode.V))
		{
			this.areAnimatorsOn = !this.areAnimatorsOn;
			if (this.animators.Count == 0)
			{
				this.animators = UnityEngine.Object.FindObjectsOfType<Animator>().ToList<Animator>();
			}
			foreach (Animator animator in this.animators)
			{
				if (animator != null)
				{
					animator.enabled = this.areAnimatorsOn;
				}
			}
			this.Log(this.areAnimatorsOn ? "Animators enabled." : "Animators disabled.");
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			if (this.isFlyCamOn)
			{
				this.mainCamera.transform.parent = this.cameraParent;
				Entities.Instance.me.IsMovementDisabled = false;
				this.mainCamera.GetComponentInParent<CameraController>().enabled = true;
				this.mainCamera.GetComponent<FlyCam>().enabled = false;
				this.currentCameraPositionIndex = 0;
				this.mainCamera.transform.localPosition = Vector3.zero;
				this.mainCamera.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			}
			else
			{
				Entities.Instance.me.IsMovementDisabled = true;
				this.mainCamera.GetComponentInParent<CameraController>().enabled = false;
				this.mainCamera.GetComponent<FlyCam>().enabled = true;
				this.mainCamera.transform.parent = null;
			}
			this.isFlyCamOn = !this.isFlyCamOn;
			this.Log(this.isFlyCamOn ? "Flycam enabled." : "Flycam disabled.");
		}
		if (this.isFlyCamOn)
		{
			bool flag = false;
			if (Input.GetKeyDown(KeyCode.Equals))
			{
				flag = true;
				this.flyCamSettingsIndex++;
			}
			if (Input.GetKeyDown(KeyCode.Minus))
			{
				flag = true;
				this.flyCamSettingsIndex--;
			}
			if (flag)
			{
				this.flyCamSettingsIndex = Mathf.Clamp(this.flyCamSettingsIndex, 0, this.flyCamSettings.Length - 1);
				this.mainCamera.GetComponentInParent<FlyCam>().mainSpeed = this.currentFlyCamSettings.MainSpeed;
				this.mainCamera.GetComponentInParent<FlyCam>().shiftAdd = this.currentFlyCamSettings.ShiftAdd;
				this.mainCamera.GetComponentInParent<FlyCam>().maxShift = this.currentFlyCamSettings.MaxShift;
				this.Log("Flycam speed changed to: " + this.currentFlyCamSettings.Name);
			}
		}
		if (Input.GetKeyDown(KeyCode.N))
		{
			if (this.gui == null)
			{
				this.gui = GameObject.Find("UI Root (2D) - Game");
			}
			this.gui.SetActive(!this.gui.activeSelf);
			this.Log(this.gui.activeSelf ? "GUI enabled." : "GUI disabled.");
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00003E9C File Offset: 0x0000209C
	private void ToggleNamePlates(bool active)
	{
		if (this.namePlate == null)
		{
			this.namePlate = UnityEngine.Object.FindObjectOfType<NamePlates>().GetComponent<UIPanel>();
		}
		this.namePlate.alpha = (float)(active ? 1 : 0);
		NPCIATrigger[] array = UnityEngine.Object.FindObjectsOfType<NPCIATrigger>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GetComponent<Renderer>().enabled = (this.namePlate.alpha != 0f);
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00003F14 File Offset: 0x00002114
	public static void TakeTransparentScreenshot()
	{
		Camera component = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
		UIRoot component2 = UnityEngine.Object.FindObjectOfType<NamePlates>().GetComponent<UIRoot>();
		component2.maximumHeight = 5000;
		component2.adjustByDPI = true;
		bool allowDynamicResolution = component.allowDynamicResolution;
		bool allowMSAA = component.allowMSAA;
		float width = (float)Screen.width;
		int height = Screen.height;
		float num = 2160f / (float)height;
		int num2 = Mathf.RoundToInt(width * num);
		int num3 = 2160;
		if (!Directory.Exists("C:/Screenshots"))
		{
			Directory.CreateDirectory("C:/Screenshots");
		}
		Camera camera = UnityEngine.Object.Instantiate<Camera>(component);
		camera.name = "AlphaCam";
		camera.transform.parent = component.transform.parent;
		camera.transform.position = component.transform.position;
		camera.transform.rotation = component.transform.rotation;
		camera.allowMSAA = true;
		camera.allowDynamicResolution = true;
		camera.cullingMask = LayerMask.GetMask(new string[]
		{
			LayerMask.LayerToName(Layers.PLAYER_ME),
			LayerMask.LayerToName(Layers.OTHER_PLAYERS),
			LayerMask.LayerToName(Layers.NPCS),
			LayerMask.LayerToName(Layers.SNOW)
		});
		RenderTexture targetTexture = camera.targetTexture;
		CameraClearFlags clearFlags = camera.clearFlags;
		RenderTexture active = RenderTexture.active;
		Texture2D texture2D = new Texture2D(num2, num3, TextureFormat.ARGB32, false);
		Texture2D texture2D2 = new Texture2D(num2, num3, TextureFormat.ARGB32, false);
		Texture2D texture2D3 = new Texture2D(num2, num3, TextureFormat.ARGB32, false);
		RenderTexture temporary = RenderTexture.GetTemporary(num2, num3, 24, RenderTextureFormat.ARGB32);
		Rect source = new Rect(0f, 0f, (float)num2, (float)num3);
		RenderTexture.active = temporary;
		camera.targetTexture = temporary;
		camera.clearFlags = CameraClearFlags.Color;
		camera.backgroundColor = Color.black;
		camera.Render();
		texture2D2.ReadPixels(source, 0, 0);
		texture2D2.Apply();
		camera.backgroundColor = Color.white;
		camera.Render();
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		for (int i = 0; i < texture2D3.height; i++)
		{
			for (int j = 0; j < texture2D3.width; j++)
			{
				float num4 = texture2D.GetPixel(j, i).r - texture2D2.GetPixel(j, i).r;
				num4 = 1f - num4;
				Color color;
				if (num4 == 0f)
				{
					color = Color.clear;
				}
				else
				{
					color = texture2D2.GetPixel(j, i) / num4;
				}
				color.a = num4;
				texture2D3.SetPixel(j, i, color);
			}
		}
		byte[] bytes = texture2D3.EncodeToPNG();
		string text = string.Format("C:/Screenshots/TransparentCharacters_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), num2, num3);
		File.WriteAllBytes(text, bytes);
		camera.clearFlags = clearFlags;
		camera.targetTexture = targetTexture;
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		UnityEngine.Object.Destroy(texture2D2);
		UnityEngine.Object.Destroy(texture2D);
		UnityEngine.Object.Destroy(texture2D3);
		UnityEngine.Object.Destroy(camera.gameObject);
		Camera.main.allowDynamicResolution = allowDynamicResolution;
		Camera.main.allowMSAA = allowMSAA;
		Chat.Notify("Saved Transparent Image: " + text, "[ffffff]", Chat.FilterType.Notification);
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00004256 File Offset: 0x00002456
	private void Log(string message)
	{
		Debug.LogError(message);
	}

	// Token: 0x0400000A RID: 10
	private const bool log = true;

	// Token: 0x0400000B RID: 11
	public const string helpText = "Y - Resubmit chat command\nC - Toggle character\nMouse Button 4/F2 - Take screenshot\nControl + Mouse Button 4/F2 - Take multiple hires screenshot\nG - Toggle green screen\nH - Cycle through camera transforms\nJ - Toggle name plate\nV - Toggle animators\nF - Toggle between look and player camera\nN - Toggle GUI\n/getanimationnames\n/setanimation <animationName> <time> <speed>\n/setentityface <eye x> <eye y> <mouth x> <mouth y>\n/getmyanimationnames\n/setmyanimation <animationName> <time> <speed>\n/resetmyanimations use this to reenable your characters animations\n/setmyface <eye x> <eye y> <mouth x> <mouth y>\n/movetome\n/greenscreendistance <distance>\n";

	// Token: 0x0400000C RID: 12
	private int currentCameraPositionIndex = -1;

	// Token: 0x0400000D RID: 13
	private bool isGreenScreenOn;

	// Token: 0x0400000E RID: 14
	private bool areAnimatorsOn = true;

	// Token: 0x0400000F RID: 15
	private bool isCheatsEnabled;

	// Token: 0x04000010 RID: 16
	private bool isFlyCamOn;

	// Token: 0x04000011 RID: 17
	private GameObject gui;

	// Token: 0x04000012 RID: 18
	private UIPanel namePlate;

	// Token: 0x04000013 RID: 19
	private List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

	// Token: 0x04000014 RID: 20
	private List<Animator> animators = new List<Animator>();

	// Token: 0x04000015 RID: 21
	private DataPrefab dataPrefab;

	// Token: 0x04000016 RID: 22
	private Camera mainCamera;

	// Token: 0x04000017 RID: 23
	private Transform cameraParent;

	// Token: 0x04000018 RID: 24
	private LayerMask layerMask;

	// Token: 0x04000019 RID: 25
	private static GetCubeMap myGetCubeMap;

	// Token: 0x0400001A RID: 26
	private Vector3[] cameraPositions = new Vector3[]
	{
		new Vector3(0f, 2.58f, -6.2f),
		new Vector3(0.0556f, 1.2393f, 4f),
		new Vector3(0.0556f, 1.2393f, 4f),
		new Vector3(0.7027f, 1.2607f, 3.3043f),
		new Vector3(0.313f, 1.2304f, 2.5294f),
		new Vector3(0.1f, 1.64f, 1.15f)
	};

	// Token: 0x0400001B RID: 27
	private readonly Vector3[] cameraRotations = new Vector3[]
	{
		new Vector3(7.7157f, 6.0234f, 0f),
		new Vector3(2f, -179.0546f, 0f),
		new Vector3(2f, -167.27f, 0f),
		new Vector3(2f, -153.3f, 0f),
		new Vector3(-3.1f, -159.1395f, 0f),
		new Vector3(-9.2331f, -174.8226f, 0f)
	};

	// Token: 0x0400001C RID: 28
	private int flyCamSettingsIndex = 2;

	// Token: 0x0400001D RID: 29
	private readonly AdamTools.FlyCamSettings[] flyCamSettings = new AdamTools.FlyCamSettings[]
	{
		new AdamTools.FlyCamSettings
		{
			Name = "Very slow",
			MainSpeed = 0.5f,
			ShiftAdd = 1f,
			MaxShift = 2f
		},
		new AdamTools.FlyCamSettings
		{
			Name = "Slow",
			MainSpeed = 2.5f,
			ShiftAdd = 5f,
			MaxShift = 10f
		},
		new AdamTools.FlyCamSettings
		{
			Name = "Normal",
			MainSpeed = 5f,
			ShiftAdd = 10f,
			MaxShift = 20f
		},
		new AdamTools.FlyCamSettings
		{
			Name = "Fast",
			MainSpeed = 10f,
			ShiftAdd = 20f,
			MaxShift = 40f
		},
		new AdamTools.FlyCamSettings
		{
			Name = "Very Fast",
			MainSpeed = 40f,
			ShiftAdd = 80f,
			MaxShift = 160f
		}
	};

	// Token: 0x0400001E RID: 30
	private static readonly Dictionary<string, AnimationClip> stringClip = new Dictionary<string, AnimationClip>();

	// Token: 0x0400001F RID: 31
	private static RuntimeAnimatorController playerruntimeAnimatorController;

	// Token: 0x04000020 RID: 32
	private int charRenderToggleState;

	// Token: 0x04000021 RID: 33
	private bool namePlatesActive = true;

	// Token: 0x020008E1 RID: 2273
	private class FlyCamSettings
	{
		// Token: 0x04003B29 RID: 15145
		public string Name;

		// Token: 0x04003B2A RID: 15146
		public float MainSpeed;

		// Token: 0x04003B2B RID: 15147
		public float ShiftAdd;

		// Token: 0x04003B2C RID: 15148
		public float MaxShift;
	}
}
