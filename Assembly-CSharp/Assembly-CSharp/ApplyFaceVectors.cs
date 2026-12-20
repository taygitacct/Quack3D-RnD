using System;
using UnityEngine;

// Token: 0x0200026F RID: 623
public class ApplyFaceVectors : StateMachineBehaviour
{
	// Token: 0x06001079 RID: 4217 RVA: 0x000602CC File Offset: 0x0005E4CC
	public void CheckMaterialReferences(Animator animator, bool force = false)
	{
		if (this.playerAssetControllerMaterialRef != null || this.genericNPCFaceRenderer != null)
		{
			return;
		}
		if (!force && Time.unscaledTime < this.nextLookupTime)
		{
			return;
		}
		this.nextLookupTime = Time.unscaledTime + 1f;
		this.playerAssetControllerMaterialRef = this.GetAssetController(animator);
		if (this.playerAssetControllerMaterialRef == null)
		{
			this.FindFaceRenderer(animator, out this.genericNPCFaceRenderer, out this.genericNPCFaceSlot);
		}
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00060347 File Offset: 0x0005E547
	public PlayerAssetController GetAssetController(Animator animator)
	{
		return animator.gameObject.transform.GetComponentInParent<PlayerAssetController>();
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x0006035C File Offset: 0x0005E55C
	public bool FindFaceRenderer(Animator animator, out Renderer faceRenderer, out int faceSlot)
	{
		foreach (Renderer renderer in animator.gameObject.GetComponentsInChildren<Renderer>())
		{
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] && sharedMaterials[j].HasProperty(ApplyFaceVectors.FaceOffsetId))
				{
					faceRenderer = renderer;
					faceSlot = j;
					return true;
				}
			}
		}
		faceRenderer = null;
		faceSlot = 0;
		return false;
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x000603CB File Offset: 0x0005E5CB
	public override void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		this.CheckMaterialReferences(animator, true);
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x000603D5 File Offset: 0x0005E5D5
	public bool IsProbablyBlending(float number)
	{
		return Mathf.Abs(Mathf.Round(number) - number) > 0.05f;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x000603F0 File Offset: 0x0005E5F0
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		this.CheckMaterialReferences(animator, false);
		if ((this.playerAssetControllerMaterialRef != null || this.genericNPCFaceRenderer != null) && animator.GetLayerWeight(layerIndex) > 0.1f)
		{
			this.rawFaceCoordinates.x = animator.GetFloat("steppedproperty_EyesX");
			this.rawFaceCoordinates.y = animator.GetFloat("steppedproperty_EyesY");
			this.rawFaceCoordinates.z = animator.GetFloat("steppedproperty_MouthX");
			this.rawFaceCoordinates.w = animator.GetFloat("steppedproperty_MouthY");
			if (this.IsProbablyBlending(this.rawFaceCoordinates.x) || this.IsProbablyBlending(this.rawFaceCoordinates.y) || this.IsProbablyBlending(this.rawFaceCoordinates.z) || this.IsProbablyBlending(this.rawFaceCoordinates.w))
			{
				return;
			}
			this.faceCoordinates.x = Mathf.RoundToInt(this.rawFaceCoordinates.x);
			this.faceCoordinates.y = Mathf.RoundToInt(this.rawFaceCoordinates.y);
			this.faceCoordinates.z = Mathf.RoundToInt(this.rawFaceCoordinates.z);
			this.faceCoordinates.w = Mathf.RoundToInt(this.rawFaceCoordinates.w);
			if (!this.faceCoordinates.Equals(this.lastCoordinates))
			{
				if (this.genericNPCFaceRenderer != null)
				{
					RendererPropertyBlock.SetVector(this.genericNPCFaceRenderer, this.genericNPCFaceSlot, ApplyFaceVectors.FaceOffsetId, new Vector4((float)this.faceCoordinates.x, (float)this.faceCoordinates.y, (float)this.faceCoordinates.z, (float)this.faceCoordinates.w));
				}
				else
				{
					this.playerAssetControllerMaterialRef.SetFaceOffset(new Vector4((float)this.faceCoordinates.x, (float)this.faceCoordinates.y, (float)this.faceCoordinates.z, (float)this.faceCoordinates.w));
				}
				this.lastCoordinates.x = this.faceCoordinates.x;
				this.lastCoordinates.y = this.faceCoordinates.y;
				this.lastCoordinates.z = this.faceCoordinates.z;
				this.lastCoordinates.w = this.faceCoordinates.w;
			}
		}
	}

	// Token: 0x04000C30 RID: 3120
	private static readonly int FaceOffsetId = Shader.PropertyToID("_FaceOffset");

	// Token: 0x04000C31 RID: 3121
	private const float LOOKUP_RETRY_SECONDS = 1f;

	// Token: 0x04000C32 RID: 3122
	private PlayerAssetController playerAssetControllerMaterialRef;

	// Token: 0x04000C33 RID: 3123
	private Renderer genericNPCFaceRenderer;

	// Token: 0x04000C34 RID: 3124
	private int genericNPCFaceSlot;

	// Token: 0x04000C35 RID: 3125
	private float nextLookupTime;

	// Token: 0x04000C36 RID: 3126
	private ApplyFaceVectors.FaceCoord faceCoordinates = new ApplyFaceVectors.FaceCoord(0, 0, 0, 0);

	// Token: 0x04000C37 RID: 3127
	private ApplyFaceVectors.FaceCoord lastCoordinates = new ApplyFaceVectors.FaceCoord(0, 0, 0, 0);

	// Token: 0x04000C38 RID: 3128
	private Vector4 rawFaceCoordinates = new Vector4(0f, 0f, 0f, 0f);

	// Token: 0x020009C4 RID: 2500
	private class FaceCoord : IEquatable<ApplyFaceVectors.FaceCoord>
	{
		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600400C RID: 16396 RVA: 0x0019E441 File Offset: 0x0019C641
		// (set) Token: 0x0600400D RID: 16397 RVA: 0x0019E449 File Offset: 0x0019C649
		public int x { get; set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600400E RID: 16398 RVA: 0x0019E452 File Offset: 0x0019C652
		// (set) Token: 0x0600400F RID: 16399 RVA: 0x0019E45A File Offset: 0x0019C65A
		public int y { get; set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x0019E463 File Offset: 0x0019C663
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x0019E46B File Offset: 0x0019C66B
		public int z { get; set; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x0019E474 File Offset: 0x0019C674
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x0019E47C File Offset: 0x0019C67C
		public int w { get; set; }

		// Token: 0x06004014 RID: 16404 RVA: 0x0019E485 File Offset: 0x0019C685
		public FaceCoord(int _x, int _y, int _z, int _w)
		{
			this.x = _x;
			this.y = _y;
			this.z = _z;
			this.w = _w;
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x0019E4AC File Offset: 0x0019C6AC
		public bool Equals(ApplyFaceVectors.FaceCoord other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z && this.w == other.w;
		}
	}
}
