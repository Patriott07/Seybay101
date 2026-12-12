import os
from PIL import Image, ImageDraw, ImageFont

OUT_DIR = r"D:\UnityProject\Seybey10\outputs\diagrams"
os.makedirs(OUT_DIR, exist_ok=True)

def load_font(size, bold=False, mono=False):
    candidates = []
    if mono:
        candidates = [r"C:\Windows\Fonts\consolab.ttf" if bold else r"C:\Windows\Fonts\consola.ttf"]
    elif bold:
        candidates = [r"C:\Windows\Fonts\segoeuib.ttf", r"C:\Windows\Fonts\arialbd.ttf"]
    else:
        candidates = [r"C:\Windows\Fonts\segoeui.ttf", r"C:\Windows\Fonts\arial.ttf"]
    for p in candidates:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()

FONT_TITLE = load_font(34, bold=True)
FONT_SUB = load_font(22, bold=True)
FONT_BODY = load_font(19, bold=False)
FONT_SMALL = load_font(16, bold=False)
FONT_MONO = load_font(17, mono=True)

BG = (255, 255, 255)
INK = (25, 35, 50)
MUTED = (90, 105, 125)
BLUE_FILL = (232, 242, 254)
BLUE_BORDER = (45, 105, 185)
TEAL_FILL = (230, 247, 244)
TEAL_BORDER = (25, 135, 115)
AMBER_FILL = (255, 246, 224)
AMBER_BORDER = (195, 130, 20)
RED_FILL = (253, 236, 238)
RED_BORDER = (185, 50, 60)
GRAY_FILL = (243, 245, 248)
GRAY_BORDER = (120, 130, 145)
PURPLE_FILL = (243, 236, 253)
PURPLE_BORDER = (115, 65, 175)

def draw_box(draw, x, y, w, h, title, lines, fill=BLUE_FILL, border=BLUE_BORDER, radius=14):
    draw.rounded_rectangle([x, y, x+w, y+h], radius=radius, fill=fill, outline=border, width=3)
    # Header bar
    draw.line([x, y+44, x+w, y+44], fill=border, width=2)
    bbox = draw.textbbox((0, 0), title, font=FONT_SUB)
    tw = bbox[2] - bbox[0]
    draw.text((x + (w - tw)/2, y + 10), title, fill=INK, font=FONT_SUB)
    cy = y + 54
    for ln in lines:
        draw.text((x + 14, cy), ln, fill=INK, font=FONT_SMALL)
        cy += 24

def draw_arrow(draw, x1, y1, x2, y2, label="", color=INK, dashed=False):
    if dashed:
        dx, dy = x2 - x1, y2 - y1
        dist = max(1, (dx*dx + dy*dy)**0.5)
        steps = int(dist / 14)
        for i in range(0, steps, 2):
            t1 = i / steps
            t2 = min(1.0, (i + 1) / steps)
            draw.line([x1 + dx*t1, y1 + dy*t1, x1 + dx*t2, y1 + dy*t2], fill=color, width=3)
    else:
        draw.line([x1, y1, x2, y2], fill=color, width=3)
    # Arrowhead
    import math
    angle = math.atan2(y2 - y1, x2 - x1)
    ah = 13
    p1 = (x2 - ah * math.cos(angle - 0.4), y2 - ah * math.sin(angle - 0.4))
    p2 = (x2 - ah * math.cos(angle + 0.4), y2 - ah * math.sin(angle + 0.4))
    draw.polygon([(x2, y2), p1, p2], fill=color)
    if label:
        mx, my = (x1 + x2)/2, (y1 + y2)/2
        bbox = draw.textbbox((0, 0), label, font=FONT_SMALL)
        lw, lh = bbox[2] - bbox[0], bbox[3] - bbox[1]
        draw.rectangle([mx - lw/2 - 5, my - lh/2 - 3, mx + lw/2 + 5, my + lh/2 + 3], fill=(255, 255, 255))
        draw.text((mx - lw/2, my - lh/2), label, fill=MUTED, font=FONT_SMALL)

def save_mmd(name, content):
    with open(os.path.join(OUT_DIR, f"{name}.mmd"), "w", encoding="utf-8") as f:
        f.write(content)

