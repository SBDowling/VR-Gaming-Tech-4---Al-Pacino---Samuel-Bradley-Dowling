# Game Dev 4 – Al Pacino Character Project

A third-person character project in **Unity 6**: a custom character made in **MakeHuman**, rigged, fixed and animated in **Blender**, then brought to life in Unity with an animation state machine, a blend tree, animation events (meta channels) and a physics ragdoll.

Built for the Game Dev 4 module (Deliverables 1–3), BSc (Honours) Software Design with Virtual Reality and Gaming, TUS Midlands.

---

## Overview

| | |
|---|---|
| **Engine** | Unity 6 (6000.0.40f1), Universal Render Pipeline |
| **Base template** | Unity Starter Assets – Third Person Controller |
| **Character** | MakeHuman model (Al Pacino-style suited character), Humanoid rig |
| **Animation tools** | Blender 5.2 (custom Walking, Aiming and Jumping clips) |
| **Packages** | Input System, Cinemachine |

The Starter Assets template provides the camera rig, character controller and input setup. Everything specific to this character is built on top: the model and its fixes, the three custom animations, a custom Animator Controller with an extra aim layer, animation events, a ragdoll system, sound effects, and an extended input action.

---

## Controls

| Input | Action |
|---|---|
| **W A S D** | Move |
| **Mouse** | Look |
| **Shift** | Sprint |
| **Space** | Jump |
| **Right Mouse (hold)** | Aim |
| **R** | Toggle ragdoll on / off |
| Fall more than 4 m | Automatic ragdoll on landing |

---

## Deliverables

### Deliverable 1: Character creation and Blender preparation
| Requirement | Implementation |
|---|---|
| Create an avatar in MakeHuman | Custom Al Pacino-style character: suit, tie, shoes, hair, eyebrows, eyelashes, eyes and a handgun |
| Export as FBX | Exported from MakeHuman in FBX format with a game-engine skeleton |
| Import into Blender and prepare for rigging | Imported into Blender, armature and meshes organised, and the model prepared for rigging and weight painting |

<img width="746" height="398" alt="Al_standing_with_bones_Blender" src="https://github.com/user-attachments/assets/8e6c6731-1897-4e3f-923d-8558019b92bb" />

*Al Pacino rigged in Blender, showing the armature.*


### Deliverable 2: Unity import and animation
| Requirement | Implementation |
|---|---|
| Import the avatar into Unity with textures and materials | FBX imported with extracted textures; materials set up for URP |
| Animate with Unity's Starter Assets | Character set up as a **Humanoid** rig so the Starter Assets Third Person animations (idle, walk, run, jump) retarget onto it |
| Create multiple animations in Blender | Three custom animations: **Walking**, **Aiming** and **Jumping** |

Joints animated in each clip:

- **Walking:** thighs, shins, feet, upper arms, forearms and spine
- **Aiming:** upper arms, forearms, hands and spine
- **Jumping:** root, thighs, shins, feet, spine and arms

<img width="634" height="467" alt="Al_Standing" src="https://github.com/user-attachments/assets/11dc6b89-919e-4f0f-ac1d-d38d860dbae3" />

*Imported into Unity with textures and materials.*



https://github.com/user-attachments/assets/0c61b56b-dd98-4fc3-9d16-f4cbf54fe855


*My Walking, Aiming and Jumping animations in Blender.*


### Deliverable 3: Animation State Machines, Blend Trees, Meta Channels and Ragdoll
| Requirement | Implementation |
|---|---|
| Animation State Machine | Custom `AlPacino_Controller` with a locomotion/jump Base Layer and a separate Aim layer |
| Blend Tree | Idle → Walk → Run, blended on the `Speed` parameter, using the custom walk cycle |
| Meta Channels | Animation Events on all three custom clips (footsteps, landing, gun ready) |
| Animated → Ragdoll | Ragdoll triggered by key press or a long fall, with momentum, camera follow and a hurt sound |


https://github.com/user-attachments/assets/2032d220-4c12-4cc8-9fb0-458f865d7320

*Walking, running, jumping, aiming while moving, and the ragdoll in Unity.*

---

## Character pipeline

**MakeHuman → Blender → Unity**

