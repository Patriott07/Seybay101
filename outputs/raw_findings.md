# Ringkasan Temuan Mentah — Seybay (Seybey10)

## Identitas Project
- **Nama Game**: Seybay (Repository: `Seybey10`)
- **Engine**: Unity `6000.1.7f1` (URP 2D `17.1.0`, Input System `1.14.0`, uGUI `2.0.0`, DOTween)
- **Bahasa**: C# (OOP + Unity Component / MonoBehaviour)
- **Platform Target**: PC Windows (1920x1080)
- **Build Scenes** (`ProjectSettings/EditorBuildSettings.asset`):
  - `Assets/Scenes/Game/Home.unity`, `AlphaPreDay1.unity`, `AlphaDay1.unity`, `AlphaRecapDay1.unity`, `AlphaPreDay2.unity`, `AlphaDay2.unity`, `AlphaRecapDay2.unity`, `AlphaPreDay3.unity`, `AlphaDay3.unity`, `AlphaRecapDay3.unity`
  - Plus scene eksperimental/prototype di `Assets/Scenes/Ptorotype/`, `Khabib Serius/`, `Abdi Serius/`.

## Daftar Sistem (10 Sistem Utama)
1. **Core Game & Day Flow**: `GameManager` (`Assets/Scripts/Game/GameManager.cs`), `Timer` (`Assets/Scripts/Game/Timer.cs`), `LoseCondition` (`Assets/Scripts/Game/LoseCondition.cs`), `ModeGameSwitch` (`Assets/Scripts/Game/ModeGameSwitch.cs`), `RecapDayUI` (`Assets/Scripts/Game/RecapDayUI.cs`), `DayAdvanceController` (`Assets/Scripts/Game/Home/DayAdvanceController.cs`).
2. **Narrative & Story**: `StoryManager` (`Assets/Scripts/Game/StoryManager.cs`), `TypingText` (`Assets/Scripts/UI/TypingText.cs`), `StorySchema` (`Assets/Scripts/SO/StorySchema.cs`).
3. **NPC Entrance & Procedural Appearance**: `NpcEntranceManager` (`Assets/Scripts/Game/Scene Cek Pasport/NpcEntranceManager.cs`), `ProceduralFace` (`Assets/Scripts/Game/ProceduralNPC/ProceduralFace.cs`), `FaceExpressionChanger` (`Assets/Scripts/Game/Ekspresion Changer/FaceExpresion.cs`), `FaceExpressionTrigger` (`Assets/Scripts/Game/Ekspresion Changer/FaceExpressionTrigger.cs`).
4. **Document & Stamp Inspection**: `PassportScript` (`Assets/Scripts/Game/Scene Cek Pasport/PassportScript.cs`), `TicketScript` (`Assets/Scripts/Game/Scene Cek Pasport/TicketScript.cs`), `StampHybridController` (`Assets/Scripts/Game/Scene Cek Pasport/StampHybridController.cs`), `StampItem` (`Assets/Scripts/Game/Scene Cek Pasport/StampItem.cs`), `KacaPembesar` (`Assets/Scripts/Game/Rules Bilboard/KacaPembesar.cs`).
5. **Violation & Rule System**: `DayRuleSet` (`Assets/Scripts/Game/ViolationSystem/DayRuleSet.cs`), `RuleViolation` (`Assets/Scripts/Game/ViolationSystem/RuleViolation.cs`), `ViolationSystem` (`Assets/Scripts/Game/ViolationSystem/ViolationSystem.cs`).
6. **Luggage Inspection**: `LuggageManager` (`Assets/Scripts/Game/Scene Koper/LuggageManager.cs`), `LuggageItem` (`Assets/Scripts/Game/Scene Koper/LuggageItem.cs`), `AnimasiKoperSimple` (`Assets/Scripts/Game/Scene Koper/AnimasiKoperSimple.cs`), `NpcLuggageSequence` (`Assets/Scripts/Game/Scene Koper/NpcLuggageSequence.cs`).
7. **Economy & Trust**: `EconomyManager` (`Assets/Scripts/Game/Scene Koper/EconomyManager.cs`), `HUDManager` (`Assets/Scripts/Game/HUDManager.cs`).
8. **Save & Persistence**: `SaveManager` (`Assets/Scripts/Game/SaveSystem/SaveManager.cs`), `GameSaveState` (`Assets/Scripts/Game/SaveSystem/GameSaveState.cs`).
9. **Phone, Rulebook, Camera & Counter Chat**: `PhoneManager` (`Assets/Scripts/Game/HP/Phonemanager.cs`), `BookPanelController` (`Assets/Scripts/Game/Rules Bilboard/BookPanelController.cs`), `Manager_Chat` (`Assets/Scripts/Game/Rules Bilboard/Manager_Chat.cs`), `DeskViewController` (`Assets/Scripts/Camera/DeskViewController.cs`), `InteractionLock` (`Assets/Scripts/Camera/Interactionlock.cs`).
10. **Home, Family, Shop, Menu & Audio**: `HomeInventory` (`Assets/Scripts/Game/Home/HomeInventory.cs`), `FamilyMemberView` (`Assets/Scripts/Game/Home/FamilyMemberView.cs`), `ShopInteractionController` (`Assets/Scripts/Game/Home/ShopInteractionController.cs`), `ShopCartController` (`Assets/Scripts/Game/Home/ShopCartController.cs`), `ShopManager` (`Assets/Scripts/Game/Choping/ShopManager.cs`), `AudioManager` (`Assets/Scripts/Game/AudioManager.cs`), `UIMainMenu` (`Assets/Scripts/UI/UI/UIMainMenu.cs`), `UIPauseMenu` (`Assets/Scripts/UI/UI/UIPauseMenu.cs`).