# 0. PENS Logo Placeholder
def make_logo():
    img = Image.new("RGB", (400, 400), BG)
    d = ImageDraw.Draw(img)
    d.ellipse([20, 20, 380, 380], fill=(15, 58, 120), outline=(230, 185, 40), width=12)
    d.ellipse([48, 48, 352, 352], fill=(255, 255, 255), outline=(15, 58, 120), width=6)
    t1 = "PENS"
    b1 = d.textbbox((0,0), t1, font=load_font(64, bold=True))
    d.text((200 - (b1[2]-b1[0])/2, 130), t1, fill=(15, 58, 120), font=load_font(64, bold=True))
    t2 = "POLITEKNIK ELEKTRONIKA\nNEGERI SURABAYA"
    d.multiline_text((200, 225), t2, fill=(15, 58, 120), font=load_font(18, bold=True), anchor="mm", align="center")
    img.save(os.path.join(OUT_DIR, "logo_pens_placeholder.png"))

# 1. System Architecture Diagram
def make_sys_arch():
    W, H = 2200, 1350
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((60, 30), "System Architecture Diagram - Seybay (Seybey10)", fill=INK, font=FONT_TITLE)
    d.text((60, 74), "Pemetaan 10 Subsistem Aktual, Singleton Managers, Event Bus (GameEvent), dan Persistensi JSON", fill=MUTED, font=FONT_BODY)

    # Top row: Narrative & Core
    draw_box(d, 60, 130, 440, 210, "Narrative & Story", ["StoryManager, TypingText", "StorySchema (SO)", "InteractionLock.Lock/Unlock"], PURPLE_FILL, PURPLE_BORDER)
    draw_box(d, 620, 130, 480, 210, "Core Game & Day Flow", ["GameManager (Singleton)", "Timer (Singleton), LoseCondition", "ModeGameSwitch, RecapDayUI"], BLUE_FILL, BLUE_BORDER)
    draw_box(d, 1220, 130, 440, 210, "Event Bus & Schema", ["GameEvent (Static Actions)", "Schema.data (PassportSchema,", "BoardingPassSchema, LuggageItemData)"], GRAY_FILL, GRAY_BORDER)
    draw_box(d, 1740, 130, 400, 210, "Audio & UI Menu", ["AudioManager (Singleton)", "UIMainMenu, UIPauseMenu", "UISettings, LanguageSetting"], GRAY_FILL, GRAY_BORDER)

    # Middle row: Inspection pipeline
    draw_box(d, 60, 460, 440, 240, "NPC & Appearance", ["NpcEntranceManager", "ProceduralFace (faceMan/Woman)", "FaceExpressionChanger"], TEAL_FILL, TEAL_BORDER)
    draw_box(d, 600, 460, 500, 240, "Document & Stamp Inspection", ["PassportScript, TicketScript", "StampHybridController, StampItem", "KacaPembesar, DeskViewController"], TEAL_FILL, TEAL_BORDER)
    draw_box(d, 1200, 460, 460, 240, "Violation & Rule Engine", ["DayRuleSet (Day1..Day10)", "RuleViolation subclasses", "ViolationSystem (Unused/Legacy)"], AMBER_FILL, AMBER_BORDER)
    draw_box(d, 1740, 460, 400, 240, "Luggage Inspection", ["LuggageManager (Singleton)", "LuggageItem, AnimasiKoperSimple", "NpcLuggageSequence"], TEAL_FILL, TEAL_BORDER)

    # Bottom row: Economy, Phone, Save, Home/Shop
    draw_box(d, 60, 860, 460, 230, "Economy & Trust", ["EconomyManager (Singleton)", "money, punish, trust (0..100)", "HUDManager.UpdateStat()"], AMBER_FILL, AMBER_BORDER)
    draw_box(d, 600, 860, 500, 230, "Phone, Rulebook & Chat", ["PhoneManager (Singleton)", "BookPanelController, Manager_Chat", "TooltipManager"], PURPLE_FILL, PURPLE_BORDER)
    draw_box(d, 1200, 860, 460, 230, "Save & Persistence", ["SaveManager (Singleton)", "GameSaveState -> game_save.json", "JsonUtility (persistentDataPath)"], RED_FILL, RED_BORDER)
    draw_box(d, 1740, 860, 400, 230, "Home, Family & Shop", ["HomeInventory, FamilyMemberView", "ShopInteractionController", "ShopCartController, ShopManager"], BLUE_FILL, BLUE_BORDER)

    # Arrows
    draw_arrow(d, 500, 235, 620, 235, "LoadScene")
    draw_arrow(d, 1100, 235, 1220, 235, "Invoke Events")
    draw_arrow(d, 860, 340, 860, 460, "DoViolation / isNpcInFront")
    draw_arrow(d, 1220, 290, 280, 460, "GameEvent", dashed=True)
    draw_arrow(d, 500, 580, 600, 580, "UsirNpc / Data")
    draw_arrow(d, 1100, 580, 1200, 580, "DayRuleSet")
    draw_arrow(d, 1100, 620, 1740, 620, "Cek Kontraband")
    draw_arrow(d, 850, 700, 290, 860, "CheckRule -> Trust/Money")
    draw_arrow(d, 850, 700, 850, 860, "TambahViolation")
    draw_arrow(d, 520, 975, 600, 975, "PicuTrustHabis")
    draw_arrow(d, 1100, 310, 1430, 860, "SaveGame()")
    draw_arrow(d, 1660, 975, 1740, 975, "Inventory/Tickets")

    img.save(os.path.join(OUT_DIR, "01_system_architecture.png"))
    save_mmd("01_system_architecture", """flowchart TB
    Story["Narrative & Story (StoryManager, TypingText)"] --> Core["Core Game & Day Flow (GameManager, Timer, LoseCondition)"]
    Core --> EventBus["GameEvent (Static Actions) & Schema.data"]
    EventBus -.-> NPC["NPC & Appearance (NpcEntranceManager, ProceduralFace)"]
    Core --> Inspection["Document & Stamp (PassportScript, TicketScript, StampHybridController)"]
    NPC --> Inspection
    Inspection --> Rules["Violation & Rule Engine (DayRuleSet, RuleViolation)"]
    Inspection --> Luggage["Luggage Inspection (LuggageManager, LuggageItem)"]
    Inspection --> Economy["Economy & Trust (EconomyManager, HUDManager)"]
    Inspection --> Phone["Phone, Rulebook & Chat (PhoneManager, BookPanelController, Manager_Chat)"]
    Economy --> Phone
    Core --> Save["Save & Persistence (SaveManager, GameSaveState)"]
    Save --> HomeShop["Home, Family & Shop (HomeInventory, FamilyMemberView, ShopCartController)"]
""")

