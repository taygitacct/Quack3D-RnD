using System;
using System.Collections;
using Assets.Scripts.Game;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x0200023D RID: 573
public class NPCCamController : MonoBehaviour
{
	// Token: 0x14000014 RID: 20
	// (add) Token: 0x06000FB7 RID: 4023 RVA: 0x0005C924 File Offset: 0x0005AB24
	// (remove) Token: 0x06000FB8 RID: 4024 RVA: 0x0005C958 File Offset: 0x0005AB58
	public static event Action<bool> ActiveUpdated;

	// Token: 0x06000FB9 RID: 4025 RVA: 0x0005C98C File Offset: 0x0005AB8C
	static NPCCamController()
	{
		NPCCamController.MASK_BASE |= 1 << Layers.DEFAULT;
		NPCCamController.MASK_BASE |= 1 << Layers.WATER;
		NPCCamController.MASK_BASE |= 1 << Layers.TERRAIN;
		NPCCamController.MASK_BASE |= 1 << Layers.PHYSICS;
		NPCCamController.MASK_BASE |= 1 << Layers.FAR;
		NPCCamController.MASK_BASE |= 1 << Layers.MIDDLE;
		NPCCamController.MASK_BASE |= 1 << Layers.MIDDLEFAR;
		NPCCamController.MASK_BASE |= 1 << Layers.CLOSE;
		NPCCamController.MASK_BASE |= 1 << Layers.BG;
		NPCCamController.MASK_BASE |= 1 << Layers.SNOW;
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0005CA6B File Offset: 0x0005AC6B
	private void Awake()
	{
		NPCCamController.Instance = this;
		this.npccam.enabled = false;
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x0005CA7F File Offset: 0x0005AC7F
	public static void BeginNPCPush(Transform camT, Transform focusT, int mask)
	{
		if (camT == null)
		{
			return;
		}
		Action<bool> activeUpdated = NPCCamController.ActiveUpdated;
		if (activeUpdated != null)
		{
			activeUpdated(true);
		}
		NPCCamController.Instance.Init(camT, focusT, mask);
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x0005CAA9 File Offset: 0x0005ACA9
	public static void Close()
	{
		if (NPCCamController.Instance != null)
		{
			NPCCamController.Instance.Cancel();
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x0005CAC4 File Offset: 0x0005ACC4
	private void Init(Transform camT, Transform focusT, int mask)
	{
		if (this.maincam == null)
		{
			this.maincam = Camera.main;
		}
		this.maincam.enabled = false;
		this.npccam.enabled = true;
		this.npccam.cullingMask = mask;
		this.npccam.farClipPlane = Game.Instance.CurrentCell.CameraFarPlane;
		CursorManager.Instance.SetCursor(CursorManager.Icon.Default);
		this.targetTransform = camT;
		this.focusTransform = focusT;
		this.SetDoF(SettingsManager.UseDepthOfField && focusT != null);
		this.SetBloom(SettingsManager.UseBloom);
		base.StartCoroutine("PushIn");
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x0005CB7C File Offset: 0x0005AD7C
	private void Cancel()
	{
		base.StopCoroutine("PushIn");
		if (this.maincam == null)
		{
			this.maincam = Camera.main;
		}
		this.maincam.enabled = true;
		this.npccam.enabled = false;
		Action<bool> activeUpdated = NPCCamController.ActiveUpdated;
		if (activeUpdated == null)
		{
			return;
		}
		activeUpdated(false);
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x0005CBD5 File Offset: 0x0005ADD5
	private IEnumerator PushIn()
	{
		float currentTime = 0f;
		Vector3 startingPos = this.maincam.transform.position;
		Quaternion startingRot = this.maincam.transform.rotation;
		base.transform.position = startingPos;
		base.transform.rotation = startingRot;
		Vector3 targetPosition = this.targetTransform.position;
		Quaternion targetRotation = this.targetTransform.rotation;
		while (currentTime < this.Duration)
		{
			yield return null;
			currentTime += Time.deltaTime;
			float num = Mathf.Clamp01(currentTime / this.Duration);
			float t = Mathf.Sin(num * 3.1415927f * 0.5f);
			float t2 = Mathf.Pow(num, 1.5f);
			if (this.targetTransform == null)
			{
				this.Cancel();
				yield break;
			}
			base.transform.SetPositionAndRotation(Vector3.Lerp(startingPos, targetPosition, t), Quaternion.Slerp(startingRot, targetRotation, t2));
			if (this.dof != null)
			{
				this.dof.aperture = Mathf.Lerp(0.3f, 0.625f, num);
			}
		}
		yield break;
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x0005CBE4 File Offset: 0x0005ADE4
	public void SetDoF(bool value)
	{
		if (value)
		{
			if (this.dof == null)
			{
				this.dof = base.gameObject.AddComponent<DepthOfField>();
				this.dof.focalSize = 0.2f;
				this.dof.aperture = 0.3f;
				this.dof.highResolution = true;
				this.dof.dofHdrShader = Shader.Find("Hidden/Dof/DepthOfFieldHdr");
			}
			this.dof.focalTransform = this.focusTransform;
			return;
		}
		if (this.dof != null)
		{
			UnityEngine.Object.Destroy(this.dof);
		}
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x0005CC80 File Offset: 0x0005AE80
	public void SetBloom(bool value)
	{
		if (value)
		{
			if (this.bloom == null)
			{
				this.bloom = base.gameObject.AddComponent<BloomOptimized>();
				this.bloom.intensity = 0.4f;
				this.bloom.fastBloomShader = Shader.Find("Hidden/FastBloom");
				return;
			}
		}
		else if (this.bloom != null)
		{
			UnityEngine.Object.Destroy(this.bloom);
		}
	}

	// Token: 0x04000B81 RID: 2945
	public static int MASK_BASE;

	// Token: 0x04000B82 RID: 2946
	public Camera npccam;

	// Token: 0x04000B83 RID: 2947
	public static NPCCamController Instance;

	// Token: 0x04000B84 RID: 2948
	public float Duration;

	// Token: 0x04000B85 RID: 2949
	private Camera maincam;

	// Token: 0x04000B86 RID: 2950
	private DepthOfField dof;

	// Token: 0x04000B87 RID: 2951
	private BloomOptimized bloom;

	// Token: 0x04000B88 RID: 2952
	private Transform targetTransform;

	// Token: 0x04000B89 RID: 2953
	private Transform focusTransform;
}