1. **MakeHuman:** character created with a game-engine skeleton, suit, shoes, hair, eyebrows, eyelashes, eyes and a gun.
2. **Blender:**
   - Clothing weights transferred from the body (Data Transfer modifier, in rest pose) so the suit and shoes bend with the body
   - Hidden body faces under the suit and shoes deleted to stop skin poking through
   - Stray vertices that were weighted to a control bone were re-weighted, removing a stretched "spike" of skin
   - Feet re-parented under the shins (thigh → shin → foot) so Unity's Humanoid avatar builds correctly; foot motion re-baked so the animations are unchanged
   - Three animations created: **Walking** (in-place, looping, 22 frames), **Aiming** (44 frames) and **Jumping** (46 frames: take-off, tuck and landing)
3. **FBX export:** Apply Transform **off**, Apply Scalings **FBX Units Scale**, no leaf bones, all actions baked.
4. **Unity:**
   - Imported as a **Humanoid** rig; all required avatar bones mapped
   - Materials converted to URP Lit; eyebrows, eyelashes and hair use **Alpha Clipping** so they render as strands rather than solid cards
   - Skinned meshes set to **Update When Offscreen** so parts don't disappear when the ragdoll moves away from the original bounds

---

## Animation system

### Base Layer (full body)
```
                ┌─────────────────────────┐
   Jump ──────► │       JumpStart         │ ── exit time ──┐
                │  (custom Jumping clip)  │                │
                └─────────────────────────┘                ▼
┌──────────────────────────────┐                ┌─────────────────────┐
│     Idle Walk Run Blend      │ ◄──────────────│  back to locomotion │
│   (Blend Tree on "Speed")    │                └─────────────────────┘
└──────────────────────────────┘
        │ not grounded
        ▼
     InAir ──► JumpLand ──► Idle Walk Run Blend   (falling off ledges)
```


<img width="365" height="166" alt="Base Layer" src="https://github.com/user-attachments/assets/7486f8f7-f1ca-402f-8dc6-336354beca2d" />

*Base Layer state machine in the Animator.*


https://github.com/user-attachments/assets/ea20fe25-09fb-4990-9b80-15870ce21206

*The Animator switching states live as he moves, aims and jumps.*


### Blend Tree: Idle Walk Run Blend
| Motion | Threshold (Speed) |
|---|---|
| Idle | 0 |
| **Walking** (custom clip) | 2 |
| Run | 6 |

<img width="812" height="146" alt="Blend Tree Unity" src="https://github.com/user-attachments/assets/6227f476-c187-40c2-96ca-7af65a74b4fd" />

*Blend tree with my Walking clip between Idle and Run.*

### Aim Layer (upper body only)
- **Avatar Mask `UpperBody`**: head, torso and arms on; legs and root off
- **Blending:** Override, **Weight:** 1
- **States:** `Empty` (default) ⇄ `Aiming`
- **Parameter:** `Aiming` (Bool), true while the aim button is held

In total the controller has **6 states**: Idle Walk Run Blend, JumpStart, InAir and JumpLand on the Base Layer, and Empty and Aiming on the Aim layer.

Because the mask only covers the upper body, the character can **aim while walking, running or jumping**: the Base Layer drives the legs and the Aim layer drives the arms.

<img width="373" height="164" alt="Aim Layer" src="https://github.com/user-attachments/assets/418f35cd-f304-42d2-9674-051d7e55f0e7" />

*Aim layer: Empty ⇄ Aiming, driven by the Aiming bool.*


---

## Animation events (meta channels)

Animation Events call script functions at exact frames of a clip. They are added in the FBX's **Import Settings → Animation → Events**, and the receiving functions live on scripts attached to the same GameObject as the Animator (`PlayerArmature`).

| Clip | Frame / position | Function | Result |
|---|---|---|---|
| Walking | 0% and ~48% | `OnFootstep` | Footstep sound on each foot contact |
| Jumping | Landing frame | `OnLand` | Landing sound |
| Aiming | ~70% (frame 34) | `OnGunReady` | Magazine / reload sound when the gun is fully raised |

`OnFootstep` and `OnLand` are provided by the template's `ThirdPersonController`. `OnGunReady` is a custom function in `AimInput.cs`.

---

## Ragdoll

Built with Unity's **Ragdoll Wizard** (13 bones, 70 kg) and controlled by `SimpleRagdoll.cs`.

**How it works**
- While animated, every ragdoll Rigidbody is **kinematic** and its collider is disabled, so the Animator drives the bones.
- On trigger, the script turns the Animator, player controller and character capsule **off**, and the Rigidbodies and bone colliders **on**, so physics takes over.