# 2. Component Diagrams (2 focused sheets covering main systems)
def make_component_diagrams():
    # Sheet A: Inspection, Violation & Economy
    W, H = 2200, 1100
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((60, 30), "Component Diagram 1 - Sistem Inspeksi Dokumen, Koper, Pelanggaran & Ekonomi", fill=INK, font=FONT_TITLE)

    draw_box(d, 60, 120, 480, 360, "<<component>> Document Inspection", [
        "PassportScript (Singleton)",
        "  + currentData : PassportSchema",
        "  + GenerateData(), UpdateViewPassport()",
        "TicketScript (Singleton)",
        "  + currentData : BoardingPassSchema",
        "  + GenerateData(PassportSchema)",
        "StampHybridController",
        "  + LepasStempel(StampItem)",
        "  - CekDokumen(), CheckRule(bool)"
    ], TEAL_FILL, TEAL_BORDER)

    draw_box(d, 640, 120, 460, 360, "<<component>> Violation Engine", [
        "DayRuleSet (abstract)",
        "  + Day1RuleSet .. Day10RuleSet",
        "RuleViolation (abstract)",
        "  + ExpiredPassportViolation",
        "  + InfoMismatchViolation",
        "  + TicketDateValid",
        "  + NewRule_Day2, Day3, Day5, Day7, Day9",
        "ViolationSystem (static, unused)"
    ], AMBER_FILL, AMBER_BORDER)

    draw_box(d, 1200, 120, 440, 360, "<<component>> Luggage System", [
        "LuggageManager (Singleton)",
        "  + isSystemActive : bool",
        "  + GenerateBarangNPC()",
        "  + JumlahBarangTerlarangBelumDisita()",
        "  + EvaluasiInspeksi()",
        "LuggageItem",
        "  + dataBarang : LuggageItemData",
        "  + ApakahDiDalamKoper()"
    ], TEAL_FILL, TEAL_BORDER)

    draw_box(d, 1720, 120, 420, 360, "<<component>> Economy & Lose", [
        "EconomyManager (Singleton)",
        "  + money, punish, trust (0..100)",
        "  + TambahUang(), KurangiUang()",
        "  + TambahTrust(), KurangiTrust()",
        "HUDManager (Singleton)",
        "  + UpdateStat(int trust)",
        "LoseCondition (Singleton)",
        "  + CheckLoseCondition(int trust)"
    ], RED_FILL, RED_BORDER)

    draw_box(d, 60, 580, 620, 300, "<<component>> NPC & Camera Control", [
        "NpcEntranceManager: AdeganNpcMasuk(), UsirNpc(bool)",
        "ProceduralFace: ProceduralGenerateAll(), SetGender()",
        "FaceExpressionChanger: ApplyLockedExpression()",
        "ModeGameSwitch: SwitchToKoper(), SwitchToPassport()",
        "DeskViewController: Buka(), Tutup() [Camera Stack]"
    ], BLUE_FILL, BLUE_BORDER)

    draw_box(d, 780, 580, 640, 300, "<<component>> Phone, Rulebook & Chat", [
        "PhoneManager (Singleton): IsPhoneOpen, IsLockdown",
        "  + TambahViolation(), PicuTrustHabis()",
        "BookPanelController: Buka(), Tutup(), PindahBagian()",
        "Manager_Chat (Singleton): MulaiChatBaru(), ClearHistory()"
    ], PURPLE_FILL, PURPLE_BORDER)

    draw_box(d, 1520, 580, 620, 300, "<<component>> Save, Home & Shop", [
        "SaveManager (Singleton): SaveGame(), LoadSave(), ApplyData()",
        "GameSaveState: currentDay, playerCash, trust, penalty, tickets",
        "HomeInventory (Singleton): RestoreFromSave(), Consume()",
        "FamilyMemberView: ApplyItem(HomeItem)",
        "ShopInteractionController & ShopCartController"
    ], GRAY_FILL, GRAY_BORDER)

    draw_arrow(d, 540, 260, 640, 260, "Apply(Passport, Ticket)")
    draw_arrow(d, 540, 330, 1200, 330, "Cek Kontraband")
    draw_arrow(d, 1640, 260, 1720, 260, "Trust/Money")
    draw_arrow(d, 370, 580, 300, 480, "UsirNpc / Spawn")
    draw_arrow(d, 540, 430, 780, 640, "TambahViolation")
    draw_arrow(d, 1930, 480, 1830, 580, "CaptureData")

    img.save(os.path.join(OUT_DIR, "02_component_diagram_core.png"))
    save_mmd("02_component_diagram_core", """flowchart LR
    subgraph Doc["Document Inspection"]
        PassportScript
        TicketScript
        StampHybridController
    end
    subgraph Viol["Violation Engine"]
        DayRuleSet
        RuleViolation
    end
    subgraph Lug["Luggage System"]
        LuggageManager
        LuggageItem
    end
    subgraph Eco["Economy & Lose"]
        EconomyManager
        HUDManager
        LoseCondition
    end
    StampHybridController --> DayRuleSet
    StampHybridController --> LuggageManager
    StampHybridController --> EconomyManager
    EconomyManager --> HUDManager
    EconomyManager --> LoseCondition
""")

