using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x0200027C RID: 636
public class EntityController : MonoBehaviour
{
	// Token: 0x1700024C RID: 588
	// (get) Token: 0x0600115F RID: 4447 RVA: 0x0006527B File Offset: 0x0006347B
	public Animator AssetAnimator
	{
		get
		{
			return this.assetAnimator;
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06001160 RID: 4448 RVA: 0x00065283 File Offset: 0x00063483
	// (set) Token: 0x06001161 RID: 4449 RVA: 0x0006528B File Offset: 0x0006348B
	public CharacterController CharacterController { get; private set; }

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06001162 RID: 4450 RVA: 0x00065294 File Offset: 0x00063494
	// (set) Token: 0x06001163 RID: 4451 RVA: 0x00065371 File Offset: 0x00063571
	public Transform dynamicCamera
	{
		get
		{
			if (this.DynamicCamera == null)
			{
				GameObject gameObject = new GameObject("DynamicCamera");
				gameObject.transform.parent = this.asset.transform.Find("Root");
				gameObject.transform.position = Game.Instance.cam.transform.position;
				gameObject.transform.rotation = Game.Instance.cam.transform.rotation;
				gameObject.AddComponent<Camera>();
				Camera component = gameObject.GetComponent<Camera>();
				component.nearClipPlane = 0.05f;
				component.farClipPlane = 1500f;
				component.cullingMask = Game.Instance.cam.cullingMask;
				this.RebindSafely();
				this.DynamicCamera = gameObject.transform;
				return this.DynamicCamera;
			}
			return this.DynamicCamera;
		}
		set
		{
			this.DynamicCamera = value;
		}
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0006537C File Offset: 0x0006357C
	public void RebindSafely()
	{
		AnimatorControllerParameter[] parameters = this.assetAnimator.parameters;
		string[] animatorControllerParameterValues = this.GetAnimatorControllerParameterValues(parameters);
		this.UnsubscribeStateBehaviours();
		this.assetAnimator.Rebind();
		this.SubscribeStateBehaviours();
		this.ApplyAnimatorControllerParameters(parameters, animatorControllerParameterValues);
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x000653BC File Offset: 0x000635BC
	public string[] GetAnimatorControllerParameterValues(AnimatorControllerParameter[] animParams)
	{
		List<string> list = new List<string>();
		foreach (AnimatorControllerParameter animatorControllerParameter in animParams)
		{
			AnimatorControllerParameterType type = animatorControllerParameter.type;
			switch (type)
			{
			case AnimatorControllerParameterType.Float:
				list.Add(this.assetAnimator.GetFloat(animatorControllerParameter.name).ToString());
				break;
			case (AnimatorControllerParameterType)2:
				break;
			case AnimatorControllerParameterType.Int:
				list.Add(this.assetAnimator.GetInteger(animatorControllerParameter.name).ToString());
				break;
			case AnimatorControllerParameterType.Bool:
				list.Add(this.assetAnimator.GetBool(animatorControllerParameter.name).ToString());
				break;
			default:
				if (type == AnimatorControllerParameterType.Trigger)
				{
					list.Add("");
				}
				break;
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0006548C File Offset: 0x0006368C
	public void ApplyAnimatorControllerParameters(AnimatorControllerParameter[] animParams, string[] animParamValues)
	{
		for (int i = 0; i < animParams.Length; i++)
		{
			switch (animParams[i].type)
			{
			case AnimatorControllerParameterType.Float:
			{
				float value;
				if (!this.assetAnimator.IsParameterControlledByCurve(animParams[i].name) && float.TryParse(animParamValues[i], out value))
				{
					this.assetAnimator.SetFloat(animParams[i].name, value);
				}
				break;
			}
			case AnimatorControllerParameterType.Int:
			{
				int value2;
				if (int.TryParse(animParamValues[i], out value2))
				{
					this.assetAnimator.SetInteger(animParams[i].name, value2);
				}
				break;
			}
			case AnimatorControllerParameterType.Bool:
				this.assetAnimator.SetBool(animParams[i].name, animParamValues[i].ToLower() == "true");
				break;
			}
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0006554E File Offset: 0x0006374E
	public void EnableDynamicCamera()
	{
		Game.Instance.camController.DisableCamera();
		this.dynamicCamera.gameObject.SetActive(true);
		base.StartCoroutine(Game.Instance.camController.UpdateDuringEmoteWithDynamicCamera());
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x00065588 File Offset: 0x00063788
	public void DisableDynamicCamera()
	{
		if (this.DynamicCamera != null)
		{
			this.DynamicCamera.gameObject.SetActive(false);
			if (Game.Instance != null && Game.Instance.camController != null)
			{
				Game.Instance.camController.EnableCamera();
			}
		}
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x000655E2 File Offset: 0x000637E2
	public Vector3 GetDynamicCameraPosition()
	{
		if (!(this.DynamicCamera != null))
		{
			return Vector3.zero;
		}
		return this.DynamicCamera.transform.position;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00065608 File Offset: 0x00063808
	public Vector3 GetDynamicCameraRotation()
	{
		if (!(this.DynamicCamera != null))
		{
			return Vector3.zero;
		}
		return this.DynamicCamera.transform.rotation.eulerAngles;
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x0600116B RID: 4459 RVA: 0x00065641 File Offset: 0x00063841
	public bool isStandardRig
	{
		get
		{
			return this.assetAnimator != null && this.HasAnimatorState("IAmHumanBean", -1);
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x0600116C RID: 4460 RVA: 0x0006565F File Offset: 0x0006385F
	private bool isHumanoidSpine
	{
		get
		{
			return this.boneSpine2 != null && this.boneSpine3 != null && this.boneSpine4 != null;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x0600116D RID: 4461 RVA: 0x0006568B File Offset: 0x0006388B
	public string currentAnimName
	{
		get
		{
			if (this.currentAction != null)
			{
				return this.currentAction.name;
			}
			return "";
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x0600116E RID: 4462 RVA: 0x000656A6 File Offset: 0x000638A6
	private float JumpForgivenessDuration
	{
		get
		{
			if (!Platform.IsDesktop)
			{
				return 0.2f;
			}
			return 0.1f;
		}
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x0600116F RID: 4463 RVA: 0x000656BA File Offset: 0x000638BA
	public Entity Entity
	{
		get
		{
			return this.entity;
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06001170 RID: 4464 RVA: 0x000656C2 File Offset: 0x000638C2
	public bool IsBlockingMovement
	{
		get
		{
			return this.currentAction != null && this.currentAction.blockMovement;
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06001171 RID: 4465 RVA: 0x000656D9 File Offset: 0x000638D9
	private bool isDashing
	{
		get
		{
			return this.dashDuration < this.dashTotalDuration;
		}
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x000656E9 File Offset: 0x000638E9
	public bool IsJumping()
	{
		return this.charState == EntityController.CharState.Jumping;
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x000656F4 File Offset: 0x000638F4
	public int GetPhaseState()
	{
		return (int)this.entity.phaseState;
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00065704 File Offset: 0x00063904
	public bool HasAnimatorState(string animState, int layer = -1)
	{
		if (this.assetAnimator == null)
		{
			return false;
		}
		if (layer != -1)
		{
			if (this.assetAnimator.HasState(layer, Animator.StringToHash(animState)))
			{
				return true;
			}
		}
		else
		{
			for (int i = 0; i < this.assetAnimator.layerCount; i++)
			{
				if (this.assetAnimator.HasState(i, Animator.StringToHash(animState)))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x00065768 File Offset: 0x00063968
	public bool HasOverrideAnimation(string animState)
	{
		if (this.assetAnimator == null)
		{
			return false;
		}
		if (!(this.assetAnimator.runtimeAnimatorController is AnimatorOverrideController))
		{
			return true;
		}
		AnimatorOverrideController animatorOverrideController = (AnimatorOverrideController)this.assetAnimator.runtimeAnimatorController;
		AnimationClip animationClip = animatorOverrideController[animState] ?? animatorOverrideController["D_" + animState];
		return !(animationClip == null) && !animationClip.name.StartsWith("D_");
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x000657E8 File Offset: 0x000639E8
	public void Start()
	{
		this.movementController = base.GetComponent<MovementController>();
		this.pac = (this.entity.assetController as PlayerAssetController);
		this.movementController.Jumped += this.OnJumped;
		this.entity.EffectAdded += this.OnEffectAdded;
		this.jumpForgivenessLeft = this.JumpForgivenessDuration;
		if (this.entity.CanMove)
		{
			base.transform.localPosition += Vector3.up * 0.3f;
			RaycastHit raycastHit;
			if (Physics.Raycast(new Ray(base.transform.position + Vector3.up, -Vector3.up), out raycastHit, 8f, Layers.MASK_GROUNDTRACK))
			{
				base.transform.position = raycastHit.point;
			}
			this.collisionFlags = CollisionFlags.Below;
			this.UpdateJumpForgiveness();
		}
		this.originalParent = base.transform.parent;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x000658EC File Offset: 0x00063AEC
	public void Init(Entity entity)
	{
		this.entity = entity;
		this.CharacterController = entity.wrapper.GetComponent<CharacterController>();
		if (this.CharacterController == null)
		{
			this.CharacterController = entity.wrapper.AddComponent<CharacterController>();
		}
		this.CharacterController.height = 2f;
		this.CharacterController.radius = 0.5f;
		this.CharacterController.center = new Vector3(0f, 1.08f, 0f);
		this.CharacterController.slopeLimit = 60f;
		this.CharacterController.stepOffset = 0.4f;
		if (entity.type == Entity.Type.NPC)
		{
			this.CharacterController.name = "controller_npc_" + entity.ID.ToString();
			return;
		}
		if (entity.type == Entity.Type.Player)
		{
			this.CharacterController.name = "controller_player_" + entity.ID.ToString();
		}
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x000659E4 File Offset: 0x00063BE4
	public void Update()
	{
		if (!this.CharacterController.enabled)
		{
			return;
		}
		if (!this.IsMovementEnabled)
		{
			return;
		}
		this.MoveController();
		this.UpdateAssetController();
		if (this.asset == null)
		{
			return;
		}
		this.UpdateRotation();
		if (this.targetDeselectFrameCount == 0)
		{
			this.CheckForTargetDeselect();
		}
		this.targetDeselectFrameCount = (this.targetDeselectFrameCount + 1) % 5;
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x00065A47 File Offset: 0x00063C47
	public void LateUpdate()
	{
		if (this.asset == null || this.asset.transform == null || !this.isHumanoidSpine)
		{
			return;
		}
		this.RotateSpine();
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x00065A7C File Offset: 0x00063C7C
	public void SyncMountTypeToAnimatorController()
	{
		if (this.pac != null)
		{
			int mountingType = (int)this.pac.GetMountingType();
			this.assetAnimator.SetFloat("Mount", (float)mountingType);
		}
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x00065AB8 File Offset: 0x00063CB8
	public void SetAnimPhaseState(Entity.PhaseState phase)
	{
		if (this.entity.phaseState != Entity.PhaseState.None && this.HasAnimatorPhaseLayer(phase) && this.HasAnimatorPhaseLayer(this.entity.phaseState))
		{
			string str = "Phase";
			int num = (int)phase;
			string layerToEnable = str + num.ToString();
			string str2 = "Phase";
			num = (int)this.entity.phaseState;
			this.SwapPhaseLayers(layerToEnable, str2 + num.ToString());
		}
		this.entity.phaseState = phase;
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x00065B30 File Offset: 0x00063D30
	public bool HasAnimatorPhaseLayer(Entity.PhaseState phase)
	{
		if (this.entity.overrideAsset != null && this.entity.assetController.currentAsset != null)
		{
			Animator component = this.entity.assetController.currentAsset.GetComponent<Animator>();
			if (component != null)
			{
				if (component != null)
				{
					Animator animator = component;
					string str = "Phase";
					int num = (int)phase;
					return animator.GetLayerIndex(str + num.ToString()) != -1;
				}
				return false;
			}
		}
		if (this.assetAnimator != null)
		{
			Animator animator2 = this.assetAnimator;
			string str2 = "Phase";
			int num = (int)phase;
			return animator2.GetLayerIndex(str2 + num.ToString()) != -1;
		}
		return false;
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x00065BE0 File Offset: 0x00063DE0
	public void SwapPhaseLayers(string layerToEnable, string layerToDisable)
	{
		Animator component = this.entity.assetController.currentAsset.GetComponent<Animator>();
		if (component != null)
		{
			component.SetLayerWeight(this.assetAnimator.GetLayerIndex(layerToEnable), 1f);
			component.SetLayerWeight(this.assetAnimator.GetLayerIndex(layerToDisable), 0f);
			return;
		}
		this.assetAnimator.SetLayerWeight(this.assetAnimator.GetLayerIndex(layerToEnable), 1f);
		this.assetAnimator.SetLayerWeight(this.assetAnimator.GetLayerIndex(layerToDisable), 0f);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x00065C74 File Offset: 0x00063E74
	public int FindActivePhaseLayerIndex()
	{
		if (this.assetAnimator == null)
		{
			return -1;
		}
		for (int i = 0; i < this.assetAnimator.layerCount; i++)
		{
			if (this.assetAnimator.GetLayerName(i).ToLower().Contains("phase") && this.assetAnimator.GetLayerWeight(i) == 1f)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x00065CDC File Offset: 0x00063EDC
	public void TrySyncAnimatorPhaseLayer()
	{
		if (this.entity == Entities.Instance.me)
		{
			if (this.FindActivePhaseLayerIndex() != -1)
			{
				if (this.entity.phaseState == Entity.PhaseState.None)
				{
					Game.Instance.SendEntityPhaseChangeRequest(1);
					return;
				}
			}
			else
			{
				Game.Instance.SendEntityPhaseChangeRequest(0);
			}
		}
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x00065D28 File Offset: 0x00063F28
	public void SetAsset(GameObject _asset)
	{
		if (this.asset == _asset)
		{
			return;
		}
		this.currentAction = null;
		this.asset = _asset;
		this.assetAnimator = this.asset.GetComponent<Animator>();
		if (this.assetAnimator != null)
		{
			try
			{
				this.SubscribeStateBehaviours();
				this.SyncMountTypeToAnimatorController();
				this.TrySyncAnimatorPhaseLayer();
				this.assetAnimator.SetFloat("Offset", UnityEngine.Random.Range(0f, 1f));
				if (this.entity.visualState == Entity.State.Dead)
				{
					this.assetAnimator.Play("Death", 0, 1f);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
			}
		}
		if (this.isStandardRig)
		{
			this.boneSpine2 = this.asset.transform.Find("Root/Pelvis/Spine");
			this.boneSpine3 = this.asset.transform.Find("Root/Pelvis/Spine/Spine01");
			this.boneSpine4 = this.asset.transform.Find("Root/Pelvis/Spine/Spine01/Neck");
		}
		else
		{
			this.boneSpine2 = null;
			this.boneSpine3 = null;
			this.boneSpine4 = null;
		}
		this.customSFXPlayer = this.asset.GetComponent<SFXPlayer>();
		SFXPlayer sfxplayer = this.customSFXPlayer;
		if (sfxplayer != null)
		{
			sfxplayer.SetEntityControllerReference(this);
		}
		if (!string.IsNullOrEmpty(this.entity.SpawnAnimation))
		{
			this.assetAnimator.SetFloat("Tempo", 1f);
			this.entity.PlayAnimation(this.entity.SpawnAnimation, 0f, -1, 0f, -1f);
			SFXPlayer sfxplayer2 = this.customSFXPlayer;
			if (sfxplayer2 == null)
			{
				return;
			}
			sfxplayer2.Play(MixerTrack.TagType.TRAVELFORM, this.entity.wrapperTransform, SFXType.NotClassified, -1f, -1f, -1f, -1f, 0f);
		}
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x00065EFC File Offset: 0x000640FC
	public void SubscribeStateBehaviours()
	{
		ActionStateMachineBehaviour[] behaviours = this.assetAnimator.GetBehaviours<ActionStateMachineBehaviour>();
		for (int i = 0; i < behaviours.Length; i++)
		{
			behaviours[i].ActionCompleted += this.OnActionComplete;
		}
		SheatheCompletedBehaviour[] behaviours2 = this.assetAnimator.GetBehaviours<SheatheCompletedBehaviour>();
		for (int i = 0; i < behaviours2.Length; i++)
		{
			behaviours2[i].ActionCompleted += this.OnSheatheComplete;
		}
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x00065F68 File Offset: 0x00064168
	public void UnsubscribeStateBehaviours()
	{
		ActionStateMachineBehaviour[] behaviours = this.assetAnimator.GetBehaviours<ActionStateMachineBehaviour>();
		for (int i = 0; i < behaviours.Length; i++)
		{
			behaviours[i].ActionCompleted -= this.OnActionComplete;
		}
		SheatheCompletedBehaviour[] behaviours2 = this.assetAnimator.GetBehaviours<SheatheCompletedBehaviour>();
		for (int i = 0; i < behaviours2.Length; i++)
		{
			behaviours2[i].ActionCompleted -= this.OnSheatheComplete;
		}
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00065FD1 File Offset: 0x000641D1
	public void Close()
	{
		this.asset = null;
		this.entity = null;
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x00065FE4 File Offset: 0x000641E4
	public bool PlayAnimation(EntityAnimation entityAnim, float duration = 0f, bool isCancellableByMovement = false, float castSpeed = 1f, float tempo = -1f)
	{
		if (string.IsNullOrEmpty((entityAnim != null) ? entityAnim.name : null))
		{
			return false;
		}
		string text = entityAnim.name;
		if (this.entity.HasTravelFormEmoteOverrides())
		{
			text = this.entity.GetTravelFormEmoteOverrideState(entityAnim.name);
		}
		if (this.assetAnimator == null)
		{
			this.entity.InterruptKeyframeSpell();
			return false;
		}
		if (!this.HasAnimatorState(text, entityAnim.layer))
		{
			if (text != "SpawnForced" && text != "Instant")
			{
				Debug.LogWarning(text + " animation not found on " + this.entity.name);
			}
			this.entity.InterruptKeyframeSpell();
			return false;
		}
		if (!this.HasOverrideAnimation(text) && !this.assetAnimator.HasAnimatorState("IAmHumanBean"))
		{
			if (text != "Hit" && EntityController.loggedMissingOverrideClips.Add(this.entity.name + "|" + text))
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"No override animation clip, interrupt and continue: ",
					text,
					" on ",
					this.entity.name,
					" (further repeats for this entity/animation suppressed)"
				}), base.gameObject);
			}
			this.entity.InterruptKeyframeSpell();
		}
		if (this.currentAction != null && !entityAnim.ignorePriority && (entityAnim.priority < this.currentAction.priority || (this.currentAction.name == text && this.currentAction.name == "Hit")))
		{
			return false;
		}
		if (entityAnim.animationType != EntityAnimation.Type.SHEATHING && entityAnim.animationType != EntityAnimation.Type.UNSHEATHING)
		{
			base.CancelInvoke("CancelAction");
			this.assetAnimator.ResetTrigger("CancelAction");
		}
		this.EndTrail();
		if (castSpeed > 0f)
		{
			this.StopHitPause();
			this.combatSpeed = 1f / castSpeed;
			this.assetAnimator.SetFloat("CombatSpeed", this.combatSpeed);
		}
		if (this.skipNextCrossfade)
		{
			this.assetAnimator.Play(text);
			this.skipNextCrossfade = false;
		}
		else
		{
			this.assetAnimator.CrossFadeInFixedTime(text, entityAnim.crossfadeSpeed, entityAnim.layer, entityAnim.normalizedTime);
		}
		if (tempo > 0f)
		{
			AnimationClip[] animationClips = this.assetAnimator.runtimeAnimatorController.animationClips;
			int num = -1;
			for (int i = 0; i < animationClips.Length; i++)
			{
				if (animationClips[i].name == entityAnim.name)
				{
					num = i;
					break;
				}
			}
			if (num > -1)
			{
				float value = animationClips[num].length / tempo;
				this.assetAnimator.SetFloat("Tempo", value);
			}
		}
		if (this.currentAction != null && (this.currentAction.animationType == EntityAnimation.Type.SHEATHING || this.currentAction.animationType == EntityAnimation.Type.UNSHEATHING) && this.pac != null)
		{
			if (this.currentAction.animationType == EntityAnimation.Type.SHEATHING)
			{
				this.pac.SetWeaponsMounted(true);
			}
			else if (this.currentAction.animationType == EntityAnimation.Type.UNSHEATHING)
			{
				this.pac.SetWeaponsMounted(false);
			}
		}
		this.currentAction = entityAnim;
		this.currentAction.isCancellableByMovement = isCancellableByMovement;
		if (duration > 0.1f)
		{
			base.Invoke("CancelAction", duration);
		}
		return true;
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x00066316 File Offset: 0x00064516
	public void InterruptAnimation()
	{
		this.skipNextCrossfade = true;
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x00066320 File Offset: 0x00064520
	public void CancelAction()
	{
		this.currentAction = null;
		this.EndTrail();
		if (this.pac != null || base.TryGetComponent<PlayerAssetController>(out this.pac))
		{
			this.pac.DestroyEmoteFx();
		}
		if (this.assetAnimator != null)
		{
			this.assetAnimator.SetTrigger("CancelAction");
		}
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x00066380 File Offset: 0x00064580
	private void OnActionComplete()
	{
		if (this.entity.ID == Entities.Instance.me.ID && this.entity.stateEmote != 0 && Game.Instance.aec.HasSocket())
		{
			Game.Instance.aec.sendRequest(new RequestEmote(0));
		}
		this.entity.stateEmote = 0;
		this.currentAction = null;
		this.EndTrail();
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x000663F5 File Offset: 0x000645F5
	private void OnSheatheComplete()
	{
		if (this.currentAction != null && (this.currentAction.animationType == EntityAnimation.Type.SHEATHING || this.currentAction.animationType == EntityAnimation.Type.UNSHEATHING))
		{
			this.currentAction = null;
		}
		this.EndTrail();
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x00066428 File Offset: 0x00064628
	private void EndTrail()
	{
		if (this.entity != null && this.entity.entitySpots != null)
		{
			this.entity.entitySpots.EndTrail();
		}
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x00066458 File Offset: 0x00064658
	public void ResetAnimation()
	{
		this.verticalSpeed = 0f;
		this.ResetJump();
		this.charState = EntityController.CharState.Idle;
		if (this.assetAnimator != null)
		{
			this.assetAnimator.SetInteger("State", 0);
			this.assetAnimator.SetFloat("Speed", 1f);
			this.assetAnimator.SetFloat("CharBlend", 0f);
			this.assetAnimator.SetFloat("IdleBlend", 0f);
			this.assetAnimator.Play("Idle", 0, 0f);
		}
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x000664F1 File Offset: 0x000646F1
	private void ResetJump()
	{
		if (this.charState != EntityController.CharState.Dead)
		{
			this.charState = EntityController.CharState.Idle;
		}
		this.inAirDirection = Vector3.zero;
		this.startJumpDirection = Vector3.zero;
		this.startJumpState = MovementState.None;
		this.lastJumpState = MovementState.None;
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x00066527 File Offset: 0x00064727
	public bool IsDoingPriorityAnimation(SpellTemplate spellT)
	{
		return this.currentAction != null && this.currentAction.priority > spellT.GetAnimationPriority();
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x00066548 File Offset: 0x00064748
	public bool IsCurrentAction(string[] animLabels)
	{
		if (this.currentAction == null)
		{
			return false;
		}
		for (int i = 0; i < animLabels.Length; i++)
		{
			if (animLabels[i].Split(',', StringSplitOptions.None)[0] == this.currentAction.name)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x00066594 File Offset: 0x00064794
	private void OnEffectAdded(Effect effect)
	{
		if ((effect.template.status & Entity.StatusType.NoMovement) > Entity.StatusType.None)
		{
			string name = "Idle";
			if ((effect.template.status & Entity.StatusType.Stun) > Entity.StatusType.None && this.HasOverrideAnimation("D_Stun"))
			{
				name = "Stun";
			}
			this.PlayAnimation(EntityAnimations.Get(name), 0f, false, 1f, -1f);
		}
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x00066600 File Offset: 0x00064800
	public bool ContainsNPCStaticAnimations()
	{
		if (this.assetAnimator == null || !this.assetAnimator.isInitialized)
		{
			return true;
		}
		if (NPC.StaticAnimations.Contains(this.currentAnimName))
		{
			return true;
		}
		foreach (AnimatorClipInfo animatorClipInfo in this.assetAnimator.GetCurrentAnimatorClipInfo(0))
		{
			if (NPC.StaticAnimations.Contains(animatorClipInfo.clip.name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0006667C File Offset: 0x0006487C
	public bool IsDead()
	{
		return this.charState == EntityController.CharState.Dead;
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x00066688 File Offset: 0x00064888
	public void Die()
	{
		SFXPlayer sfxplayer = this.customSFXPlayer;
		if (sfxplayer != null)
		{
			sfxplayer.StopAllLoops();
		}
		this.charState = EntityController.CharState.Dead;
		this.StopDash();
		if (this.assetAnimator != null)
		{
			this.StopHitPause();
			this.assetAnimator.SetFloat("Speed", 1f);
			this.CancelAction();
			this.assetAnimator.SetInteger("State", (int)this.charState);
			this.assetAnimator.CrossFadeInFixedTime("Death", 0.1f);
		}
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x0006670D File Offset: 0x0006490D
	private void UpdateVerticalSpeed()
	{
		if (this.IsGrounded())
		{
			this.verticalSpeed = 0f;
		}
		this.verticalSpeed -= 20f * Time.deltaTime;
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0006673C File Offset: 0x0006493C
	private void CheckForFallDeath()
	{
		if (this.entity.isMe && this.verticalSpeed < -100f && this.entity.serverState != Entity.State.Dead && GameTime.realtimeSinceServerStartup - this.lastSelfKillTS > 10f)
		{
			Game.Instance.SendEntityKillRequest();
			this.lastSelfKillTS = GameTime.realtimeSinceServerStartup;
			ErrorReporting instance = ErrorReporting.Instance;
			string errorTitle = "Fell Through Floor";
			string friendlyMessage = "Fell Through Floor";
			string[] array = new string[6];
			array[0] = "Postion X = ";
			int num = 1;
			Vector3 position = this.entity.wrapper.transform.position;
			array[num] = position.x.ToString();
			array[2] = ", Postion Z = ";
			int num2 = 3;
			position = this.entity.wrapper.transform.position;
			array[num2] = position.z.ToString();
			array[4] = " Map Name: ";
			array[5] = Game.CurrentAreaName;
			instance.ReportError(errorTitle, friendlyMessage, string.Concat(array), null, "", null, false, null, MessageBoxWithDetails.Type.Status);
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x00066838 File Offset: 0x00064A38
	private Vector3 GetDeadMovement()
	{
		return new Vector3(0f, this.verticalSpeed, 0f) * Time.deltaTime;
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x00066859 File Offset: 0x00064A59
	private float CalculateJumpVerticalSpeed(float targetJumpHeight)
	{
		return Mathf.Sqrt(2f * targetJumpHeight * 20f);
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x00066870 File Offset: 0x00064A70
	private void OnJumped()
	{
		ClientMovementController clientMovementController = this.movementController as ClientMovementController;
		if (clientMovementController != null)
		{
			this.CheckDoubleJumpInput();
			if (!this.CanJump())
			{
				if (this.jumpBuffer <= 0f)
				{
					base.StartCoroutine(this.BufferJump());
				}
				return;
			}
			clientMovementController.BroadcastMovement(true, true, false);
		}
		this.Jump();
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x000668C4 File Offset: 0x00064AC4
	private bool CanJump()
	{
		return (this.IsGrounded() || this.jumpForgivenessLeft > 0f) && this.entity.visualState != Entity.State.Dead && !this.entity.HasStatus(Entity.StatusType.NoMovement);
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x000668FF File Offset: 0x00064AFF
	private IEnumerator BufferJump()
	{
		this.jumpBuffer = 0.2f;
		while (this.jumpBuffer > 0f)
		{
			yield return null;
			this.jumpBuffer -= Time.deltaTime;
			if (this.CanJump())
			{
				yield return null;
				this.OnJumped();
				this.jumpBuffer = 0f;
			}
		}
		yield break;
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x00066910 File Offset: 0x00064B10
	private void Jump()
	{
		this.verticalSpeed = this.CalculateJumpVerticalSpeed(1.5f);
		this.collisionFlags = CollisionFlags.None;
		this.jumpForgivenessLeft = 0f;
		this.startJumpDirection = this.playerDirection;
		this.startJumpDirection.y = 0f;
		this.startJumpState = this.movementController.State;
		this.lastJumpState = this.movementController.State;
		this.charState = EntityController.CharState.Jumping;
		if (this.assetAnimator != null)
		{
			if (this.entity.serverState != Entity.State.InCombat && this.HasAnimatorState("Flip", -1) && ArtixRandom.Range(1, 100) <= 30)
			{
				this.assetAnimator.CrossFade("Flip", 0.05f);
				return;
			}
			this.assetAnimator.CrossFade("Jump", 0.05f);
		}
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x000669E8 File Offset: 0x00064BE8
	private Vector3 GetMoveDirection()
	{
		Vector3 result = this.IsGrounded() ? this.GetGroundDirection() : this.GetJumpDirection();
		if (this.IsBlockingMovement || this.isDashing)
		{
			result.x = 0f;
			result.z = 0f;
		}
		return result;
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x00066A38 File Offset: 0x00064C38
	private Vector3 GetGroundDirection()
	{
		Vector3 vector = this.GetInputDirection();
		vector = Vector3.ClampMagnitude(vector, 1f);
		vector.y = -1f;
		return vector;
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x00066A68 File Offset: 0x00064C68
	private Vector3 GetJumpDirection()
	{
		if (this.entity.HasStatus(Entity.StatusType.NoMovement))
		{
			return Vector3.zero;
		}
		Vector3 inputDirection = this.GetInputDirection();
		if (inputDirection != Vector3.zero)
		{
			if (this.startJumpDirection == Vector3.zero)
			{
				this.inAirDirection = inputDirection * 0.5f;
			}
			else if (inputDirection != this.startJumpDirection)
			{
				this.inAirDirection += inputDirection * 10f * Time.deltaTime;
				this.inAirDirection = Vector3.ClampMagnitude(this.inAirDirection, 1.5f);
			}
		}
		Vector3 result = Vector3.ClampMagnitude(this.startJumpDirection + this.inAirDirection, 1f);
		result.y = 0f;
		this.lastJumpState = this.movementController.State;
		return result;
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x00066B4C File Offset: 0x00064D4C
	private Vector3 GetInputDirection()
	{
		Vector3 forward = base.transform.forward;
		Vector3 vector = new Vector3(forward.z, 0f, -forward.x);
		Vector3 vector2 = Vector3.zero;
		if (this.movementController.State.IsForward())
		{
			vector2 += forward;
		}
		if (this.movementController.State.IsBackward())
		{
			vector2 += -forward;
		}
		if (this.movementController.State.IsLeftStrafe())
		{
			vector2 += -vector;
		}
		if (this.movementController.State.IsRightStrafe())
		{
			vector2 += vector;
		}
		return vector2;
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x00066BF8 File Offset: 0x00064DF8
	private float GetMovementSpeed()
	{
		if (this.movementController is NPCMovementController)
		{
			return ((NPCMovementController)this.movementController).Speed;
		}
		if (!this.movementController.State.IsMoving() && this.startJumpDirection == Vector3.zero && this.inAirDirection == Vector3.zero)
		{
			return 0f;
		}
		float result;
		if (this.entity.IsInTransform)
		{
			if (this.movementController.State.IsWalking())
			{
				result = this.entity.WalkSpeed;
			}
			else
			{
				result = this.entity.RunSpeed;
			}
		}
		else if (this.movementController.State.IsWalking())
		{
			result = this.entity.WalkSpeed;
		}
		else if (this.movingBack)
		{
			result = this.entity.BackpedalSpeed;
		}
		else if (this.movingSideways)
		{
			result = this.entity.SideSpeed;
		}
		else
		{
			result = this.entity.RunSpeed;
		}
		return result;
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x0600119F RID: 4511 RVA: 0x00066CF5 File Offset: 0x00064EF5
	private bool movingBack
	{
		get
		{
			return this.movementController.State.IsBackward() || this.startJumpState.IsBackward() || this.lastJumpState.IsBackward();
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x060011A0 RID: 4512 RVA: 0x00066D24 File Offset: 0x00064F24
	private bool movingSideways
	{
		get
		{
			bool flag = (this.movementController.State.IsRightStrafe() || this.movementController.State.IsLeftStrafe()) && !this.movementController.State.IsForward();
			bool flag2 = (this.startJumpState.IsRightStrafe() || this.startJumpState.IsLeftStrafe()) && !this.startJumpState.IsForward();
			bool flag3 = (this.lastJumpState.IsRightStrafe() || this.lastJumpState.IsLeftStrafe()) && !this.lastJumpState.IsForward();
			return flag || flag2 || flag3;
		}
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x00066DC8 File Offset: 0x00064FC8
	private void RotateSpine()
	{
		if (this.asset.transform.localRotation.y == 0f)
		{
			return;
		}
		float num = this.asset.transform.localRotation.eulerAngles.y;
		num = ((num < 180f) ? num : (num - 360f));
		float num2 = num / 4f;
		if (num2 != 0f)
		{
			Quaternion rhs = Quaternion.Euler(num2, 0f, 0f);
			this.boneSpine2.transform.localRotation *= rhs;
			this.boneSpine3.transform.localRotation *= rhs;
			this.boneSpine4.transform.localRotation *= rhs;
		}
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x00066E98 File Offset: 0x00065098
	private void CheckDoubleJumpInput()
	{
		if (this.entity.overrideAsset != null)
		{
			if (Time.time - this.timeSinceLastJumpInput < 1f && !this.IsGrounded() && Time.time > this.doubleJumpToggleCooldown)
			{
				Game.Instance.SendEntityPhaseChangeRequest((this.entity.phaseState == Entity.PhaseState.Phase1) ? 2 : 1);
				this.doubleJumpToggleCooldown = Time.time + 1f;
			}
			this.timeSinceLastJumpInput = Time.time;
		}
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x00066F14 File Offset: 0x00065114
	private void MoveController()
	{
		this.UpdateVerticalSpeed();
		this.CheckForFallDeath();
		Vector3 movement = this.GetMovement();
		if (movement.magnitude > 0.001f && this.IsMoveWithinBounds(movement))
		{
			this.collisionFlags = this.CharacterController.Move(movement);
			ClientMovementController clientMovementController = this.movementController as ClientMovementController;
			if (clientMovementController != null)
			{
				this.UpdateJumpForgiveness();
				if (this.syncAfterDash)
				{
					clientMovementController.BroadcastMovement(true, false, false);
				}
			}
		}
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x00066F84 File Offset: 0x00065184
	private Vector3 GetMovement()
	{
		Vector3 result;
		if (this.entity.visualState == Entity.State.Dead || this.charState == EntityController.CharState.Dead)
		{
			result = this.GetDeadMovement();
		}
		else if (this.entity.type == Entity.Type.NPC)
		{
			result = this.GetNpcMovement();
			this.moveSpeed = this.GetMovementSpeed();
		}
		else
		{
			result = this.GetPlayerMovement();
		}
		return result;
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x00066FDC File Offset: 0x000651DC
	private Vector3 GetPlayerMovement()
	{
		if (this.entity.TargetTransform != null && Game.Instance.camController.lockedOnTarget)
		{
			Vector3 vector = this.entity.position - this.entity.TargetTransform.position;
			vector.y = 0f;
			if (vector.magnitude < 0.75f)
			{
				Game.Instance.camController.panToTarget = false;
			}
			if (!this.isDashing && this.movementController.State.IsStrafeOnly())
			{
				return this.GetCircleStrafeMovement();
			}
		}
		if (this.isDashing)
		{
			return this.GetDashMovement();
		}
		this.playerDirection = this.GetMoveDirection();
		this.moveSpeed = this.GetMovementSpeed();
		Vector3 vector2 = this.playerDirection * this.moveSpeed;
		vector2.y += this.verticalSpeed;
		vector2 *= Time.deltaTime;
		return vector2;
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x000670D0 File Offset: 0x000652D0
	private Vector3 GetCircleStrafeMovement()
	{
		this.playerDirection = this.GetMoveDirection();
		this.moveSpeed = this.GetMovementSpeed();
		float y = this.playerDirection.y;
		Vector3 vector = this.playerDirection * this.moveSpeed * Time.deltaTime;
		vector.y = 0f;
		Vector3 vector2 = this.entity.position - this.entity.TargetTransform.position;
		vector2.y = 0f;
		float magnitude = vector2.magnitude;
		float num = 6.2831855f * magnitude;
		float num2 = vector.magnitude / num * 360f;
		if (this.movementController.State.IsRightStrafe())
		{
			num2 *= -1f;
		}
		Vector3 result = Quaternion.AngleAxis(num2, Vector3.up) * vector2 - vector2;
		result.y = y;
		result.y += this.verticalSpeed * Time.deltaTime;
		return result;
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x000671D0 File Offset: 0x000653D0
	private Vector3 GetNpcMovement()
	{
		Vector3 result = default(Vector3);
		if (!this.entity.CanMove)
		{
			return result;
		}
		result = ((NPCMovementController)this.movementController).Movement;
		if (result.sqrMagnitude > 0.001f || !this.IsGrounded())
		{
			result.y = this.verticalSpeed * Time.deltaTime;
		}
		return result;
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x00067230 File Offset: 0x00065430
	public void DashToPosition(Vector3 position, float speed)
	{
		this.dashStartPosition = this.entity.position;
		this.dashEndPosition = position;
		if ((this.dashEndPosition - this.dashStartPosition).magnitude > 25f)
		{
			return;
		}
		this.dashDuration = 0f;
		this.dashTotalDuration = (this.dashEndPosition - this.dashStartPosition).magnitude / speed;
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x000672A2 File Offset: 0x000654A2
	public void StopDash()
	{
		this.dashDuration = 0f;
		this.dashTotalDuration = 0f;
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x000672BC File Offset: 0x000654BC
	private Vector3 GetDashMovement()
	{
		if (this.dashTotalDuration <= 0f)
		{
			return Vector3.zero;
		}
		float t = 1f - Mathf.Pow(1f - this.dashDuration / this.dashTotalDuration, 2f);
		Vector3 result = Vector3.Lerp(this.dashStartPosition, this.dashEndPosition, t) - this.entity.wrapperTransform.position;
		if (this.dashDuration >= this.dashTotalDuration && this.movementController is ClientMovementController)
		{
			this.syncAfterDash = true;
		}
		this.dashDuration += Time.deltaTime;
		return result;
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0006735B File Offset: 0x0006555B
	public bool IsMoveWithinBounds(Vector3 movement)
	{
		return this.IsMoveWithinBounds(movement.x, movement.y, movement.z);
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x00067378 File Offset: 0x00065578
	public bool IsMoveWithinBounds(float x, float y, float z)
	{
		return Mathf.Abs(base.transform.position.x + x) < 10000f && Mathf.Abs(base.transform.position.y + y) < 10000f && Mathf.Abs(base.transform.position.z + z) < 10000f;
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x000673E4 File Offset: 0x000655E4
	private void UpdateAssetController()
	{
		float num = 1f;
		if (this.entity.HasStatus(Entity.StatusType.Stun) && this.HasOverrideAnimation("D_Stun"))
		{
			num = 1f;
		}
		else if (this.entity.HasStatus(Entity.StatusType.StopAnimation))
		{
			num = 0f;
		}
		if (this.entity.type == Entity.Type.Player && this.verticalSpeed < -2.5f && this.charState == EntityController.CharState.Idle)
		{
			this.charState = EntityController.CharState.Falling;
		}
		if (this.IsGrounded())
		{
			this.ResetJump();
		}
		if (this.assetAnimator == null || this.entity.assetController == null)
		{
			return;
		}
		if ((this.moveSpeed > 0f || this.charState != EntityController.CharState.Idle) && this.currentAction != null && !this.currentAction.canMix && this.currentAction.isCancellableByMovement)
		{
			this.CancelAction();
		}
		if (this.moveSpeed > 0f)
		{
			if (this.movingBack)
			{
				this.assetAnimator.SetFloat("Offset", 0f);
			}
			if (this.moveSpeed < this.GetEntityRunSpeed())
			{
				num *= this.entity.WalkSpeed / 1.625f;
			}
			else
			{
				num *= this.entity.RunSpeed / 6.5f;
			}
			num /= this.asset.transform.lossyScale.y;
		}
		this.assetAnimator.SetInteger("State", (int)this.charState);
		this.assetAnimator.SetFloat("CharBlend", this.GetCharBlend(), 0f, Time.deltaTime);
		this.assetAnimator.SetFloat("IdleBlend", this.GetIdleBlend(), 0f, Time.deltaTime);
		this.assetAnimator.SetFloat("Speed", num);
		if (this.isStandardRig)
		{
			this.assetAnimator.GetFloat("MoveBlend");
			float moveBlend = this.GetMoveBlend();
			this.assetAnimator.SetFloat("MoveBlend", moveBlend, 0.05f, Time.deltaTime);
		}
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x000675E8 File Offset: 0x000657E8
	public void HitPause(float duration)
	{
		this.StopHitPause();
		this.hitPauseRoutine = this.HitPauseRoutine(duration);
		base.StartCoroutine(this.hitPauseRoutine);
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0006760A File Offset: 0x0006580A
	private void StopHitPause()
	{
		if (this.hitPauseRoutine != null)
		{
			base.StopCoroutine(this.hitPauseRoutine);
		}
		this.assetAnimator.SetFloat("CombatSpeed", this.combatSpeed);
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00067636 File Offset: 0x00065836
	private IEnumerator HitPauseRoutine(float duration)
	{
		this.combatSpeed = this.assetAnimator.GetFloat("CombatSpeed");
		this.assetAnimator.SetFloat("CombatSpeed", 0.1f);
		yield return new WaitForSeconds(duration);
		this.assetAnimator.SetFloat("CombatSpeed", this.combatSpeed);
		yield break;
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x0006764C File Offset: 0x0006584C
	private float GetCharBlend()
	{
		float value = 0f;
		if (this.moveSpeed > 0f)
		{
			value = ((this.moveSpeed < this.GetEntityRunSpeed()) ? 0.5f : 1f);
		}
		return Mathf.Clamp(value, 0.001f, 1f);
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x00067697 File Offset: 0x00065897
	private float GetIdleBlend()
	{
		if (this.entity.visualState != Entity.State.InCombat)
		{
			return 0f;
		}
		return 0.5f;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x000676B4 File Offset: 0x000658B4
	private float GetMoveBlend()
	{
		float result = 0f;
		if (this.moveSpeed > this.entity.WalkSpeed)
		{
			if (this.movingBack)
			{
				result = -1f;
			}
			else
			{
				result = 1f;
			}
		}
		else if (this.moveSpeed <= this.entity.WalkSpeed && this.moveSpeed > 0f)
		{
			if (this.movingBack)
			{
				result = -0.5f;
			}
			else
			{
				result = 0.5f;
			}
		}
		return result;
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x0006772C File Offset: 0x0006592C
	private void UpdateRotation()
	{
		if (this.entity.type == Entity.Type.Player && this.charState == EntityController.CharState.Idle)
		{
			Vector3 vector = new Vector3(this.playerDirection.x, 0f, this.playerDirection.z);
			if (this.movingBack && this.isStandardRig)
			{
				vector *= -1f;
			}
			if (vector != Vector3.zero)
			{
				Quaternion rotation = Quaternion.LookRotation(base.transform.forward, base.transform.up);
				Quaternion lhs = Quaternion.LookRotation(vector.normalized, base.transform.up);
				this.strafeRotation = lhs * Quaternion.Inverse(rotation);
			}
			else if (this.isStandardRig)
			{
				this.strafeRotation = Quaternion.identity;
			}
			Quaternion quaternion = Quaternion.Slerp(this.asset.transform.localRotation, this.strafeRotation, Time.deltaTime * 6f);
			this.asset.transform.localRotation = Quaternion.Euler(0f, quaternion.eulerAngles.y, 0f);
		}
		this.entity.position = base.transform.position;
		this.entity.rotation = base.transform.rotation;
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x0006787C File Offset: 0x00065A7C
	private void CheckForTargetDeselect()
	{
		if (this.entity == null || this.entity != Entities.Instance.me || this.entity.TargetTransform == null || (this.entity.Target != null && PartyManager.IsMember(this.entity.Target.ID)))
		{
			return;
		}
		float magnitude = (this.entity.TargetTransform.position.xz() - this.entity.position.xz()).magnitude;
		if (magnitude > Game.Max_Click_Distance + 5f)
		{
			this.entity.Target = null;
			this.entity.TargetNode = null;
			return;
		}
		if (this.movementController.IsMoving())
		{
			if (this.entity.Target != null)
			{
				if (!this.entity.Target.InCameraView() && ((magnitude > Game.Max_Click_Distance - 20f && this.entity.serverState != Entity.State.InCombat) || magnitude > Game.Max_Click_Distance - 5f))
				{
					this.entity.Target = null;
					this.entity.TargetNode = null;
					return;
				}
			}
			else if (this.entity.TargetNode != null && !this.entity.TargetNode.InCameraView() && ((magnitude > Game.Max_Click_Distance - 20f && this.entity.serverState != Entity.State.InCombat) || magnitude > Game.Max_Click_Distance - 5f))
			{
				this.entity.Target = null;
				this.entity.TargetNode = null;
			}
		}
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x00067A1C File Offset: 0x00065C1C
	public void SpinPlayer(float speed, bool grouped = false)
	{
		base.StopCoroutine("SpinningPlayer");
		if (this.originalPetTransform != null)
		{
			this.entity.petGO.transform.position = this.originalPetTransform.transform.position;
			this.entity.petGO.transform.rotation = this.originalPetTransform.transform.rotation;
			UnityEngine.Object.Destroy(this.originalPetTransform);
		}
		base.StartCoroutine(this.SpinningPlayer(speed, grouped));
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00067AA6 File Offset: 0x00065CA6
	private IEnumerator SpinningPlayer(float speed, bool grouped)
	{
		this.isSpinning = true;
		Vector3 petPivot = Vector3.zero;
		if (this.entity.petGO != null)
		{
			this.originalPetTransform = new GameObject("originalPetTransform");
			this.originalPetTransform.transform.position = this.entity.petGO.transform.position;
			this.originalPetTransform.transform.rotation = this.entity.petGO.transform.rotation;
			if (grouped)
			{
				petPivot = this.entity.wrapperTransform.position;
			}
			else
			{
				petPivot = this.entity.petGO.transform.position;
			}
		}
		while (!this.entity.moveController.IsMoving())
		{
			this.entity.wrapperTransform.Rotate(new Vector3(0f, speed * Time.deltaTime, 0f), Space.Self);
			if (this.originalPetTransform != null)
			{
				this.entity.petGO.transform.RotateAround(petPivot, Vector3.up, speed * Time.deltaTime);
			}
			Game.Instance.camController.RotateHorizontal(-speed * Time.deltaTime);
			yield return new WaitForEndOfFrame();
		}
		this.entity.petGO.transform.position = this.originalPetTransform.transform.position;
		this.entity.petGO.transform.rotation = this.originalPetTransform.transform.rotation;
		Game.Instance.camController.Reset();
		this.isSpinning = false;
		UnityEngine.Object.Destroy(this.originalPetTransform);
		yield break;
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x00067AC3 File Offset: 0x00065CC3
	public bool IsSpinning()
	{
		return this.isSpinning;
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x00067ACB File Offset: 0x00065CCB
	private float GetEntityRunSpeed()
	{
		return (this.entity.RunSpeed - this.entity.WalkSpeed) / 2f;
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x00067AEA File Offset: 0x00065CEA
	public bool IsGrounded()
	{
		return (this.collisionFlags & CollisionFlags.Below) != CollisionFlags.None || !this.CharacterController.enabled || !this.entity.CanMove;
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x00067B14 File Offset: 0x00065D14
	private void UpdateJumpForgiveness()
	{
		bool flag = (this.collisionFlags & CollisionFlags.Below) > CollisionFlags.None;
		if (this.lastGroundedState && !flag)
		{
			this.lastGroundedState = false;
			base.StartCoroutine(this.JumpForgivenessRoutine());
			return;
		}
		if (flag)
		{
			this.lastGroundedState = true;
			this.jumpForgivenessLeft = this.JumpForgivenessDuration;
		}
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00067B63 File Offset: 0x00065D63
	private IEnumerator JumpForgivenessRoutine()
	{
		while (this.jumpForgivenessLeft > 0f && !this.lastGroundedState)
		{
			yield return null;
			this.jumpForgivenessLeft -= Time.deltaTime;
		}
		yield break;
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x00067B72 File Offset: 0x00065D72
	public void UpdateOverrideAsset(EntityAsset asset)
	{
		this.overrideAssetRoutine = base.StartCoroutine(this.updateOverrideAsset(asset));
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x060011BE RID: 4542 RVA: 0x00067B87 File Offset: 0x00065D87
	// (set) Token: 0x060011BF RID: 4543 RVA: 0x00067B8F File Offset: 0x00065D8F
	public bool IsMounting { get; private set; }

	// Token: 0x060011C0 RID: 4544 RVA: 0x00067B98 File Offset: 0x00065D98
	private IEnumerator updateOverrideAsset(EntityAsset asset)
	{
		if (this.overrideAssetRoutine != null)
		{
			this.IsMounting = false;
			base.StopCoroutine(this.overrideAssetRoutine);
		}
		this.entity.overrideAsset = asset;
		this.entity.SetTravelFormEmoteOverrides(asset);
		this.entity.InterruptKeyframeSpell();
		if (this.entity.overrideAsset != null)
		{
			this.entity.isAssetTransforming = true;
		}
		if (this.entity.assetController != null)
		{
			this.entity.assetController.AssetUpdated -= this.entity.OnAssetUpdated;
			this.entity.assetController.OrbCreated -= this.entity.OnOrbCreated;
			this.entity.ClearEmoteFx();
			this.entity.SetupAssetController();
			this.entity.assetController.Load();
		}
		EntityAsset overrideAsset = this.entity.overrideAsset;
		bool flag;
		if (overrideAsset == null)
		{
			flag = false;
		}
		else
		{
			Item castItem = overrideAsset.CastItem;
			ItemType? itemType = (castItem != null) ? new ItemType?(castItem.Type) : null;
			ItemType itemType2 = ItemType.Mount;
			flag = (itemType.GetValueOrDefault() == itemType2 & itemType != null);
		}
		if (flag && this.entity.shouldShowRider)
		{
			this.IsMounting = true;
			yield return this.entity.npcAssetController.LoadRoutine;
			yield return this.entity.playerAssetController.LoadRoutine;
			yield return this.entity.npcAssetController.mountRider(this.entity.playerAssetController, this.entity.overrideAsset.CastItem);
			if (this.entity.assetController.currentAsset != null)
			{
				this.entity.assetController.currentAsset.SetActive(true);
			}
			this.IsMounting = false;
		}
		if (this.HasOverrideAnimation("SpawnForced"))
		{
			this.entity.PlayAnimation("SpawnForced", 0f, -1, 0f, -1f);
		}
		this.TrySyncAnimatorPhaseLayer();
		Action<EntityAsset> overrideAssetUpdated = this.entity.OverrideAssetUpdated;
		if (overrideAssetUpdated != null)
		{
			overrideAssetUpdated(asset);
		}
		yield break;
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x00067BAE File Offset: 0x00065DAE
	public void ToggleFaceAnimationCurveInfluenceLayer(bool toggler)
	{
		if (this.assetAnimator == null)
		{
			return;
		}
		this.assetAnimator.SetLayerWeight(this.assetAnimator.GetLayerIndex("FaceController"), (float)(toggler ? 1 : 0));
	}

	// Token: 0x04000CF1 RID: 3313
	private static readonly HashSet<string> loggedMissingOverrideClips = new HashSet<string>();

	// Token: 0x04000CF2 RID: 3314
	public bool IsMovementEnabled = true;

	// Token: 0x04000CF3 RID: 3315
	private const int Target_Deselect_Frame_Interval = 5;

	// Token: 0x04000CF4 RID: 3316
	private const float Jump_Height = 1.5f;

	// Token: 0x04000CF5 RID: 3317
	private const float Gravity = 20f;

	// Token: 0x04000CF6 RID: 3318
	private const float Jump_Buffer = 0.2f;

	// Token: 0x04000CF7 RID: 3319
	private const float MoveBlend_Damp_Time = 0.05f;

	// Token: 0x04000CF8 RID: 3320
	private const float CharBlend_Damp_Time = 0f;

	// Token: 0x04000CF9 RID: 3321
	private const float IdleBlend_Damp_Time = 0f;

	// Token: 0x04000CFA RID: 3322
	private EntityAnimation currentAction;

	// Token: 0x04000CFB RID: 3323
	private Entity entity;

	// Token: 0x04000CFC RID: 3324
	private GameObject asset;

	// Token: 0x04000CFD RID: 3325
	private Animator assetAnimator;

	// Token: 0x04000CFF RID: 3327
	private MovementController movementController;

	// Token: 0x04000D00 RID: 3328
	private PlayerAssetController pac;

	// Token: 0x04000D01 RID: 3329
	private EntityController.CharState charState;

	// Token: 0x04000D02 RID: 3330
	private Quaternion strafeRotation;

	// Token: 0x04000D03 RID: 3331
	private Transform boneSpine2;

	// Token: 0x04000D04 RID: 3332
	private Transform boneSpine3;

	// Token: 0x04000D05 RID: 3333
	private Transform boneSpine4;

	// Token: 0x04000D06 RID: 3334
	private Vector3 playerDirection = Vector3.zero;

	// Token: 0x04000D07 RID: 3335
	private Vector3 startJumpDirection = Vector3.zero;

	// Token: 0x04000D08 RID: 3336
	private Vector3 inAirDirection = Vector3.zero;

	// Token: 0x04000D09 RID: 3337
	private MovementState startJumpState;

	// Token: 0x04000D0A RID: 3338
	private MovementState lastJumpState;

	// Token: 0x04000D0B RID: 3339
	private float verticalSpeed;

	// Token: 0x04000D0C RID: 3340
	private float moveSpeed;

	// Token: 0x04000D0D RID: 3341
	private float jumpBuffer;

	// Token: 0x04000D0E RID: 3342
	private float jumpForgivenessLeft = 0.1f;

	// Token: 0x04000D0F RID: 3343
	private bool lastGroundedState = true;

	// Token: 0x04000D10 RID: 3344
	private float timeSinceLastJumpInput;

	// Token: 0x04000D11 RID: 3345
	private float doubleJumpToggleCooldown;

	// Token: 0x04000D12 RID: 3346
	private Vector3 dashStartPosition = Vector3.zero;

	// Token: 0x04000D13 RID: 3347
	private Vector3 dashEndPosition = Vector3.zero;

	// Token: 0x04000D14 RID: 3348
	private float dashDuration;

	// Token: 0x04000D15 RID: 3349
	private float dashTotalDuration;

	// Token: 0x04000D16 RID: 3350
	private bool syncAfterDash;

	// Token: 0x04000D17 RID: 3351
	private int targetDeselectFrameCount;

	// Token: 0x04000D18 RID: 3352
	private float combatSpeed = 1f;

	// Token: 0x04000D19 RID: 3353
	private IEnumerator hitPauseRoutine;

	// Token: 0x04000D1A RID: 3354
	private float lastSelfKillTS = float.MinValue;

	// Token: 0x04000D1B RID: 3355
	private CollisionFlags collisionFlags;

	// Token: 0x04000D1C RID: 3356
	private bool skipNextCrossfade;

	// Token: 0x04000D1D RID: 3357
	public SFXPlayer customSFXPlayer;

	// Token: 0x04000D1E RID: 3358
	public Transform originalParent;

	// Token: 0x04000D1F RID: 3359
	private Transform DynamicCamera;

	// Token: 0x04000D20 RID: 3360
	private bool isSpinning;

	// Token: 0x04000D21 RID: 3361
	private GameObject originalPetTransform;

	// Token: 0x04000D22 RID: 3362
	private const float POSITION_BOUND_EXTENT = 10000f;

	// Token: 0x04000D23 RID: 3363
	private Coroutine overrideAssetRoutine;

	// Token: 0x020009D8 RID: 2520
	public enum CharState
	{
		// Token: 0x04003EAC RID: 16044
		Idle,
		// Token: 0x04003EAD RID: 16045
		Jumping,
		// Token: 0x04003EAE RID: 16046
		Falling,
		// Token: 0x04003EAF RID: 16047
		Dead
	}
}
