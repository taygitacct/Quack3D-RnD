using System;
using System.Linq;
using System.Text.RegularExpressions;
using StatCurves;
using UnityEngine;

// Token: 0x0200028F RID: 655
public class PetMovementController : MonoBehaviour
{
	// Token: 0x17000261 RID: 609
	// (get) Token: 0x06001253 RID: 4691 RVA: 0x0006AE5C File Offset: 0x0006905C
	public Animator getAnimator
	{
		get
		{
			if (this.animator == null)
			{
				this.animator = base.transform.GetComponentInChildren<Animator>();
			}
			return this.animator;
		}
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x0006AE84 File Offset: 0x00069084
	public void Init(Entity entity, EquipItem pet)
	{
		this.owner = entity;
		this.target = this.owner.wrapperTransform;
		base.transform.SetParent(this.target.parent, false);
		base.transform.position = this.target.position - this.target.forward * 2f;
		this.characterController = base.gameObject.AddComponent<CharacterController>();
		this.characterController.height = 2f;
		this.characterController.radius = 0.5f;
		this.characterController.center = new Vector3(0f, 1.08f, 0f);
		this.characterController.slopeLimit = 180f;
		this.characterController.stepOffset = 0.4f;
		this.petAssetController = base.gameObject.AddComponent<NPCAssetController>();
		this.petAssetController.IsRaw = pet.IsRaw;
		this.petAssetController.BodyItem = pet;
		this.petAssetController.Init(new EntityAsset
		{
			prefab = pet.AssetName,
			bundle = pet.bundle,
			ColorR = pet.ColorR,
			ColorG = pet.ColorG,
			ColorB = pet.ColorB
		}, null);
		this.petAssetController.LoadPet();
		this.owner.Destroyed += this.OnOwnerDestroyed;
		this.petAssetController.AssetUpdated += this.OnAssetComplete;
		this.petTriggerPrefab = base.gameObject.AddChild(Resources.Load("PetTrigger") as GameObject);
		this.petTriggerPrefab.GetComponent<PetTrigger>().Init(this.owner, pet.animations);
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x0006B050 File Offset: 0x00069250
	public void ProcessPetInteractions(Player player, string animation)
	{
		if (this.hasMoveBlend)
		{
			this.PlayAnimatorState(player, animation);
			return;
		}
		string[] array = Regex.Split(animation, "(?=[0123456789])");
		if (array[0] == "Slot")
		{
			this.PlayAnimatorStateMonsterSlot(player, string.Concat(array.Skip(1)));
			return;
		}
		this.PlayAnimatorState(player, animation);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x0006B0A5 File Offset: 0x000692A5
	private void Start()
	{
		this.MovePetAboveGround();
		this.originalParent = base.transform.parent;
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x0006B0C0 File Offset: 0x000692C0
	private void Update()
	{
		if (this.getAnimator == null || base.transform == null || this.target == null)
		{
			return;
		}
		float num = Vector2.Distance(base.transform.position.xz(), this.target.position.xz());
		float num2 = Vector3.Distance(base.transform.position, this.target.position);
		if (num2 < 1f)
		{
			this.getAnimator.SetFloat("Speed", 1f);
			this.getAnimator.SetFloat("CharBlend", 0f, 0.1f, Time.deltaTime);
			if (this.hasMoveBlend)
			{
				this.getAnimator.SetFloat("MoveBlend", 0f, 0.5f, Time.deltaTime);
			}
			return;
		}
		if (num2 >= 20f || (num < 0.1f && num2 > 2f))
		{
			base.transform.position = this.target.position - this.target.forward * 2f;
			this.MovePetAboveGround();
			return;
		}
		if (num2 > 2f)
		{
			float num3 = (Mathf.Clamp(num2, 2f, 8f) - 2f) * 0.8f / 6f + 0.2f;
			float d = num3 * this.owner.RunSpeed;
			float y = Quaternion.LookRotation(this.target.position - base.transform.position).eulerAngles.y;
			Quaternion b = Quaternion.Euler(0f, y, 0f);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, 30f * Time.deltaTime);
			Vector3 a = base.transform.forward * d;
			this.fallSpeed = (((this.collisionFlags & CollisionFlags.Below) > CollisionFlags.None) ? 0f : (this.fallSpeed - 20f * Time.deltaTime));
			a += Vector3.up * this.fallSpeed;
			this.collisionFlags = this.characterController.Move(a * Time.deltaTime);
			if (this.getAnimator != null)
			{
				float value = this.owner.RunSpeed / 6.5f;
				num3 = 1f - (1f - num3) * (1f - num3);
				this.getAnimator.SetFloat("Speed", value);
				this.getAnimator.SetFloat("CharBlend", num3, 0.1f, Time.deltaTime);
				if (this.hasMoveBlend)
				{
					this.getAnimator.SetTrigger("CancelAction");
					this.getAnimator.SetFloat("MoveBlend", num3, 0.5f, Time.deltaTime);
					return;
				}
				this.getAnimator.SetTrigger("CancelPetAction");
				return;
			}
		}
		else
		{
			this.getAnimator.SetFloat("Speed", 1f);
			this.getAnimator.SetFloat("CharBlend", 0f, 0.1f, Time.deltaTime);
			if (this.hasMoveBlend)
			{
				this.getAnimator.ResetTrigger("CancelAction");
				this.getAnimator.SetFloat("MoveBlend", 0f, 0.5f, Time.deltaTime);
				return;
			}
			this.getAnimator.ResetTrigger("CancelPetAction");
		}
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x0006B43B File Offset: 0x0006963B
	private void OnDestroy()
	{
		this.owner.Destroyed -= this.OnOwnerDestroyed;
		this.petAssetController.AssetUpdated -= this.OnAssetComplete;
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x0006B46B File Offset: 0x0006966B
	private void OnOwnerDestroyed()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x0006B478 File Offset: 0x00069678
	private void OnAssetComplete(GameObject go)
	{
		this.hasMoveBlend = this.getAnimator.HasAnimatorState("IAmHumanBean");
		EntityAssetData componentInChildren = go.GetComponentInChildren<EntityAssetData>();
		if (componentInChildren != null)
		{
			componentInChildren.SubscribeEffectTriggerHandlers(this.owner);
			if (componentInChildren.HitSpot != null)
			{
				this.petTriggerPrefab.transform.SetParent(componentInChildren.HitSpot);
				this.petTriggerPrefab.transform.localPosition = Vector3.zero;
				this.petTriggerPrefab.GetComponent<SphereCollider>().center = Vector3.zero;
			}
		}
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x0006B508 File Offset: 0x00069708
	private void MovePetAboveGround()
	{
		base.transform.localPosition += Vector3.up;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(base.transform.position + Vector3.up, -Vector3.up), out raycastHit, 8f, Layers.MASK_GROUNDTRACK))
		{
			base.transform.position = raycastHit.point;
		}
		this.collisionFlags = CollisionFlags.Below;
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x0006B580 File Offset: 0x00069780
	private void NotifyPetAnimationStateNotFound(Player player, string animation)
	{
		Chat.SendAdminMessage(string.Concat(new string[]
		{
			"Animation state '",
			animation,
			"' not found on item ID ",
			player.currentAsset.equips[EquipItemSlot.Pet].ID.ToString(),
			". Remove or rename the animation in admin."
		}), "[FF0000]", Chat.FilterType.Notification);
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x0006B5E4 File Offset: 0x000697E4
	private void PlayAnimatorStateMonsterSlot(Player player, string index)
	{
		if (this.getAnimator.GetFloat("CharBlend") <= 0.5f)
		{
			RuntimeAnimatorController runtimeAnimatorController = this.getAnimator.runtimeAnimatorController;
			if (runtimeAnimatorController is AnimatorOverrideController)
			{
				AnimatorOverrideController animatorOverrideController = runtimeAnimatorController as AnimatorOverrideController;
				AnimationClip animationClip = animatorOverrideController["D_Cast" + index];
				if (animationClip != null && !animationClip.name.Contains("D_"))
				{
					this.getAnimator.CrossFade("Cast" + index, 0.25f);
					return;
				}
				animationClip = animatorOverrideController["D_Skill" + index];
				if (animationClip != null && !animationClip.name.Contains("D_"))
				{
					this.getAnimator.CrossFade("Skill" + index, 0.25f);
					return;
				}
			}
			this.NotifyPetAnimationStateNotFound(player, "Slot" + index);
		}
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0006B6D0 File Offset: 0x000698D0
	private void PlayAnimatorState(Player player, string animation)
	{
		if (this.getAnimator.HasAnimatorState(animation))
		{
			if (this.getAnimator.GetFloat("CharBlend") <= 0.5f)
			{
				this.getAnimator.CrossFadeInFixedTime(animation, 0.25f);
				return;
			}
		}
		else
		{
			this.NotifyPetAnimationStateNotFound(player, animation);
		}
	}

	// Token: 0x04000D90 RID: 3472
	private const float rotSpeed = 30f;

	// Token: 0x04000D91 RID: 3473
	private const float maxDistance = 8f;

	// Token: 0x04000D92 RID: 3474
	private const float minDistance = 2f;

	// Token: 0x04000D93 RID: 3475
	private const float teleportDistance = 20f;

	// Token: 0x04000D94 RID: 3476
	private const float Gravity = 20f;

	// Token: 0x04000D95 RID: 3477
	public Entity owner;

	// Token: 0x04000D96 RID: 3478
	public Transform originalParent;

	// Token: 0x04000D97 RID: 3479
	private GameObject petTriggerPrefab;

	// Token: 0x04000D98 RID: 3480
	private NPCAssetController petAssetController;

	// Token: 0x04000D99 RID: 3481
	private Transform target;

	// Token: 0x04000D9A RID: 3482
	private Animator animator;

	// Token: 0x04000D9B RID: 3483
	private CharacterController characterController;

	// Token: 0x04000D9C RID: 3484
	private CollisionFlags collisionFlags;

	// Token: 0x04000D9D RID: 3485
	private float fallSpeed;

	// Token: 0x04000D9E RID: 3486
	private bool hasMoveBlend;
}