# 3. State Machine Diagram
def make_state_machine():
    W, H = 2200, 1150
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((60, 30), "State Machine Diagram - Alur Game, Mode Inspeksi & Status Stempel", fill=INK, font=FONT_TITLE)

    # Top: GameManager.GameState & Scene Flow
    draw_box(d, 80, 130, 360, 150, "Main Menu", ["UIMainMenu", "OnClickNewGame / Continue"], GRAY_FILL, GRAY_BORDER)
    draw_box(d, 540, 130, 400, 150, "PreDay (CUTSCENE)", ["GameManager.CurrentGameState", "= GameState.CUTSCENE", "StoryManager + InteractionLock"], PURPLE_FILL, PURPLE_BORDER)
    draw_box(d, 1060, 130, 440, 150, "MainDesk (PLAY)", ["GameManager.StartMyShift()", "CurrentGameState = GameState.PLAY", "Timer.isRunning = true"], BLUE_FILL, BLUE_BORDER)
    draw_box(d, 1620, 130, 460, 150, "RecapDay / Home & Shop", ["EndShiftAndLoadScene()", "SaveManager.SaveGame()", "DayAdvanceController.NextDay()"], TEAL_FILL, TEAL_BORDER)

    draw_arrow(d, 440, 205, 540, 205, "LoadGameScene")
    draw_arrow(d, 940, 205, 1060, 205, "OnPreDayAllComplete")
    draw_arrow(d, 1500, 205, 1620, 205, "Timer End + No NPC")
    draw_arrow(d, 1850, 280, 740, 280, "NextDay() -> AlphaPreDay(n+1)", dashed=True)

    # Bottom Left: ModeGameSwitch
    draw_box(d, 80, 420, 920, 300, "Sub-State: ModeGameSwitch (InspectionMode)", [
        "Passport Mode (Default): containerPassport.SetActive(true), containerKoper.SetActive(false)",
        "Koper Mode: containerKoper.SetActive(true), scriptKoper.ToggleKoper()",
        "Guard: if (!GameManager.Instance.isNpcInFront) return; (ModeGameSwitch.cs:67,86)"
    ], TEAL_FILL, TEAL_BORDER)

    # Bottom Right: Stamp & NPC Cycle
    draw_box(d, 1100, 420, 1000, 300, "Sub-State: NPC & Stamp Cycle (NpcEntranceManager + StampHybridController)", [
        "1. Idle / Spawning: dokumenSiapDiklik = false, isNpcInFront = false",
        "2. AtCounter (Ready): dokumenSiapDiklik = true, isNpcInFront = true",
        "3. Stamping (sedangDiproses = true): SiklusAnimasiKeputusan -> CheckRule()",
        "4. Departing: UsirNpc(isApprove) -> isNpcInFront = false -> SpawnAnotherNPC / EndShift"
    ], AMBER_FILL, AMBER_BORDER)

    # Lose state
    draw_box(d, 680, 820, 840, 200, "Lose State (isLoseTriggered = true)", [
        "Trigger: EconomyManager.KurangiTrust() -> trust <= 0",
        "LoseCondition.CheckLoseCondition() -> PhoneManager.PicuTrustHabis()",
        "Fallback (jika PhoneManager null): SceneManager.LoadScene(activeScene)"
    ], RED_FILL, RED_BORDER)

    draw_arrow(d, 1280, 280, 1280, 420, "SpawnNPCOnStartDay")
    draw_arrow(d, 1280, 720, 1100, 820, "trust <= 0")

    img.save(os.path.join(OUT_DIR, "03_state_machine_diagram.png"))
    save_mmd("03_state_machine_diagram", """stateDiagram-v2
    [*] --> MainMenu
    MainMenu --> PreDay_CUTSCENE : OnClickNewGame / OnClickContinue
    PreDay_CUTSCENE --> MainDesk_PLAY : OnPreDayAllComplete
    MainDesk_PLAY --> RecapDay_Home : Timer End & !isNpcInFront
    RecapDay_Home --> PreDay_CUTSCENE : DayAdvanceController.NextDay()
    MainDesk_PLAY --> LoseState : trust <= 0 (LoseCondition)
""")

