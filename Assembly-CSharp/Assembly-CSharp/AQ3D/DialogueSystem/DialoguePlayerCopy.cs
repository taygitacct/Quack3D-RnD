using System;
using System.Collections;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000828 RID: 2088
	public static class DialoguePlayerCopy
	{
		// Token: 0x06003946 RID: 14662 RVA: 0x001888FF File Offset: 0x00186AFF
		public static bool IsCopy(GameObject go)
		{
			return DialoguePlayerCopy.copy != null && go == DialoguePlayerCopy.copy;
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x0018891C File Offset: 0x00186B1C
		public static PlayerAssetController Acquire(Transform parent)
		{
			Entity entity = (Entities.Instance != null) ? Entities.Instance.me : null;
			if (entity == null || entity.baseAsset == null)
			{
				return null;
			}
			if (DialoguePlayerCopy.copy == null || DialoguePlayerCopy.controller == null || DialoguePlayerCopy.owner != entity || !string.IsNullOrEmpty(DialoguePlayerCopy.controller.Error) || (!DialoguePlayerCopy.updating && DialoguePlayerCopy.IsDamaged()))
			{
				DialoguePlayerCopy.Build(entity);
			}
			else if (DialoguePlayerCopy.dirty && !DialoguePlayerCopy.updating)
			{
				DialoguePlayerCopy.ApplyLook();
			}
			DialoguePlayerCopy.inUse = true;
			DialoguePlayerCopy.copy.transform.SetParent(parent, false);
			DialoguePlayerCopy.copy.SetActive(true);
			return DialoguePlayerCopy.controller;
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x001889D0 File Offset: 0x00186BD0
		public static void Prewarm()
		{
			Entity entity = (Entities.Instance != null) ? Entities.Instance.me : null;
			if (entity == null || entity.baseAsset == null || DialoguePlayerCopy.inUse)
			{
				return;
			}
			if (DialoguePlayerCopy.copy != null && DialoguePlayerCopy.controller != null && DialoguePlayerCopy.owner == entity && string.IsNullOrEmpty(DialoguePlayerCopy.controller.Error))
			{
				return;
			}
			if (DialogueSlotManager.Instance == null)
			{
				return;
			}
			DialoguePlayerCopy.Build(entity);
			DialoguePlayerCopy.updating = true;
			DialogueSlotManager.Instance.StartCoroutine(DialoguePlayerCopy.FinishUpdate());
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x00188A64 File Offset: 0x00186C64
		public static void Release()
		{
			if (!DialoguePlayerCopy.inUse || DialoguePlayerCopy.copy == null)
			{
				DialoguePlayerCopy.inUse = false;
				return;
			}
			Animator componentInChildren = DialoguePlayerCopy.copy.GetComponentInChildren<Animator>(true);
			if (componentInChildren != null)
			{
				if (DialoguePlayerCopy.baseAnimatorController != null)
				{
					componentInChildren.runtimeAnimatorController = DialoguePlayerCopy.baseAnimatorController;
				}
				componentInChildren.Rebind();
			}
			if (DialoguePlayerCopy.controller != null)
			{
				DialoguePlayerCopy.controller.HideWeaponGos(true);
				DialoguePlayerCopy.controller.EnableFaceAnimationCurveInfluence();
				if (DialoguePlayerCopy.controller.currentAsset != null)
				{
					DialoguePlayerCopy.controller.currentAsset.transform.localPosition = Vector3.zero;
					DialoguePlayerCopy.controller.currentAsset.transform.localRotation = Quaternion.identity;
				}
			}
			DialoguePlayerCopy.copy.transform.SetParent(DialoguePlayerCopy.GetHolder(), false);
			DialoguePlayerCopy.copy.transform.localPosition = Vector3.zero;
			DialoguePlayerCopy.copy.transform.localRotation = Quaternion.identity;
			DialoguePlayerCopy.copy.transform.localScale = Vector3.one;
			DialoguePlayerCopy.inUse = false;
			if (DialoguePlayerCopy.dirty && !DialoguePlayerCopy.updating)
			{
				DialoguePlayerCopy.ApplyLook();
				return;
			}
			if (!DialoguePlayerCopy.updating)
			{
				DialoguePlayerCopy.copy.SetActive(false);
			}
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x00188BA4 File Offset: 0x00186DA4
		private static bool IsDamaged()
		{
			if (DialoguePlayerCopy.controller == null || DialoguePlayerCopy.controller.currentAsset == null)
			{
				return true;
			}
			foreach (Renderer renderer in DialoguePlayerCopy.copy.GetComponentsInChildren<Renderer>(true))
			{
				if (!(renderer is ParticleSystemRenderer) && renderer.enabled)
				{
					Material[] sharedMaterials = renderer.sharedMaterials;
					for (int j = 0; j < sharedMaterials.Length; j++)
					{
						if (sharedMaterials[j] == null)
						{
							Debug.LogWarning("Dialogue player copy: " + renderer.name + " lost its material; rebuilding the copy.");
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x00188C44 File Offset: 0x00186E44
		private static void Build(Entity me)
		{
			DialoguePlayerCopy.Discard();
			DialoguePlayerCopy.owner = me;
			DialoguePlayerCopy.owner.BaseAssetChanged += DialoguePlayerCopy.OnBaseAssetChanged;
			DialoguePlayerCopy.copy = new GameObject("DialoguePlayer");
			DialoguePlayerCopy.copy.layer = Layers.CUTSCENE;
			DialoguePlayerCopy.copy.transform.SetParent(DialoguePlayerCopy.GetHolder(), false);
			DialoguePlayerCopy.controller = DialoguePlayerCopy.copy.AddComponent<PlayerAssetController>();
			DialoguePlayerCopy.controller.showorb = false;
			DialoguePlayerCopy.controller.SuppressCheckEmotes = true;
			DialoguePlayerCopy.controller.AssetUpdated += DialoguePlayerCopy.OnCopyBuilt;
			DialoguePlayerCopy.controller.Init(new EntityAsset(me.baseAsset), null);
			DialoguePlayerCopy.dirty = false;
			DialoguePlayerCopy.updating = false;
			DialoguePlayerCopy.controller.Load();
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x00188D0C File Offset: 0x00186F0C
		public static void Discard()
		{
			if (DialoguePlayerCopy.owner != null)
			{
				DialoguePlayerCopy.owner.BaseAssetChanged -= DialoguePlayerCopy.OnBaseAssetChanged;
			}
			DialoguePlayerCopy.owner = null;
			if (DialoguePlayerCopy.copy != null)
			{
				UnityEngine.Object.Destroy(DialoguePlayerCopy.copy);
			}
			DialoguePlayerCopy.copy = null;
			DialoguePlayerCopy.controller = null;
			DialoguePlayerCopy.baseAnimatorController = null;
			DialoguePlayerCopy.inUse = (DialoguePlayerCopy.dirty = (DialoguePlayerCopy.updating = false));
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x00188D78 File Offset: 0x00186F78
		private static void OnCopyBuilt(GameObject model)
		{
			Animator animator = (model != null) ? model.GetComponentInChildren<Animator>(true) : null;
			if (animator != null && !(animator.runtimeAnimatorController is AnimatorOverrideController))
			{
				DialoguePlayerCopy.baseAnimatorController = animator.runtimeAnimatorController;
			}
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x00188DBA File Offset: 0x00186FBA
		private static void OnBaseAssetChanged()
		{
			if (DialoguePlayerCopy.copy == null)
			{
				return;
			}
			DialoguePlayerCopy.dirty = true;
			if (!DialoguePlayerCopy.inUse && !DialoguePlayerCopy.updating)
			{
				DialoguePlayerCopy.ApplyLook();
			}
		}

		// Token: 0x0600394F RID: 14671 RVA: 0x00188DE4 File Offset: 0x00186FE4
		private static void ApplyLook()
		{
			if (DialoguePlayerCopy.copy == null || DialoguePlayerCopy.owner == null || DialoguePlayerCopy.owner.baseAsset == null)
			{
				return;
			}
			DialoguePlayerCopy.dirty = false;
			DialoguePlayerCopy.updating = true;
			DialoguePlayerCopy.copy.SetActive(true);
			DialoguePlayerCopy.controller.RequestLook(new EntityAsset(DialoguePlayerCopy.owner.baseAsset));
			if (DialogueSlotManager.Instance != null)
			{
				DialogueSlotManager.Instance.StartCoroutine(DialoguePlayerCopy.FinishUpdate());
				return;
			}
			DialoguePlayerCopy.updating = false;
		}

		// Token: 0x06003950 RID: 14672 RVA: 0x00188E66 File Offset: 0x00187066
		private static IEnumerator FinishUpdate()
		{
			while (DialoguePlayerCopy.controller != null && DialoguePlayerCopy.controller.IsBuilding)
			{
				yield return null;
			}
			DialoguePlayerCopy.updating = false;
			if (DialoguePlayerCopy.copy == null)
			{
				yield break;
			}
			if (DialoguePlayerCopy.dirty && !DialoguePlayerCopy.inUse)
			{
				DialoguePlayerCopy.ApplyLook();
			}
			else if (!DialoguePlayerCopy.inUse)
			{
				DialoguePlayerCopy.copy.SetActive(false);
			}
			yield break;
		}

		// Token: 0x06003951 RID: 14673 RVA: 0x00188E70 File Offset: 0x00187070
		private static Transform GetHolder()
		{
			if (DialoguePlayerCopy.holder == null)
			{
				GameObject gameObject = new GameObject("DialoguePlayerCopy");
				if (DialogueSlotManager.Instance != null)
				{
					gameObject.transform.SetParent(DialogueSlotManager.Instance.transform, false);
				}
				gameObject.transform.position = new Vector3(0f, -10000f, 0f);
				DialoguePlayerCopy.holder = gameObject.transform;
			}
			return DialoguePlayerCopy.holder;
		}

		// Token: 0x040038B1 RID: 14513
		private const float ParkedHeight = -10000f;

		// Token: 0x040038B2 RID: 14514
		private static GameObject copy;

		// Token: 0x040038B3 RID: 14515
		private static PlayerAssetController controller;

		// Token: 0x040038B4 RID: 14516
		private static Entity owner;

		// Token: 0x040038B5 RID: 14517
		private static RuntimeAnimatorController baseAnimatorController;

		// Token: 0x040038B6 RID: 14518
		private static Transform holder;

		// Token: 0x040038B7 RID: 14519
		private static bool inUse;

		// Token: 0x040038B8 RID: 14520
		private static bool dirty;

		// Token: 0x040038B9 RID: 14521
		private static bool updating;
	}
}