**Triggers**
- **R key:** toggles ragdoll on and off
- **Fall detection:** tracks the highest point while airborne; if the drop on landing is more than `fallHeight` (4 m), the ragdoll triggers

**Extra behaviour**
- **Momentum:** the character controller's velocity is copied onto every bone, so a running or jumping character tumbles forward along the same path
- **Camera follow:** the camera target (`PlayerCameraRoot`) follows the hips during ragdoll and resets on recovery
- **Camera stability:** ragdoll bones sit on a dedicated **Ragdoll** layer that the camera's collision filter ignores, which stops the camera jerking forward
- **Knee joints:** Character Joint axes corrected so the knees hinge the right way
- **Get-up position:** on recovery, the character is moved to where the body landed
- **Hurt sound:** plays at the body's position when the ragdoll triggers

---

## Scripts

| Script | Location | Purpose |
|---|---|---|
| `SimpleRagdoll.cs` | `Assets/Scripts` | Ragdoll toggle, fall detection, momentum, camera follow, hurt sound, get-up position |
| `AimInput.cs` | `Assets/Scripts` | Sends the Aim input to the Animator; `OnGunReady()` plays the gun sound from an animation event |
| `StarterAssetsInputs.cs` | `Assets/Starter Assets/InputSystem` | Extended with an `aim` value and `OnAim()` callback |
| `StarterAssets.inputactions` | `Assets/Starter Assets/InputSystem` | New **Aim** action bound to Right Mouse (Press and Release) |

---

## Challenges and solutions

| Problem | Cause | Solution |
|---|---|---|
| Eyebrows rendered as black blocks; pink eyes | Materials not set up for URP; transparent textures drawn solid | Converted to URP Lit; Alpha Clipping on eyebrows, eyelashes and hair |
| Skin poking through the suit | Body and clothing deformed slightly differently | Transferred body weights to the suit; deleted hidden body faces |
| Stretched "spike" of skin behind the character | Vertices weighted to a control bone that doesn't move with the body | Removed that weight and copied weights from neighbouring vertices |
| Floating shoelaces | Lace vertices on the wrong bones | Transferred weights from the body to the shoes |
| "Avatar creation failed" in Unity | Feet were not children of the shins | Re-parented the feet in Blender and re-baked their animation |
| Character collapsed into a squashed lump | FBX exported with Apply Transform + FBX All scaling, making bones 100× smaller than the mesh | Re-exported with Apply Transform off and FBX Units Scale |
| Walk animation froze after one cycle | Loop Time off on the clip | Enabled Loop Time and Loop Pose in the import settings |
| Knees bent the wrong way in ragdoll | Wizard guessed the wrong joint axis for this rig | Set the Character Joint axis and twist/swing limits manually |
| Camera jerked forward when ragdolling | Camera collision treated the character's own bone colliders as obstacles | Moved bones to a Ragdoll layer excluded from the camera filter |
| Body parts disappearing during ragdoll | Skinned mesh bounds culled once the body moved away | Enabled Update When Offscreen |

---

## Project structure
```
Assets/
├── Al Pacino Textures/      Character textures and materials
├── Models/                  Al_Pacino_Rigged.fbx, UpperBody avatar mask
├── Scenes/                  Playground scene
├── Scripts/                 SimpleRagdoll.cs, AimInput.cs
├── Sounds/                  Ragdoll_Hurt.mp3, Reload.mp3
└── Starter Assets/          Unity Starter Assets (extended input actions)
```

---

## Getting started

**Requirements**
- Unity **6000.0.40f1** (Unity 6) with URP
- [Git LFS](https://git-lfs.com): models, textures and audio are stored with LFS

**Clone and open**
```bash
git lfs install
git clone https://github.com/SBDowling/VR-Gaming-Tech-4---Al-Pacino---Samuel-Bradley-Dowling.git
```
Open the folder in **Unity Hub** and load **Assets/Scenes/Playground**. The first open takes a few minutes while Unity rebuilds the Library folder.

> Downloading the repository as a ZIP from GitHub does **not** include the LFS files, so the textures, model and sounds will be missing. Clone it with Git LFS instead.

---

## Possible improvements
- Smooth "get up" animation when recovering from the ragdoll, instead of snapping back to standing
- Better foot sync between the walk cycle and movement speed
- A shooting state and hit reactions to build on the aim layer
- Footstep sounds that change with the ground surface

---

## Author
**Samuel Bradley Dowling** · [@SBDowling](https://github.com/SBDowling)