# 4. Sequence Diagram 1: NPC Entrance & Violation Setup
def make_seq_1():
    W, H = 2200, 1150
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((60, 30), "Sequence Diagram 1 - Start Shift, NPC Entrance & Violation Generation", fill=INK, font=FONT_TITLE)

    actors = [
        ("NpcEntranceManager", 200),
        ("GameEvent", 580),
        ("PassportScript", 960),
        ("TicketScript", 1340),
        ("GameManager", 1720),
        ("Manager_Chat", 2020),
    ]
    for name, cx in actors:
        draw_box(d, cx-140, 110, 280, 70, name, [], BLUE_FILL, BLUE_BORDER)
        d.line([cx, 180, cx, 1050], fill=GRAY_BORDER, width=2)

    steps = [
        (230, 200, 580, "1: Invoke SpawnNPCOnStartDay(d)"),
        (310, 200, 580, "2: GenerateNewPassportData?.Invoke()"),
        (380, 580, 960, "3: GenerateData() -> currentData"),
        (450, 200, 580, "4: GenerateNewBoardingPass(passport)"),
        (520, 580, 1340, "5: GenerateData(passport) -> currentData"),
        (590, 200, 580, "6: GenerateNewNPCView?.Invoke() -> ProceduralFace"),
        (670, 200, 1720, "7: DoViolationGenerateSetup() [x2 di kode!]"),
        (750, 1720, 960, "8: rule.Apply(passport, ticket) -> UpdateView"),
        (840, 200, 1720, "9: isNpcInFront = true (setelah animasi DOTween)"),
        (920, 200, 2020, "10: MulaiChatBaru()"),
        (990, 200, 200, "11: dokumenSiapDiklik = true; SetDokumenInteractive(true)"),
    ]
    for y, x1, x2, lbl in steps:
        if x1 == x2:
            d.rectangle([x1-10, y-12, x1+10, y+12], fill=AMBER_FILL, outline=AMBER_BORDER)
            d.text((x1+20, y-10), lbl, fill=INK, font=FONT_SMALL)
        else:
            draw_arrow(d, x1, y, x2, y, lbl)

    img.save(os.path.join(OUT_DIR, "04_sequence_npc_entrance.png"))
    save_mmd("04_sequence_npc_entrance", """sequenceDiagram
    participant NEM as NpcEntranceManager
    participant GE as GameEvent
    participant PS as PassportScript
    participant TS as TicketScript
    participant GM as GameManager
    participant MC as Manager_Chat
    NEM->>GE: GenerateNewPassportData.Invoke()
    GE->>PS: GenerateData()
    NEM->>GE: GenerateNewBoardingPass.Invoke(passport)
    GE->>TS: GenerateData(passport)
    NEM->>GM: DoViolationGenerateSetup() (x2)
    GM->>PS: rule.Apply(passport, ticket)
    NEM->>GM: isNpcInFront = true
    NEM->>MC: MulaiChatBaru()
""")