## Temuan Evaluasi Kritis (Terverifikasi di Kode)
1. **F-01 (High)**: `SaveManager.ApplyData()` (`SaveManager.cs:157-180`) mengomentari pemulihan `punish`, `trust`, dan `currentDay`, sehingga hanya `playerCash` yang dipulihkan saat load.
2. **F-02 (High)**: `GameManager.DoViolationGenerateSetup()` (`GameManager.cs:40-81`) hanya menangani `case 1..3` (jika `currentDay > 3`, `ruleSet` tetap `null` dan `ruleSet.GetRules()` memicu `NullReferenceException`), serta dipanggil **dua kali berturut-turut** di `NpcEntranceManager.AdeganNpcMasuk()` (`NpcEntranceManager.cs:92-93`).
3. **F-03 (High)**: `RuleViolation.cs` — `ExpiredPassportViolation.Apply` (`:45-48`) dan `TicketDateValid.Apply` (`:110-113`) memakai `Random.Range(1, 31)` dan `Random.Range(1, 12)` untuk `new DateTime(year, month, day)`, berisiko `ArgumentOutOfRangeException` pada bulan Februari (tgl 29/30).
4. **F-04 (High)**: `Day2RuleSet.GetRules()` (`DayRuleSet.cs:44-48`) tidak menambahkan `NewRule_Day2()`, bertentangan dengan komentarnya (`Day 2 — Inherits Day1 + Bribery`). Selain itu `StampHybridController.CheckRule()` (`StampHybridController.cs:354-389`) hanya punya `case 1` dan `case 2`, tidak mengecek `NewRule_Day3..Day9` maupun `default`.
5. **F-05 (Medium)**: `ViolationSystem` (`ViolationSystem.cs:13-106`) adalah *dead code* — tidak ada satu pun script yang memanggil `ViolationSystem.TryGenerateViolations` atau `ApplyViolationsToPassport`.
6. **F-06 (Medium)**: `LoseCondition.Start()` (`LoseCondition.cs:44`) memanggil `AudioManager.Instance.PlaySfxLose()` saat scene baru dimulai, bukan hanya saat kalah.
7. **F-07 (Medium)**: `InfoMismatchViolation.Apply()` (`RuleViolation.cs:85`) mengubah `ticket.passNumber` menjadi format ID paspor (`ART0XXXX`), padahal `StampHybridController.CekDokumen()` (`:318`) membandingkan `passport.documentNumber != ticket.idPassengerCard`.
8. **F-08 (Medium)**: `GameManager.ResetDay()` (`GameManager.cs:86`) memuat scene `"Day" + currentDay`, sedangkan nama scene aktual di `EditorBuildSettings.asset` adalah `"AlphaDay1"`, `"AlphaDay2"`, `"AlphaDay3"`.
9. **F-09 (Low)**: Duplikasi sistem Shop antara `ShopManager` (`Assets/Scripts/Game/Choping/ShopManager.cs`) dan `ShopInteractionController` + `ShopCartController` (`Assets/Scripts/Game/Home/`), serta pemakaian `FindObjectOfType` (obsolete di Unity 6) di `NpcEntranceManager.cs:283,289` dan `LuggageManager.cs:125`.
