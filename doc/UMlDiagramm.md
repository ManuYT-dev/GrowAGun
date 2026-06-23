@startuml
page 1x1
scale max 1000 height
skinparam pageMargin 10
left to right direction
skinparam classAttributeIconSize 0
skinparam backgroundColor white
skinparam nodesep 30
skinparam ranksep 80

class MonoBehaviour <<(U,#00FFFF)>> {
  Baseclass from Unity
}

class BaseBehaviour {
  + prefabID: PrefabID
}

interface IBeginDragHandler <<(I,#BBBBBB)>>
interface IDragHandler <<(I,#BBBBBB)>>
interface IDropHandler <<(I,#BBBBBB)>>
interface IEndDragHandler <<(I,#BBBBBB)>>
interface IPointerClickHandler <<(I,#BBBBBB)>>

class GameManager {
  + Awake(): void
  - HandlePauseMenu(): void
}

class GlobalVariables {
  {static} + Instance: GlobalVariables {get; set}
  + Gravity: float
  + PauseMenuName: string
  + gameManager: GameManager?
  + DefaultSpeedPlayer: float
  + DefaultSpeedSkateboard: float
  + CurrentSpeed: float
  + JumpHeight: float
  + SerializeSpawnpoints: List<SerializableVector3>
  + TPCamera: Camera
  + FPCamera: Camera
  + ItemCamera: Camera
  + ScopeCamera: Camera
  + CurrentCamera: Camera
  + scoopingGun: bool
  + CurrentSpawnIDX: int
  - skateboardUsed: bool
  + SkateboardUsed: bool {get; set}
  + AmmoReserves: Dictionary<BulletType, AmmoStack[]>
  + SelectedAmmoIndices: Dictionary<BulletType, int> {get; set}
  - _inUI: bool
  + InUI: bool {get; set}
  - _basedpi: float
  + BaseDPI: float {get; set}
  - _scopedpi: float
  + ScopeDPI: float {get; set}
  - _fov: float
  + FOV: float {get; set}
  - _spawnpoints: List<Vector3>
  + Spawnpoints: List<Vector3> {get; set}
  + Settings: JsonSerializerSettings {get; set}
  - Awake(): void
  - Start(): void
  + SetAmmoIndex(BulletType type, int targetIndex): void
  + Load(GlobalVariablesSerialize globalVariablesSerialize): void
  - InitializeAmmo(): void
}

class EventListenerCleaner {
  - Awake(): void
}

class MainMenu {
  + gameSceneName: string
  + settingsSceneName: string
  + buttonClicked: bool
  + NewGame(bool loadGame = false): void
  + Load(): void
  + Settings(): void
  + Quit(): void
}

class MasterSettingsManager {
  {static} + Instance: MasterSettingsManager {get; set}
  {static} + isRebinding: bool
  + ContentContainer: Transform
  + saveButton: Button
  + backButton: Button
  + warningPanel: GameObject
  + warningText: TextMeshProUGUI
  + confirmWarningButton: Button
  + cancelWarningButton: Button
  + sliderRowPrefab: GameObject
  + toggleRowPrefab: GameObject
  + dropdownRowPrefab: GameObject
  + headerPrefab: GameObject
  + rebindRowPrefab: GameObject
  + inputActions: InputActionAsset
  + availableResolutions: Vector2Int[]
  - REBINDS_KEY: string
  - MainSceneName: string
  - ignoredMaps: List<string> {get}
  - ignoredPlayerActions: List<string> {get}
  - pendingFOV: float
  - pendingScopeSens: float
  - pendingSens: float
  - pendingGeneral: float
  - pendingMusic: float
  - pendingSFX: float
  - pendingFullscreen: bool
  - pendingResIndex: int
  - onWarningConfirm: Action
  - onWarningCancel: Action
  - Awake(): void
  - Start(): void
  - Update(): void
  + ShowDuplicateWarning(string keyPath, string oldActionName, Action onConfirm, Action onCancel): void
  - ConfirmWarning(): void
  - CancelWarning(): void
  - GenerateSlider(string rowName, string labelText, float min, float max, float currentValue, Action<float> onValueChanged, bool wholeNumbers = true): void
  - GenerateToggle(string rowName, string labelText, bool currentValue, Action<bool> onValueChanged): void
  - GenerateDropdown(string rowName, string labelText, List<string> options, int currentIndex, Action<int> onValueChanged): void
  - GenerateGeneralSettings(): void
  - GenerateControlsMenu(): void
  + ApplyAndSaveSettings(): void
  + GoBack(): void
  + SaveUserRebinds(): void
  - LoadUserRebinds(): void
}

class PauseMenu {
  + GameSceneName: string
  + settingsSceneName: string
  + MainMenuSceneName: string
  + Continue(): void
  + Settings(): void
  + Save(): void
  + MainMenu(): void
}

class RebindUI_Row {
  + actionNameText: TextMeshProUGUI
  + primaryButton: Button
  + primaryButtonText: TextMeshProUGUI
  + secondaryButton: Button
  + secondaryButtonText: TextMeshProUGUI
  - actionToRebind: InputAction
  - rebindingOperation: InputActionRebindingExtensions.RebindingOperation
  - boundPrimaryIndex: int
  - boundSecondaryIndex: int
  + Initialize(InputAction action): void
  + InitializeComposite(InputAction action, string partName): void
  - SetupButton(int bindingIndex, Button button, TextMeshProUGUI buttonText): void
  - StartRebinding(int bindingIndex, TextMeshProUGUI buttonText): void
  - CheckForDuplicates(int bindingIndex, TextMeshProUGUI buttonText): void
  - FinishRebinding(int bindingIndex, TextMeshProUGUI buttonText): void
  + RefreshText(): void
}

class AmmoCategoryUI {
  + categoryNameText: TextMeshProUGUI
  + expandButton: Button
  + stackContainer: GameObject
  - isExpanded: bool
  - Awake(): void
  + SetupCategory(string typeName): void
  - ToggleExpand(): void
}

class AmmoSidebarManager {
  {static} + Instance: AmmoSidebarManager
  + sidebarContent: Transform
  + categoryPrefab: GameObject
  + ammoStackPrefab: GameObject
  + Awake(): void
  + RefreshAmmoSidebar(): void
}

class AmmoStackItemUI {
  + nameText: TextMeshProUGUI
  + amountText: TextMeshProUGUI
  + clickButton: Button
  - myType: BulletType
  - myIndex: int
  - Awake(): void
  + Setup(BulletType type, int index, string id, int amount, bool isSelected): void
  - OnItemClicked(): void
  + SetSelectedVisual(bool isSelected): void
}

class AudioManager {
  {static} - _songInterval: float
  {static} + SongInterval: float {get; set}
  {static} + instance: AudioManager
  - currentSongVolume: float
  - audioDatabase: AudioDataScriptable[]
  - musicSource: AudioSource
  - sfxSource: AudioSource
  - Awake(): void
  + PlaySound(string soundName): void
  + PlaySound(AudioDataScriptable sound): void
  + UpdateVolumes(): void
  - BackgroundMusicHandler(): IEnumerator
}

class ImpactScript {
  + despawnTimer: float
  - Start(): void
  - DespawnTimer(): IEnumerator
}

class AttachmentSlot {
  + acceptedType: AttachmentType
  + OnDrop(PointerEventData eventData): void
}

class DraggableItem {
  + image: Image
  + ItemAmountText: TextMeshProUGUI
  + parentAfterDrag: Transform
  + sourceSlot: DropItem {get; set}
  + sourceAttachmentSlot: AttachmentSlot
  + itemReference: Item
  + OnBeginDrag(PointerEventData eventData): void
  + OnDrag(PointerEventData eventData): void
  + OnEndDrag(PointerEventData eventData): void
  + OnPointerClick(PointerEventData eventData): void
}

class DropItem {
  + slotIndex: int
  + isHotbar: bool
  + inventoryBackend: Inventory
  + OnDrop(PointerEventData eventData): void
}

class Inventory {
  + HotbarSlots: int
  + ItemSlots: int
  + CreateInventoryLocation: bool
  + SlotPrefab: GameObject
  + HotbarUIParent: Transform
  + MainInvUIParent: Transform
  + DraggableItemPrefab: GameObject
  + HotbarUISlots: DropItem[]
  + MainInvUISlots: DropItem[]
  - _hotbar: Item[]
  - _mainInventory: Item[]
  - ItemLocation: Transform
  - _currentIDX: int
  - Instantiated: bool
  + Hotbar: Item[] {get; set}
  + MainInventory: Item[] {get; set}
  + currentIDX: int {get; set}
  + Owner: Entity {get; set}
  # Awake(): void
  # Start(): void
  + Instantiate(int HotbarSlots, int ItemSlots, GameObject slotPrefab, Transform hotbarParent, Transform mainInvParent, GameObject itemPrefab, bool CreateInventoryLocation = false): void
  + AddItem(Item newItem): void
  + TryAddHotbar(Item newItem, int slotIDX, bool dontEquip = false): bool
  + TryAddMainInv(Item newItem, int slotIDX): bool
  + TryAddItemAt(Item item, bool isHotbar, int slotIndex): bool
  - TryStackItem(Item newItem): int
  + SwapItems(bool IsHotbar1, int Slot1, Inventory inventory1, bool IsHotbar2, int Slot2, Inventory inventory2): void
  + EquipCurrentIDX(): void
  + UnEquipCurrentIDX(): void
  + DropCurrentItem(): void
  + MoveOrSwapItem(DropItem sourceUI, DropItem targetUI): void
  + RemoveItemFromSlot(bool isHotbar, int slotIndex, bool destroyItem = false): bool
  - SpawnItemUI(Transform slotParent, Item item): void
  - SetItemLocation(Item newItem): void
  - SelectSlot(InputAction.CallbackContext context): void
  - ScrollSlot(InputAction.CallbackContext context): void
  - KeyHandler(): void
  - GenerateUI(): void
}

class WeaponInfoPanel {
  {static} + Instance: WeaponInfoPanel {get; set}
  + panelContainer: GameObject
  + weaponNameText: TextMeshProUGUI
  + ammoStatsText: TextMeshProUGUI
  + opticSlot: AttachmentSlot
  + muzzleSlot: AttachmentSlot
  + magazineSlot: AttachmentSlot
  + draggableItemPrefab: GameObject
  + currentWeapon: Weapon
  - Awake(): void
  + DisplayInfo(Weapon weapon): void
  + HideInfo(): void
  - UpdateVisualSlots(Weapon weapon): void
  - ClearSlot(Transform slotTransform): void
  - SpawnAttachmentIcon(Attachment attachment, Transform parentSlot): void
}

class Bullet {
  - ImpactPrefab: GameObject
  - Mask: int
  - DamageMultiplier: float
  - Scriptable: BulletScriptable
  - QueryTrigger: QueryTriggerInteraction
  - Instantiated: bool
  - TraveledDistance: float
  - startPosition: Vector3
  - Start(): void
  - Update(): void
  + Instantiate(int mask, BulletScriptable bulletScriptable, QueryTriggerInteraction query, float damageMultiplier = 1): void
  - HandleHit(Entity enemy): void
}

class Groundseed_handler {
  {static} + Instance: Groundseed_handler {get; set}
  + Ground: LayerMask
  - Awake(): void
  + Initialize(): void
  + GetRandomPosition(int spawnarea): Vector3
  - PositionCalculation(Spawnarea_Seed area): Vector3
}

class MuzzleFlashEffect {
  + muzzleLight: Light
  + flashDuration: float
  - baseIntensity: float
  - Awake(): void
  - FadeFlash(): IEnumerator
}

class SightBehavior {
  + glassRenderer: MeshRenderer
  + scopeCamera: Camera
  + inactiveMaterial: Material
  + activeMaterial: Material
  - dynamicScopeTexture: RenderTexture
  - runtimeActiveMaterial: Material
  - Awake(): void
  - SetupDynamicTexture(): void
  + ToggleScope(bool isAiming): void
  - OnDestroy(): void
}

class CharacterControlMovement {
  - fallspeed: float
  - xRotation: float
  - moveInput: Vector2
  - CharacterController: CharacterController
  - Start(): void
  - Update(): void
  + Instantiate(bool CreateCharacterController = false): void
  - Movement(): void
  + LookAround(Vector2 lookInput): void
  - AddKeybinds(): void
  - Look(InputAction.CallbackContext context) => this.LookAround(context.ReadValue<Vector2>()): void
  - Movement(InputAction.CallbackContext context) => this.moveInput = context.ReadValue<Vector2>(): void
  - Sprint(InputAction.CallbackContext context): void
  - Jump(InputAction.CallbackContext _): void
  - Crouch(InputAction.CallbackContext context): void
}

class Water {
  - OnTriggerEnter(Collider other): void
}

class GroundSeed {
  + seedFlagPrefab: GameObject
  + spawnarea: int
  - seedFlag: SeedFlag
  - positionChanging: bool
  - _flagUp: bool
  + defaultInteractionSize: float {get; set}
  + FlagUp: bool {get; set}
  - player: Player
  - Awake(): void
  - Start(): void
  - Update(): void
  - OnTriggerEnter(Collider other): void
  - OnTriggerExit(Collider other): void
  - putFlagUp(): void
  - changePosition(): void
  - changePosition(float waitTime): IEnumerator
  + Hide(): void
  + Show(): void
}

class AmmoSellerUI {
  + bullets: List<BulletSection>
  - section: int
  - idx: int
  - showingFunds: bool
  + Player: Player
  + SelectSection(int section): void
  + SelectIndex(int idx): void
  - TryBuy(): void
  - showInsufficientFunds(float time = 3f): IEnumerator
}

class BuyerUI {
  + inventoryPlayer: Inventory
  + inventoryBuyer: Inventory
  + slotPrefab: GameObject
  + hotbarUIParent: Transform
  + mainInvUIParent: Transform
  + draggableItemPrefab: GameObject
  + PriceSum: TextMeshProUGUI
  + opened: bool
  + updated: bool
  - sellprice: int
  + player: Player
  - Awake(): void
  - Update(): void
  + Sell(): void
  + ReturnItems(bool everything): void
  - DeleteItems(Inventory inventory): void
}

class PlayerStatsHandler {
  {static} + player: Player
  {static} + Instance: PlayerStatsHandler
  - Health: float
  - XP: float
  - Money: float
  - XPPopUps: float
  - XPGained: float
  - start: bool
  - ShowingXpBar: bool
  - UIPlayerStats: GameObject
  - XPPrefab: GameObject
  - XPOverlay: GameObject
  - HealthBarBg: RectTransform
  - HealthBar: RectTransform
  - XPBarBg: RectTransform
  - XPBar: RectTransform
  - PopUpBox: Transform
  - HealthTextObj: GameObject
  - XPGainedUI: GameObject
  - XPFraction: GameObject
  - MoneyOverlay: GameObject
  - Awake(): void
  - Start(): void
  + InitStages(int stages): void
  + UpdateHP(float hp): void
  + UpdateXP(float xp, float xpgain): void
  + UpdateMoney(float money): void
  - showXPPopUp(float time = 0.5f, float xpgain = 0): IEnumerator
  - showXPbar(float time = 2f): IEnumerator
}

class UIManager {
  {static} + Instance: UIManager
  + Crosshair: GameObject
  + UiWeaponObjPrefab: GameObject
  + UIPlayerStatsPrefab: GameObject
  + UIweaponManager: UIWeaponManager
  - Awake(): void
  {static} + ShowCrosshair(bool show): void
}

class UIWeaponManager {
  + TextGunName: TextMeshProUGUI
  + TextAmmoStats: TextMeshProUGUI
  + UpdateTextDesigns(Weapon activeWeapon): void
  + SetUIVisibility(bool showUI): void
}

class NPC_Handler {
  {static} + Instance: NPC_Handler
  + Initialize(PrefabID NPCKind): void
  - Start(): void
}

MonoBehaviour <|-- BaseBehaviour
BaseBehaviour <|-- GameManager
BaseBehaviour <|-- GlobalVariables
MonoBehaviour <|-- EventListenerCleaner
BaseBehaviour <|-- MainMenu
MonoBehaviour <|-- MasterSettingsManager
BaseBehaviour <|-- PauseMenu
MonoBehaviour <|-- RebindUI_Row
MonoBehaviour <|-- AmmoCategoryUI
MonoBehaviour <|-- AmmoSidebarManager
MonoBehaviour <|-- AmmoStackItemUI
MonoBehaviour <|-- AudioManager
MonoBehaviour <|-- ImpactScript
MonoBehaviour <|-- AttachmentSlot
IDropHandler <|.. AttachmentSlot
BaseBehaviour <|-- DraggableItem
IBeginDragHandler <|.. DraggableItem
IDragHandler <|.. DraggableItem
IEndDragHandler <|.. DraggableItem
IPointerClickHandler <|.. DraggableItem
BaseBehaviour <|-- DropItem
IDropHandler <|.. DropItem
BaseBehaviour <|-- Inventory
MonoBehaviour <|-- WeaponInfoPanel
MonoBehaviour <|-- Bullet
MonoBehaviour <|-- Groundseed_handler
BaseBehaviour <|-- MuzzleFlashEffect
MonoBehaviour <|-- SightBehavior
BaseBehaviour <|-- CharacterControlMovement
BaseBehaviour <|-- Water
BaseBehaviour <|-- GroundSeed
MonoBehaviour <|-- AmmoSellerUI
MonoBehaviour <|-- BuyerUI
MonoBehaviour <|-- PlayerStatsHandler
MonoBehaviour <|-- UIManager
MonoBehaviour <|-- UIWeaponManager
MonoBehaviour <|-- NPC_Handler
@enduml

@startuml
page 1x1
scale max 1000 height
skinparam pageMargin 10
left to right direction
skinparam classAttributeIconSize 0
skinparam backgroundColor white
skinparam nodesep 30
skinparam ranksep 80

class BaseBehaviour <<(U,#00FFFF)>>

class ItemInteractor {
  + interactRange: float
  + interactableLayer: LayerMask
  - currentEntity: Entity
  - _currentItem: Interactable
  + CurrentItem: Interactable {get; set}
  - Start(): void
  - Update(): void
  - LookForItems(): void
}

class Entity {
  + Hand: Transform
  + Foot: Transform
  - whatToShoot: LayerMask
  - _currentItem: WorldItem
  - heldItemLayer: LayerMask
  - interactableLayer: LayerMask
  + CurrentItem: WorldItem {get; set}
  # _health: float
  + Health: float {get; set}
  # OnDestroy(): void {virtual}
  + HoldItem(WorldItem newItem): void
  + UnEquipItem(): void
  + DropItem(): void
  {static} + SetLayerRecursively(GameObject obj, LayerMask newLayer): void
  + TakeDamage(float damage): void {virtual}
  + Load(EntitySerialize entitySerialize): void {virtual}
  # DestroyEntity(): void {virtual}
}

class Player {
  + slotPrefab: GameObject
  + hotbarUIParent: Transform
  + mainInvUIParent: Transform
  + draggableItemPrefab: GameObject
  + Eyes: GameObject
  + inventory: Inventory
  + inInv: bool {get; set}
  - characterControlMovement: CharacterControlMovement
  - isShooting: bool
  + DeathScreen: GameObject
  + Health: float {get; set}
  - _money: float
  + Money: float {get; set}
  + CurrentASPStage: int
  - _asp: float
  + ASP: float {get; set}
  {static} - _aspStages: Dictionary<int, int>
  {static} + ASPStages: Dictionary<int, int> {get; set}
  - Awake(): void
  - Start(): void
  # Update(): void
  # OnDestroy(): void {override}
  + TakeDamage(float damage): void {override}
  # DestroyEntity(): void {override}
  + Load(EntitySerialize entitySerialize): void {override}
  + HandleInv(bool open, bool wasOpenedWithKey): void
  - OpenInv(InputAction.CallbackContext context): void
  - CloseInv(InputAction.CallbackContext context): void
  - Reload(InputAction.CallbackContext callbackContext): void
  - Primary(InputAction.CallbackContext callbackContext): void
  - Secondary(InputAction.CallbackContext callbackContext): void
  - Respawn(InputAction.CallbackContext callback): void
  - SubscribeInputs(): void
  - UnsubscribeInputs(): void
  - RespawnScreen(float time = 3f): IEnumerator
  {static} + MouseLock(bool lockMouse): void
  + UpdateHP(float ammount): void
}

class BaseNPC {
  # walkingSpeed: float
  # respawnLocation: Vector3
  # walkingPath: List<Vector3>
  + itemPrefab: PrefabID
  # currentPathIDX: int
  # Despawning: bool
  # Instantiated: bool
  # _waiting: bool
  # Waiting: bool {get; set}
  # waitingTask: Coroutine
  # agent: NavMeshAgent
  # rb: Rigidbody
  + Instantiate(Vector3 spawnPosition): void {virtual}
  + Instantiate(Vector3 spawnPosition, List<Vector3> paths): void {virtual}
  - Awake(): void
  # Start(): void {virtual}
  # Update(): void {virtual}
  # Walk(): void {virtual}
  # Wait(float Time = 5f): IEnumerator
  # Respawn(PrefabID NPC_ID, float respawnAfter = 10f): IEnumerator {virtual}
  # Despawn(): void {virtual}
}

class CivilianNPC {
  - GettingShot: bool
  - damageTask: Coroutine
  - reachedEnd: bool
  # Start(): void {override}
  - ReachedCheckpoint(): void
  - gettingShotTimer(float Time = 10f): IEnumerator
  + TakeDamage(float damage): void {override}
  # Walk(): void {override}
  # Despawn(): void {override}
  # OnDestroy(): void {override}
}

class HostileNPC {
  - shootingRange: float
  - sightRange: float
  - chaseSpeed: float
  - waitUntilReturn: float
  - currentState: AIState
  - enemyType: EnemyType
  - maxSpreadDegrees: float
  - eyePosition: GameObject
  - returningSpawn: bool
  - player: Transform
  - lastKnownPlayerPosition: Vector3
  - _hasLOS: bool
  - HasLOS: bool {get; set}
  # Start(): void {override}
  # Update(): void {override}
  - CheckLos(): void
  - HandleGuard(): void
  - HandlePatrol(): void
  - HandleChase(): void
  - HandleShooting(): void
  - HandleReturning(): void
  - TargetInShootingRange(Vector3 targetPosition, float targetRange): bool
}

class Interactable {
  # textHeightOffset: float
  + defaultInteractionSize: float
  # OptionalCollider: Collider
  - canvasObj: GameObject
  - _interactiontext: string
  # InteractionText: string {get; set}
  - ToggleInteraction: bool
  - interactor: Entity
  + Start(): void {virtual}
  # Update(): void {virtual}
  # Interact(Entity interactingEntity): void {virtual}
  # OnDestroy(): void {virtual}
  + ShowText(Entity interactor): void {virtual}
  + HideText(): void
  - UpdateUIOrientation(): void
  - HandleInput(InputAction.CallbackContext _): void
  - CreateUIPrompt(): void
}

class SeedFlag {
  - groundSeed: GroundSeed
  - seedPrefab: GameObject
  - initialized: bool
  + Initialize(GroundSeed seed): void
  # Awake(): void {virtual}
  + Start(): void {override}
  # Interact(Entity interactingEntity): void {override}
  + UpdatePosition(Vector3 position): void
  + Hide(): void
  + Show(): void
}

class Bed {
  - IDX: int
  + Start(): void {override}
  # Interact(Entity interactingEntity): void {override}
}

class BulletSeller {
  + UI: GameObject
  - capsuleCollider: SphereCollider
  + Start(): void {override}
  # Interact(Entity interactingEntity): void {override}
  - OnTriggerExit(Collider other): void
  - Close(InputAction.CallbackContext obj): void
}

class Buyer {
  - buyerUI: BuyerUI
  - _player: Player
  - player: Player {get; set}
  - playerInvOpenedBeforeInteract: bool
  - interacted: bool
  + InvUIParent: Transform
  + Start(): void {override}
  # Interact(Entity interactingEntity): void {override}
  - closeInv(bool withcollider): void
  - OnTriggerExit(Collider other): void
  - close(InputAction.CallbackContext callback): void
}

class Door {
  - scale: float
  - time: float
  - rotated: float
  - opened: bool
  - rotating: bool
  - DoorSize: Vector3
  - DoorPosition: Vector3
  + Start(): void {override}
  # Update(): void {override}
  # Interact(Entity interacting_entity): void {override}
  - UpdateDoorState(): void
}

class Medic {
  - player: Player
  + Start(): void {override}
  # Interact(Entity interactingEntity): void {override}
  - BuyHP(): void
}

class MerchantClass {
  + UIPage: GameObject
  + merchantScriptable: MerchantScriptable
  # selectedSection: int
  # buyables: Sections[]
  - showingFunds: bool
  - changePos: bool
  - inventory: Inventory?
  - capsuleCollider: SphereCollider
  - interactingPlayer: Player
  + Start(): void {override}
  # Update(): void {override}
  - OnTriggerExit(Collider other): void
  + SelectSection(int section): void
  + SelectItem(int itemslot): void
  + TryBuyItem(int itemslot): void
  # Interact(Entity interactingEntity): void {override}
  - OnClose(InputAction.CallbackContext callback): void
  - showUI(): void
  - hideUI(): void
  - ChangePosition(): IEnumerator
  - showInsufficientFunds(float time = 3f): IEnumerator
}

class WorldItem {
  + IsEquipped: bool {get; set}
  + Pickupable: bool
  # _IsOnGround: bool
  - _scriptableID: scriptableID
  + EventUpdate: Action
  + EventDestroy: Action
  + EventInteract: Action<Entity>
  + EventEquip: Action<Transform>
  + EventUnEquip: Action
  + EventPickup: Action
  + EventDrop: Action
  - _itemData: Item
  + ItemData: Item {get; set}
  + ScriptableID: scriptableID {get; set}
  + ItemOwner: Entity {get; set}
  + IsOnGround: bool {get; set}
  + Start(): void {override}
  # Update(): void {override}
  # OnDestroy(): void {override}
  + Initialize(Item itemData): void
  + CreateItemData(): void
  + LoadIntoInventory(Entity owner): void
  + Load(WorldItemSerialize worldItemSerialize): void
  + UnEquip(): void {virtual}
  + ShowText(Entity entity): void {override}
  # Interact(Entity interactingEntity): void {override}
  + Equip(Transform hand): void
  + Drop(): void
  # Hide(): void
  # Show(): void
  - TemporarilyIgnoreCollision(Collider player, Collider item): IEnumerator
  - Pickup(Entity pickupEntity): void
}

BaseBehaviour <|-- ItemInteractor
BaseBehaviour <|-- Entity
BaseBehaviour <|-- Interactable
Entity <|-- Player
Entity <|-- BaseNPC
BaseNPC <|-- CivilianNPC
BaseNPC <|-- HostileNPC
Interactable <|-- SeedFlag
Interactable <|-- Bed
Interactable <|-- BulletSeller
Interactable <|-- Buyer
Interactable <|-- Door
Interactable <|-- Medic
Interactable <|-- MerchantClass
Interactable <|-- WorldItem
@enduml

@startuml
page 1x1
scale max 1000 height
skinparam pageMargin 10
left to right direction
skinparam classAttributeIconSize 0
skinparam backgroundColor white
skinparam nodesep 30
skinparam ranksep 80

class ScriptableObject <<(U,#00FFFF)>> {
  Baseclass from Unity
}

class NoParent <<(U,#FF0000)>> {
  Classes with no Parent
}

class InputSystem_Actions <<(G,#BBBBBB)>> {
  Generated input action wrapper
  Details omitted
}

enum AIState {
  Guarding
  Patrolling
  Chasing
  Returning
  Waiting
  Shooting
}

enum Enum_PlayerPrefs {
  PlayerFOV
  ScopeSensitivity
  MouseSensitivity
  UserKeybinds
  ResolutionIndex
  General_Volume
  Music_Volume
  SFX_Volume
}

enum BulletID {
  Null
  Normal_5x56
  Premium_5x56
  Normal_9mm
  Premium_9mm
  Normal_308
  Premium_308
}

enum PrefabID {
  Null
  Cube_Seed
  MuzzleFlash
  Skateboard
  Pot_gold
  Pot_red
  Pot_blue
  Pot_hologram
  SeedDetektor
  BaseNPC
  CivilianNPC
  HostileNPC
  Glock_Seed
  Deagle_Seed
  MP5_Seed
  Ak47_Seed
  M4A4_Seed
  AWP_Seed
  Glock_Gun
  Deagle_Gun
  MP5_Gun
  AK47_Gun
  M4A4_Gun
  AWP_Gun
  RifleMagazine
  PistolMagazine
  DeagleMagazine
  MP5Magazine
  DrumMag
  MuzzleBoost
  Ground_Seed
  Optic_C
}

enum scriptableID {
  Null
  Skateboard
  SeedDetektor
  Pot_gold
  Pot_red
  Pot_blue
  Pot_hologram
  Glock_Seed
  Deagle_Seed
  MP5_Seed
  Ak47_Seed
  M4A4_Seed
  AWP_Seed
  Glock_Gun
  Deagle_Gun
  MP5_Gun
  AK47_Gun
  M4A4_Gun
  AWP_Gun
  MuzzleBoost
  Optic_A
  Optic_B
  Optic_C
  PistolMag
  MP5Mag
  RifleMag
  DeagleMag
  DrumMag
}

enum AttachmentType {
  Sight
  Muzzle
  Magazine
}

enum BulletType {
  Null
  Bullet_5x56
  Bullet_9mm
  Bullet_308
}

enum EnemyType {
  Swarm
  Smart
}

enum ItemType {
  Null
  Weapon
  Skateboard
  Pot
  SeedDetector
  Attachment
  Seed
  Magazine
}

enum VolumeType {
  SFX
  Music
}

class FileLogger <<(S,#FF7700)>> {
  {static} + filePath: string
  {static} - initiated: bool
  {static} + Init(): void
  {static} - HandleLog(string logString, string stackTrace, LogType type): void
}

class GlobalSystem <<(S,#FF7700)>> {
  {static} + Initialize(): void
  {static} - Exit(): void
}

class IDToBullet <<(S,#FF7700)>> {
  {static} - AllBullets: Dictionary<BulletID, BulletScriptable>
  {static} - AllBulletTypes: Dictionary<BulletType, BulletScriptable[]>
  {static} + Init(): void
  {static} + GetBulletByID(BulletID bulletID): BulletScriptable?
  {static} + TryGetBulletByID(BulletID bulletID, out BulletScriptable? bullet): bool
  {static} + GetBulletsByType(BulletType bulletType): BulletScriptable[]?
  {static} + TryGetBulletsByType(BulletType bulletType, out BulletScriptable[]? bullets): bool
  {static} - IDExists(BulletID bulletID): bool
  {static} - TypeExists(BulletType bulletType): bool
}

class IDToClass <<(S,#FF7700)>> {
  {static} - AllItemClasses: Dictionary<ItemType, Type>
  {static} + Init(): void
  {static} + CreateItem(scriptableID id): Item
  {static} + CreateItem(scriptableID id, WorldItem item): Item
}

class IDToPrefab <<(S,#FF7700)>> {
  {static} + AllPrefabs: Dictionary<PrefabID, GameObject> {get; set}
  {static} + Init(): void
  {static} + GetPrefab(PrefabID itemID): GameObject?
  {static} + TryGetPrefab(PrefabID itemID, out GameObject? item): bool
  {static} - IDExists(PrefabID itemID): bool
}

class IDToScriptable <<(S,#FF7700)>> {
  {static} + AllWorldItems: Dictionary<scriptableID, ItemScriptable> {get; set}
  {static} + Init(): void
  {static} + GetObject(scriptableID itemID): ItemScriptable?
  {static} + TryGetObject(scriptableID itemID, out ItemScriptable? item): bool
  {static} - IDExists(scriptableID itemID): bool
}

class InputHandler <<(S,#FF7700)>> {
  {static} + Controls: InputSystem_Actions {get; set}
  {static} + Player: InputSystem_Actions.PlayerActions {get; set}
  {static} + Items: InputSystem_Actions.ItemsActions {get; set}
  {static} + Inventory: InputSystem_Actions.InventoryActions {get; set}
  {static} + Weapons: InputSystem_Actions.WeaponActions {get; set}
  {static} + General: InputSystem_Actions.GeneralActions {get; set}
  {static} + UIActions: InputSystem_Actions.UIActions {get; set}
  {static} + Init(): void
  {static} + Enable(): void
  {static} + Disable(): void
  {static} + Reset(): void
}

class SerializableVector3 <<(T,#AAAAAA)>> {
  + z: float x, y,
  + SerializableVector3(Vector3 vector)
  + ToVector3(): Vector3
}

class SerializableQuaternion <<(T,#AAAAAA)>> {
  + w: float x, y, z,
  + SerializableQuaternion(Quaternion quat)
  + ToQuaternion(): Quaternion
}

class EntitySerialize {
  + Health: float
  + Position: SerializableVector3
  + Rotation: SerializableQuaternion
  + prefabID: PrefabID
  + EntitySerialize()
  + EntitySerialize(Entity entity)
  + UpdateValues(Entity entity): void {virtual}
}

class GlobalVariablesSerialize {
  + SkateboardUsed: bool
  + currentSpawnpoint: int
  + CurrentSpeed: float
  + AmmoReserves: Dictionary<BulletType, AmmoStack[]>
  + SelectedAmmoIndices: Dictionary<BulletType, int>
  + GlobalVariablesSerialize()
  + UpdateValues(): void
}

class PlayerSerialize {
  + CurrentASPStage: int
  + Money: float
  + ASP: float
  + dataInventory: SaveDataInventory
  + PlayerSerialize()
  + PlayerSerialize(Player player)
  + UpdateValues(Entity entity): void {override}
}

class WorldItemSerialize {
  + ScriptableID: scriptableID
  + Positon: SerializableVector3
  + Rotation: SerializableQuaternion
  + SavedItemData: Item
  + WorldItemSerialize()
  + WorldItemSerialize(WorldItem worldItem)
  + Save(WorldItem worldItem): void
  + Load(): void
}

class SaveDataEntities {
  + SaveDataEntities()
  + GatherSceneEntities(): void
  + Load(): void
}

class SaveDataPackage {
  + SavedGlobalVariables: GlobalVariablesSerialize
  + SavedEntities: SaveDataEntities
  + SavedWorldItems: SaveDataWorldItems
}

class SaveDataInventory {
  + HotbarItems: Item[]
  + MainInventoryItems: Item[]
  + SaveDataInventory()
  + GatherItems(Inventory inventory): void
  + WriteItems(Inventory inventory): void
}

class SaveDataWorldItems {
  - SceneWorldItems: WorldItem[] {get}
  + SaveDataWorldItems()
  + GatherSceneWorldItems(): void
  + Load(): void
}

class Serializer <<(S,#FF7700)>> {
  {static} + saveDirectory: string
  {static} + savePackage: SaveDataPackage
  {static} + fileName: string
  {static} + Init(): void
  {static} + Save(): void
  {static} + Load(): void
}

class StaticLoadData <<(S,#FF7700)>> {
  {static} + LoadGame: bool
}

class Spawnarea_Seed <<(T,#AAAAAA)>> {
  + Point1: Vector3
  + Point2: Vector3
  + Spawnarea_Seed(Vector3 point1, Vector3 point2)
}

class AmmoStack <<(T,#AAAAAA)>> {
  + Bullets: int
  + bulletID: BulletID
  + bulletScriptable: BulletScriptable
  + AmmoStack(int bullets, BulletID bulletID)
}

class Sections {
  + Section: List<ItemScriptable>
}

class BulletSection {
}

class AudioDataScriptable {
  + audioName: string
  + clip: AudioClip
  + VolumeType: VolumeType
  + Volume: float
}

class BedScriptable {
  + mask: LayerMask
}

class MerchantScriptable {
  - _ItemsInSections: Sections[]
  + ItemsInSections: Sections[] {get; set}
  + currentPosition: Vector3 {get; set}
  - stationary: bool
  + staytimer: float
  + NewPosition(): void
}

class ItemScriptable {
  + ScriptableID: scriptableID
  + itemType: ItemType
  + itemName: string
  + itemIcon: Sprite
  + itemPrefab: GameObject
  + maxStackSize: int
  + sellable: bool
  + Price: int
  + isStackable: bool
  + canBeDropped: bool
}

class PotScriptable {
  + mask: LayerMask
  + ignoreMask: LayerMask
}

class SeedDetektorScriptable {
  + uiPrefab: GameObject
  + circleEnabled: Sprite
  + circleDisabled: Sprite
  + activeUIInstance: GameObject
  - canvasName: string
  + CreateUI(): void
  + UpdateDotDesigns(int activeDotCount): void
  + SetUIVisibility(bool showUI): void
}

class SeedScriptables {
  + Weapon: GameObject
  + Growthtime: float
  + Color32: Color32
}

class AttachmentScriptable {
  + Type: AttachmentType
  + shootIntervalMultiplier: float
  + damageMultiplier: float
  + aimDistanceZ: float
  + scopeFOV: float
}

class BulletScriptable {
  + GainPerBatch: int
  + Price: float
  + Damage: float
  + MaxDistance: float
  + Speed: float
  + ShootSound: AudioDataScriptable
  + HitSound: AudioDataScriptable
  + bulletID: BulletID
  + bulletType: BulletType
  + bulletPrefab: GameObject
  + Shoot(Vector3 origin, Vector3 direction, int mask = Physics.DefaultRaycastLayers, QueryTriggerInteraction query = QueryTriggerInteraction.Ignore, Attachment Muzzle = null): void
}

class MagazineScriptable {
  + MaxAmmo: int
  + startingAmmo: int
  + reloadTimeMultiplier: float
  + allowedBulletType: BulletType
}

class WeaponScriptable {
  + fullAuto: bool
  + shootInterval: float
  + bulletType: BulletType
  + Flash: GameObject
  + reloadSound: AudioDataScriptable
  + emptyMagazineReload: AudioDataScriptable
  + aimDuration: float
  + defaultIronSightDistanceZ: float
  + defaultIronSightFOV: float
}

class Item {
  + ScriptableID: scriptableID
  + ItemName: string
  + MaxStackSize: int
  + Price: int
  + CanBeDropped: bool
  + IsStackable: bool
  + Amount: int {get; set}
  + ItemIcon: Sprite
  + ItemPrefab: GameObject
  + ItemInventory: Inventory
  + worldItem: WorldItem
  + UIDraggableItem: DraggableItem
  - _amount: int
  - isProperlyInitialized: bool
  # Item()
  + Item(ItemScriptable itemScriptable)
  + Item(ItemScriptable itemScriptable, WorldItem worldItem)
  - Initialize(ItemScriptable itemScriptable): void
  + CreateWorldObject(): void
  - SetValues(ItemScriptable itemScriptable): void
  + UpdateUIText(): void
  + AddAmount(int amountToAdd): int
  + SetAmount(int newAmount): void
  + RemoveAmount(int amountToRemove = 1): bool
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {virtual}
  + Delete(): void {virtual}
  # OnUpdate(): void {virtual}
  # OnDestroy(): void {virtual}
  - BindEvents(WorldItem targetWorldItem): void
}

class Placables {
  + Placed: bool
  # Placable: bool
  # placeableAreas: LayerMask
  # ignoreMask: LayerMask
  # HologramObject: GameObject
  # originalscale: Vector3
  # handScale: Vector3
  - redMaterial: Material
  - greenMaterial: Material
  # Placables()
  + Placables(ItemScriptable itemScriptable)
  + Placables(ItemScriptable itemScriptable, WorldItem worldItem)
  - Setup(): void
  + HologramPreview(): void
  + TryPlaceObject(): void
  # PlacePlaceable(WorldItem worldItem, Placables placables, Vector3 position, Transform Parent = null): void
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
  # OnUpdate(): void {override}
  # OnDestroy(): void {override}
  - PrimaryPressed(InputAction.CallbackContext callbackContext): void
}

class Pot {
  + HasSeed: bool
  + PlantedSeed: SeedClass
  # Pot()
  + Pot(ItemScriptable itemScriptable)
  + Pot(ItemScriptable itemScriptable, WorldItem worldItem)
  - Setup(ItemScriptable itemScriptable, WorldItem worldItem): void
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
}

class SeedClass {
  + Planted: bool
  - stage: int
  + CurrentTimePassed: float {get; set}
  + GrowthTime: float
  + potworlditem: WorldItem
  + potclass: Pot
  # GunPrefab: GameObject
  # seedScriptables: SeedScriptables
  - savedTimePassed: float
  - sessionStartTime: float
  - children: List<Transform>
  - growthCoroutine: Coroutine
  # SeedClass()
  + SeedClass(ItemScriptable itemScriptable)
  + SeedClass(ItemScriptable itemScriptable, WorldItem worldItem)
  - Setup(ItemScriptable itemscriptable, WorldItem worlditem): void
  + TryPlant(): void
  + GiveToPot(InputAction.CallbackContext callbackContext): void
  + Grow(): void
  + Harvest(): void
  - GrowthTick(): IEnumerator
  - StartGrowth(): void
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
}

class SeedDetektor {
  - stageIncrease: float
  - Distance: float
  - CurrentSeedLocation: Vector3
  - NearestSeed: GroundSeed
  - seedDetektorScriptable: SeedDetektorScriptable
  - _totalStages: int
  - CurrentStage: int {get}
  # SeedDetektor()
  + SeedDetektor(ItemScriptable itemScriptable)
  + SeedDetektor(ItemScriptable itemScriptable, WorldItem worldItem)
  - Setup(ItemScriptable itemScriptable): void
  # OnUpdate(): void {override}
  - FindNewSeed(): void
}

class Skateboard {
  - defaultAcceleration: float
  - maxSpeed: float
  - moving: bool
  - player: Entity
  - vector2: Vector2
  - foot: Transform
  - hand: Transform
  # Skateboard()
  + Skateboard(ItemScriptable itemScriptable)
  + Skateboard(ItemScriptable itemScriptable, WorldItem worldItem)
  - Setup(): void
  - Unequip(): void
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
  # OnUpdate(): void {override}
  # OnDestroy(): void {override}
  + UnEquip(): void
  - Movement(): void
  + PlayerInputsUseCases(): void
  - Use(): void
  - Moving(InputAction.CallbackContext callbackContext): void
  - LeftClick(InputAction.CallbackContext callbackContext): void
}

class Attachment {
  + IsEquiped: bool
  + attachmentScriptable: AttachmentScriptable
  + attachmentType: AttachmentType
  + shootIntervalMultiplier: float
  + damageMultiplier: float
  + aimDistanceZ: float
  + scopeFOV: float
  - sightBehaviour: SightBehavior
  + Attachment()
  + Attachment(AttachmentScriptable attachmentScriptable)
  + Attachment(AttachmentScriptable attachmentScriptable, WorldItem worldItem)
  - Instantiate(AttachmentScriptable attachmentScriptable): void
  + SetActiveCamera(bool active): void
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
}

class Magazine {
  + MaxAmmo: int {get; set}
  + ReloadTimeMultiplier: float {get; set}
  + CurrentBullet: BulletScriptable {get; set}
  + AllowedBulletType: BulletType {get; set}
  + AmmoLeft: int {get; set}
  + AnyAmmoLeft: bool {get}
  + MagazineFull: bool {get}
  - _ammoleft: int
  - currentBulletID: BulletID {get; set}
  + Magazine()
  + Magazine(MagazineScriptable magazineScriptable)
  + Magazine(MagazineScriptable magazineScriptable, WorldItem worldItem)
  - Instantiate(MagazineScriptable magazineScriptable): void
  + TakeBullet(): BulletScriptable?
  + TryTakeBullet(out BulletScriptable value): bool
  + Refill(int ammoAmount, BulletScriptable ammoType): int
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
}

class Weapon {
  + hitLayers: LayerMask
  - shootInterval: float
  - _chamber: BulletScriptable
  - muzzleLocation: Transform
  - scopeLocation: Transform
  - IronSightLocation: Transform
  - _chamberBulletID: BulletID
  + effectiveShootInterval: float {get}
  + chamber: BulletScriptable {get; set}
  + currentAmmoCount: int {get}
  + fullAuto: bool
  + ReadyToShot: bool
  + HeldByPlayer: bool
  + isAiming: bool {get; set}
  + AllowedAmmoType: BulletType
  + EquipedAttachments: Dictionary<AttachmentType, Attachment> {get; set}
  - hasSavedHipPosition: bool
  - lastShoot: float
  - lastSoundPlayed: float
  - hipFireLocalPosition: Vector3
  - playerHandsContainer: Transform
  - Flash: Object
  - weaponScriptable: WeaponScriptable
  - magazine: Magazine
  - cachedScopeGlass: MeshRenderer
  # Weapon()
  + Weapon(WeaponScriptable itemScriptable)
  + Weapon(WeaponScriptable itemScriptable, WorldItem worldItem)
  - Setup(WeaponScriptable weaponScriptable): void
  + Load(ItemScriptable baseData, WorldItem targetWorldItem = null): void {override}
  # OnUpdate(): void {override}
  + PlayMagEmptySound(): void
  + Shoot(Vector3 eyeOrigin, Vector3 endPosition): void
  + Shoot(Vector3 eyeOrigin, Vector3 endPosition, float spread): void
  + Reload(int availableAmmo, BulletScriptable bulletType): int
  + LoadChamber(): void
  - GunInWall(Vector3 eyeOrigin): bool
  + EquipAttachment(Attachment attachment): Attachment
  + UnequipAttachment(AttachmentType type): Attachment
  - UpdateAttachmentPanel(): void
  + ZoomIn(): void
  + ZoomOut(): void
  + UpdateAimPosition(): void
  - InitializeEvents(): void
  - Cancel(bool hideUI = false): void
  - FindAndCacheScopeGlass(): void
}

Placables <|-- Pot
Item <|-- SeedClass
Item <|-- SeedDetektor
Item <|-- Skateboard
Item <|-- Placables
Item <|-- Attachment
Attachment <|-- Magazine
Item <|-- Weapon

ScriptableObject <|-- AudioDataScriptable
ItemScriptable <|-- BedScriptable
ScriptableObject <|-- MerchantScriptable
ScriptableObject <|-- ItemScriptable
ItemScriptable <|-- PotScriptable
ItemScriptable <|-- SeedDetektorScriptable
ItemScriptable <|-- SeedScriptables
ItemScriptable <|-- AttachmentScriptable
ScriptableObject <|-- BulletScriptable
AttachmentScriptable <|-- MagazineScriptable
ItemScriptable <|-- WeaponScriptable

EntitySerialize <|-- PlayerSerialize
@enduml