# 5. Sequence Diagram 2: Stamping, CheckRule & Economy/Phone
def make_seq_2():
    W, H = 2200, 1150
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((60, 30), "Sequence Diagram 2 - Stamping, Evaluasi Aturan (CheckRule) & Sirkulasi NPC", fill=INK, font=FONT_TITLE)

    actors = [
        ("StampItem", 170),
        ("StampHybridCtrl", 530),
        ("LuggageManager", 910),
        ("EconomyManager", 1290),
        ("PhoneManager", 1670),
        ("NpcEntranceMgr", 2010),
    ]
    for name, cx in actors:
        draw_box(d, cx-140, 110, 280, 70, name, [], TEAL_FILL, TEAL_BORDER)
        d.line([cx, 180, cx, 1050], fill=GRAY_BORDER, width=2)

    steps = [
        (230, 170, 530, "1: LepasStempel(item)"),
        (310, 530, 530, "2: CekDokumen(passport, ticket, alasan)"),
        (390, 530, 910, "3: [Day 2] JumlahBarangTerlarangBelumDisita()"),
        (470, 910, 530, "4: return illegalItemsInKoper", True),
        (550, 530, 1290, "5: [Benar] TambahUang() & TambahTrust(5)"),
        (630, 530, 1290, "6: [Salah] KurangiUang() & KurangiTrust(trustHilang)"),
        (710, 530, 1670, "7: [Salah] TambahViolation(type, detail, trustHilang)"),
        (800, 530, 2010, "8: UsirNpc(isApprove)"),
        (880, 2010, 910, "9: ClearItem()"),
        (960, 2010, 2010, "10: AnimasiNpcPergi -> SpawnAnotherNPC / EndShift"),
    ]
    for item in steps:
        y, x1, x2, lbl = item[:4]
        dashed = item[4] if len(item) > 4 else False
        if x1 == x2:
            d.rectangle([x1-10, y-12, x1+10, y+12], fill=AMBER_FILL, outline=AMBER_BORDER)
            d.text((x1+20, y-10), lbl, fill=INK, font=FONT_SMALL)
        else:
            draw_arrow(d, x1, y, x2, y, lbl, dashed=dashed)

    img.save(os.path.join(OUT_DIR, "05_sequence_stamping_evaluation.png"))
    save_mmd("05_sequence_stamping_evaluation", """sequenceDiagram
    participant SI as StampItem
    participant SHC as StampHybridController
    participant LM as LuggageManager
    participant EM as EconomyManager
    participant PM as PhoneManager
    participant NEM as NpcEntranceManager
    SI->>SHC: LepasStempel(item)
    SHC->>LM: JumlahBarangTerlarangBelumDisita()
    LM-->>SHC: illegalItemsInKoper
    alt Keputusan Benar
        SHC->>EM: TambahUang() & TambahTrust(5)
    else Keputusan Salah
        SHC->>EM: KurangiUang() & KurangiTrust(trustHilang)
        SHC->>PM: TambahViolation(type, detail, trustHilang)
    end
    SHC->>NEM: UsirNpc(isApprove)
    NEM->>LM: ClearItem()
""")

# 6. Sequence Diagram 3: End Shift, Save & Lose Condition
def make_seq_3():
    W, H = 2200, 1050
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((60, 30), "Sequence Diagram 3 - End Shift, Save Game, Recap & Lose Condition", fill=INK, font=FONT_TITLE)

    actors = [
        ("Timer", 180),
        ("GameManager", 550),
        ("SaveManager", 950),
        ("RecapDayUI", 1340),
        ("EconomyManager", 1710),
        ("LoseCondition", 2030),
    ]
    for name, cx in actors:
        draw_box(d, cx-140, 110, 280, 70, name, [], AMBER_FILL, AMBER_BORDER)
        d.line([cx, 180, cx, 960], fill=GRAY_BORDER, width=2)

    steps = [
        (240, 180, 550, "1: EndTimer() -> isCanSpawnNpc = false"),
        (330, 550, 950, "2: EndShiftAndLoadScene() -> SaveGame()"),
        (410, 950, 950, "3: CaptureData() -> Write game_save.json"),
        (490, 550, 1340, "4: LoadScene(sceneNameRecapDay)"),
        (570, 1340, 950, "5: DisplayRecapData() -> LoadSave()"),
        (680, 1710, 2030, "6: [Alt Lose] KurangiTrust() -> CheckLoseCondition(trust)"),
        (770, 2030, 2030, "7: [trust <= 0] PhoneManager.PicuTrustHabis()"),
    ]
    for y, x1, x2, lbl in steps:
        if x1 == x2:
            d.rectangle([x1-10, y-12, x1+10, y+12], fill=RED_FILL, outline=RED_BORDER)
            d.text((x1+20, y-10), lbl, fill=INK, font=FONT_SMALL)
        else:
            draw_arrow(d, x1, y, x2, y, lbl)

    img.save(os.path.join(OUT_DIR, "06_sequence_endshift_lose.png"))
    save_mmd("06_sequence_endshift_lose", """sequenceDiagram
    participant T as Timer
    participant GM as GameManager
    participant SM as SaveManager
    participant R as RecapDayUI
    participant EM as EconomyManager
    participant LC as LoseCondition
    T->>GM: EndTimer() -> isCanSpawnNpc = false
    GM->>SM: SaveGame() -> game_save.json
    GM->>R: LoadScene(sceneNameRecapDay)
    R->>SM: LoadSave() & GetSaveData()
    EM->>LC: CheckLoseCondition(trust)
    LC->>LC: PhoneManager.PicuTrustHabis()
""")

if __name__ == "__main__":
    make_logo()
    make_sys_arch()
    make_component_diagrams()
    make_state_machine()
    make_seq_1()
    make_seq_2()
    make_seq_3()
    print("All diagrams generated successfully!")
