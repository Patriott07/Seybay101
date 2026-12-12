$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.IO.Compression.FileSystem

$out = Join-Path (Get-Location) 'Docs\tasks'
$diag = Join-Path $out 'Laporan_System_Design_Seybay_diagrams'
New-Item -ItemType Directory -Force -Path $diag | Out-Null

function New-Diagram([string]$name, [string]$title, [object[]]$boxes, [object[]]$links, [int]$width=1500, [int]$height=900) {
    $bmp = New-Object Drawing.Bitmap($width,$height)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([Drawing.Color]::White)
    $titleFont = New-Object Drawing.Font('Arial',28,[Drawing.FontStyle]::Bold)
    $font = New-Object Drawing.Font('Arial',16)
    $small = New-Object Drawing.Font('Arial',13)
    $pen = New-Object Drawing.Pen([Drawing.Color]::FromArgb(60,80,100),3)
    $arrow = New-Object Drawing.Pen([Drawing.Color]::FromArgb(60,80,100),2)
    $arrow.EndCap = [Drawing.Drawing2D.LineCap]::Triangle
    $brush = New-Object Drawing.SolidBrush([Drawing.Color]::FromArgb(232,241,248))
    $accent = New-Object Drawing.SolidBrush([Drawing.Color]::FromArgb(255,244,214))
    $g.DrawString($title,$titleFont,[Drawing.Brushes]::Black,30,25)
    $rects = @{}
    foreach ($b in $boxes) {
        $r = New-Object Drawing.Rectangle([int]$b.x,[int]$b.y,[int]$b.w,[int]$b.h)
        $rects[$b.id] = $r
        $g.FillRectangle($(if ($b.accent) {$accent} else {$brush}),$r)
        $g.DrawRectangle($pen,$r)
        $lines = @($b.text -split "`n")
        $yy = $r.Y + 12
        foreach ($line in $lines) { $g.DrawString($line,$font,[Drawing.Brushes]::Black,$r.X+12,$yy); $yy += 25 }
    }
    foreach ($l in $links) {
        $a=$rects[$l.from]; $b=$rects[$l.to]
        $x1=$a.X+$a.Width/2; $y1=$a.Y+$a.Height/2; $x2=$b.X+$b.Width/2; $y2=$b.Y+$b.Height/2
        $g.DrawLine($arrow,$x1,$y1,$x2,$y2)
        if ($l.label) { $g.DrawString($l.label,$small,[Drawing.Brushes]::DarkSlateGray,(($x1+$x2)/2)-30,(($y1+$y2)/2)-20) }
    }
    $path=Join-Path $diag ($name+'.png'); $bmp.Save($path,[Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose(); $path
}

$diagrams = @()
$diagrams += New-Diagram '01_system_architecture' 'Seybay — System Architecture' @(
 @{id='scene';x=60;y=160;w=260;h=130;text="Unity Scene / Inspector`nGameObject references"},
 @{id='mgr';x=430;y=100;w=300;h=150;text="Managers`nGameManager · Timer`nSaveManager · EconomyManager";accent=$true},
 @{id='event';x=850;y=100;w=260;h=150;text="GameEvent`nstatic Action event bus"},
 @{id='play';x=430;y=390;w=300;h=160;text="Gameplay Controllers`nNpcEntranceManager`nPassportScript · TicketScript`nStampHybridController"},
 @{id='luggage';x=850;y=390;w=260;h=160;text="Luggage`nLuggageManager`nLuggageItem"},
 @{id='data';x=430;y=680;w=300;h=130;text="Schema.data`nPassportSchema · BoardingPassSchema`nNPCPassengerRuntimeData"},
 @{id='so';x=850;y=680;w=260;h=130;text="ScriptableObject`nStorySchema · DayRuleData`nPhoneContactSO"}
) @(@{from='scene';to='mgr';label='references'},@{from='mgr';to='event';label='publishes'},@{from='event';to='play';label='notifies'},@{from='play';to='luggage';label='mode'},@{from='play';to='data';label='mutates'},@{from='so';to='play';label='config'},@{from='mgr';to='data';label='save state'})
$diagrams += New-Diagram '02_inspection_components' 'Inspection System — Components' @(
 @{id='npc';x=70;y=120;w=300;h=170;text="NpcEntranceManager`nGenerate NPC / passport / view";accent=$true},
 @{id='pass';x=470;y=80;w=300;h=170;text="PassportScript`nPassportSchema + UI"},
 @{id='ticket';x=870;y=80;w=300;h=170;text="TicketScript`nBoardingPassSchema + UI"},
 @{id='switch';x=470;y=390;w=300;h=150;text="ModeGameSwitch`nPassport ↔ koper`nrequires isNpcInFront"},
 @{id='stamp';x=870;y=370;w=300;h=190;text="StampHybridController`nvalidates decision`nEconomyManager / PhoneManager"},
 @{id='lug';x=470;y=690;w=300;h=150;text="LuggageManager`nitems · weight · contraband"},
 @{id='economy';x=870;y=690;w=300;h=150;text="EconomyManager`nmoney · punish · trust"}
) @(@{from='npc';to='pass';label='event'},@{from='pass';to='ticket';label='passport'},@{from='pass';to='switch';label='mode'},@{from='switch';to='lug';label='OnKoper'},@{from='ticket';to='stamp';label='decision'},@{from='lug';to='stamp';label='evaluation'},@{from='stamp';to='economy';label='reward/penalty'})
$diagrams += New-Diagram '03_persistence_components' 'State and Persistence Components' @(
 @{id='save';x=70;y=140;w=320;h=180;text="SaveManager`nJSON game_save.json`nCaptureData / ApplyData";accent=$true},
 @{id='state';x=520;y=140;w=320;h=180;text="GameSaveState`nday · cash · penalty · trust`nticket flags · inventory"},
 @{id='eco';x=970;y=140;w=320;h=180;text="EconomyManager`nmoney · punish · trust"},
 @{id='recap';x=300;y=500;w=320;h=170;text="RecapDayUI`nreads save and displays totals"},
 @{id='shop';x=750;y=500;w=320;h=170;text="ShopManager`nspend / PurchaseTicket`nAdvanceDay"}
) @(@{from='save';to='state';label='serialize'},@{from='state';to='eco';label='partial apply'},@{from='save';to='recap';label='LoadSave'},@{from='eco';to='save';label='capture'},@{from='shop';to='save';label='save'},@{from='shop';to='eco';label='spend/reset'})
$diagrams += New-Diagram '04_game_state_machine' 'Game Flow State Machine' @(
 @{id='home';x=80;y=300;w=220;h=120;text='Home / Menu';accent=$true},
 @{id='story';x=390;y=300;w=260;h=120;text='Pre-day Story`nTypingText'},
 @{id='shift';x=750;y=300;w=230;h=120;text='Shift / PLAY'},
 @{id='recap';x=1080;y=180;w=230;h=120;text='Recap'},
 @{id='shop';x=1080;y=450;w=230;h=120;text='Shop / next day'},
 @{id='lose';x=750;y=650;w=230;h=120;text='Lose overlay / restart'}
) @(@{from='home';to='story';label='load scene'},@{from='story';to='shift';label='complete'},@{from='shift';to='recap';label='Timer.EndTimer'},@{from='recap';to='shop';label='continue'},@{from='shop';to='story';label='AdvanceDay'},@{from='shift';to='lose';label='trust <= 0'},@{from='lose';to='shift';label='restart'})
$diagrams += New-Diagram '05_sequence_start' 'Sequence — Start to First NPC' @(
 @{id='player';x=60;y=140;w=230;h=120;text='Player'}, @{id='menu';x=390;y=140;w=230;h=120;text='UIMainMenu / MenuManager'}, @{id='story';x=720;y=140;w=230;h=120;text='StoryManager / TypingText'}, @{id='game';x=1050;y=140;w=230;h=120;text='GameManager'}, @{id='npc';x=720;y=450;w=230;h=120;text='NpcEntranceManager'}, @{id='docs';x=1050;y=450;w=230;h=120;text='PassportScript / TicketScript'}
) @(@{from='player';to='menu';label='Play'},@{from='menu';to='story';label='Load scene'},@{from='story';to='game';label='complete'},@{from='game';to='npc';label='spawn event'},@{from='npc';to='docs';label='Generate events'})
$diagrams += New-Diagram '06_sequence_inspection' 'Sequence — Inspect, Stamp, Economy' @(
 @{id='player';x=60;y=140;w=230;h=120;text='Player'}, @{id='mode';x=390;y=140;w=230;h=120;text='ModeGameSwitch'}, @{id='lug';x=720;y=140;w=230;h=120;text='LuggageManager'}, @{id='stamp';x=1050;y=140;w=230;h=120;text='StampHybridController'}, @{id='eco';x=720;y=470;w=230;h=120;text='EconomyManager'}, @{id='phone';x=1050;y=470;w=230;h=120;text='PhoneManager'}
) @(@{from='player';to='mode';label='toggle'},@{from='mode';to='lug';label='OnKoperIsEnable'},@{from='player';to='lug';label='drag / evaluate'},@{from='lug';to='stamp';label='result'},@{from='stamp';to='eco';label='reward / penalty'},@{from='stamp';to='phone';label='violation log'})
$diagrams += New-Diagram '07_sequence_day_end' 'Sequence — Timer End to Next Day' @(
 @{id='timer';x=70;y=150;w=240;h=120;text='Timer'}, @{id='gm';x=420;y=150;w=240;h=120;text='GameManager'}, @{id='save';x=770;y=150;w=240;h=120;text='SaveManager'}, @{id='recap';x=1120;y=150;w=240;h=120;text='RecapDayUI'}, @{id='shop';x=770;y=500;w=240;h=120;text='ShopManager'}, @{id='scene';x=1120;y=500;w=240;h=120;text='Next scene'}
) @(@{from='timer';to='gm';label='EndTimer'},@{from='gm';to='save';label='SaveGame'},@{from='gm';to='recap';label='load recap'},@{from='recap';to='shop';label='display'},@{from='shop';to='save';label='AdvanceDay / Save'},@{from='shop';to='scene';label='LoadScene'})

function X([string]$s) { [System.Security.SecurityElement]::Escape($s) }
function Run([string]$s) { $s -replace "&","&amp;" -replace "<","&lt;" -replace ">","&gt;" }
function Para([string]$text,[string]$style='Normal') { "<w:p><w:pPr><w:pStyle w:val='$style'/></w:pPr><w:r><w:t xml:space='preserve'>$(Run $text)</w:t></w:r></w:p>" }
function Heading([string]$text,[int]$level=1) { Para $text ("Heading$level") }
function PageBreak() { '<w:p><w:r><w:br w:type="page"/></w:r></w:p>' }
function ImageRun([string]$path,[int]$id,[int]$cx=6000000,[int]$cy=3200000) { "<w:p><w:jc w:val='center'/><w:r><w:drawing><wp:inline xmlns:wp='http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing'><wp:extent cx='$cx' cy='$cy'/><wp:docPr id='$id' name='diagram$id'/><a:graphic xmlns:a='http://schemas.openxmlformats.org/drawingml/2006/main'><a:graphicData uri='http://schemas.openxmlformats.org/drawingml/2006/picture'><pic:pic xmlns:pic='http://schemas.openxmlformats.org/drawingml/2006/picture'><pic:nvPicPr><pic:cNvPr id='$id' name='image$id.png'/><pic:cNvPicPr/></pic:nvPicPr><pic:blipFill><a:blip r:embed='rId$id' xmlns:r='http://schemas.openxmlformats.org/officeDocument/2006/relationships'/><a:stretch><a:fillRect/></a:stretch></pic:blipFill><pic:spPr><a:xfrm><a:off x='0' y='0'/><a:ext cx='$cx' cy='$cy'/></a:xfrm><a:prstGeom prst='rect'><a:avLst/></a:prstGeom></pic:spPr></pic:pic></a:graphicData></a:graphic></wp:inline></w:drawing></w:r></w:p>" }
function Table([string[]]$headers,[object[][]]$rows) { $s='<w:tbl><w:tblPr><w:tblBorders><w:top w:val="single"/><w:left w:val="single"/><w:bottom w:val="single"/><w:right w:val="single"/><w:insideH w:val="single"/><w:insideV w:val="single"/></w:tblBorders></w:tblPr><w:tr>'; foreach($h in $headers){$s+="<w:tc><w:shd w:fill='D9E2F3'/><w:p><w:r><w:rPr><w:b/></w:rPr><w:t>$(Run $h)</w:t></w:r></w:p></w:tc>"};$s+='</w:tr>';foreach($row in $rows){$s+='<w:tr>';foreach($c in $row){$s+="<w:tc><w:p><w:r><w:t>$(Run ([string]$c))</w:t></w:r></w:p></w:tc>"};$s+='</w:tr>'};$s+='</w:tbl>';return $s}

$body=''
$body += '<w:p><w:pPr><w:jc w:val="center"/></w:pPr><w:r><w:rPr><w:b/><w:sz w:val="28"/></w:rPr><w:t>LAPORAN WORKSHOP PRODUKSI GAME</w:t></w:r></w:p>'
$body += '<w:p><w:pPr><w:jc w:val="center"/></w:pPr><w:r><w:rPr><w:b/><w:sz w:val="28"/></w:rPr><w:t>SOFTWARE SYSTEM DESIGN &amp; ARCHITECTURE ANALYSIS</w:t></w:r></w:p>'
$body += ImageRun 'logo_pens_placeholder.png' 1 2600000 1400000
$body += '<w:p><w:pPr><w:jc w:val="center"/></w:pPr><w:r><w:rPr><w:b/><w:sz w:val="24"/></w:rPr><w:t>SEYBAY / SEYBEY10</w:t></w:r></w:p>'
$body += Para 'Nama anggota: tidak ditemukan pada repository' 'Normal'; $body += Para 'PROGRAM STUDI SARJANA TERAPAN TEKNOLOGI GAME' 'Normal'; $body += Para 'JURUSAN TEKNOLOGI MULTIMEDIA KREATIF' 'Normal'; $body += Para 'POLITEKNIK ELEKTRONIKA NEGERI SURABAYA' 'Normal'; $body += Para '2026' 'Normal'; $body += PageBreak
$body += Heading 'Alat dan Bahan' 1; $body += Para 'Kami menelusuri repository Unity 6000.1.7f1 menggunakan source C#, scene YAML, ScriptableObject, ProjectSettings/EditorBuildSettings.asset, Packages/manifest.json, dan dokumen desain. IDE spesifik tidak tercatat di repository. Diagram pada laporan ini dibuat sebagai PNG dari relasi class/fungsi yang ditemukan.'
$body += Heading 'A. Tujuan Pembelajaran' 1; $body += Para 'Kami memetakan dekomposisi sistem, state machine, interaksi antar-komponen, kepemilikan data, dan dependensi aktual pada game Seybay. Kami membedakan perilaku runtime dari desain yang hanya tercatat pada GDD atau PLGDD.'
$body += Heading 'B. Dasar Teori' 1; $body += Para 'System decomposition memecah sistem menjadi subsistem dengan tanggung jawab dan batas yang dapat ditelusuri. State machine memodelkan state serta event transisinya. Sequence diagram menunjukkan urutan pesan antar objek. Coupling menggambarkan ketergantungan antar komponen, sedangkan cohesion mengukur keterkaitan tanggung jawab di dalam satu komponen.'
$body += Heading 'C. Gambaran Umum Game' 1; $body += Para 'Seybay adalah game 2D inspection simulation, narrative, dan resource management untuk PC Windows. Core loop yang terbukti di kode adalah story/pre-day, shift pemeriksaan NPC, evaluasi dokumen dan koper, perubahan cash/trust/penalty, recap, lalu shop dan perpindahan hari. GDD menyebut target lebih luas, tetapi laporan ini mengikuti implementasi aktual.'

$body += Heading '1. System Inventory' 1
$body += Table @('No','Sistem/Subsistem','Fungsi dan tanggung jawab','Batas / lokasi codebase') @(
 @('1','Scene/menu/story','Memuat scene, story harian, typewriter dan transisi','UI/UIMainMenu.cs; Game/StoryManager.cs; UI/TypingText.cs'),
 @('2','Game orchestration','Singleton, day, PLAY/CUTSCENE, end shift','Game/GameManager.cs'),
 @('3','NPC & documents','Generate NPC, passport, boarding pass, view','Game/Scene Cek Pasport/*.cs; ProceduralFace.cs'),
 @('4','Inspection & luggage','Mode passport/koper, drag, berat, contraband, stamp','ModeGameSwitch.cs; Scene Koper/*.cs; StampHybridController.cs'),
 @('5','Rules/violations','RuleViolation inheritance dan rule set day 1–10','Game/ViolationSystem/*.cs'),
 @('6','Economy/trust/lose','cash, penalty, trust, reward, lose condition','EconomyManager.cs; LoseCondition.cs'),
 @('7','Timer/recap/shop','Timer shift, ringkasan hasil, kebutuhan/tiket','Timer.cs; RecapDayUI.cs; Choping/ShopManager.cs'),
 @('8','Persistence','JSON save/load, ticket flags, inventory','SaveSystem/SaveManager.cs; GameSaveState.cs'),
 @('9','Phone/rules UI/audio','Chat/contact, tooltip, audio hooks','Game/HP/*.cs; Rules Bilboard/*.cs; AudioManager.cs')
)
$body += Heading '2. System Decomposition & Batas Antar Sistem' 1; $body += Para 'Kami menemukan arsitektur komponen Unity: scene menyediakan GameObject dan Inspector references; manager mengorkestrasi state; controller menangani interaksi; schema dan ScriptableObject menyediakan data. Komunikasi lintas scene banyak memakai singleton dan static Action pada GameEvent.cs. Batas ini praktis untuk vertical slice, tetapi beberapa manager sekaligus memegang state dan melakukan scene transition sehingga coupling meningkat.'
$body += ImageRun '01_system_architecture.png' 2; $body += Para 'Gambar 1. Arsitektur sistem aktual. Rujukan: GameEvent.cs:6–21; GameManager.cs:5–12; Schema.cs:11–80; StorySchema.cs:14–21.'

$body += Heading '3. System Behavior' 1
$body += Heading '3.1 Input dan output sistem utama' 2; $body += Table @('Sistem','Input','Output aktual') @(
 @('Menu/story','Klik menu, story asset, click/hold Space','Load scene, teks per baris, audio/storyboard hook'),
 @('NPC/document','GameEvent dan dataName/Inspector','PassportSchema, BoardingPassSchema, view dokumen'),
 @('Inspection','Stamp selection, toggle mode, drag item','Approve/reject, item tersita/snap-back, reward/penalty'),
 @('Timer','StartTimer(realTimeMinutes), Update','Jam tampilan, warna merah, stop spawn saat selesai'),
 @('Persistence/shop','SaveGame, purchase, later','game_save.json, ticket flags, AdvanceDay, scene berikutnya')
)
$body += Heading '3.2 Gameplay/business rules dari kode' 2; $body += Para 'PassportSchema menyimpan nomor dokumen, nama, foto, sex, tanggal lahir, expiry, country, district, warna kartu dan isValid (Schema.cs:28–42). BoardingPassSchema menyimpan pass number, destination, seat, passenger name, linked passport ID, departure date, class dan isValid (Schema.cs:51–68). LuggageItemData memiliki isOrganic dan isContraband (Schema.cs:71–80). EconomyManager membatasi trust saat bertambah dengan Mathf.Clamp, mengurangi trust saat kesalahan, dan memanggil LoseCondition ketika trust turun (EconomyManager.cs:96–108).'
$body += Para 'RuleViolation adalah abstract class dengan Apply(PassportSchema, BoardingPassSchema) dan GetViolationDetail (RuleViolation.cs:13–25). DayRules.GetActiveRules memetakan day 1–10 (DayRuleSet.cs:110–129), tetapi GameManager.DoViolationGenerateSetup hanya membuat rule set untuk day 1–3 (GameManager.cs:40–69). Day2RuleSet mengembalikan base rules tanpa NewRule_Day2 (DayRuleSet.cs:41–49), sehingga bribery belum aktif melalui factory tersebut.'
$body += Heading '3.3 State dan transisi' 2; $body += Para 'GameManager memiliki GameState CUTSCENE/PLAY (GameManager.cs:15–20). StartMyShift mengubah state ke PLAY. Timer.EndTimer mengatur GameManager.isCanSpawnNpc=false dan event transisi digunakan oleh subscriber. Timer berhenti menuju recap melalui GameManager.EndShiftAndLoadScene. Trust <= 0 masuk LoseCondition.CheckLoseCondition dan me-reload scene aktif (LoseCondition.cs:47–62). ShopManager memanggil SaveManager.AdvanceDay dan SaveGame sebelum memuat scene berikutnya (ShopManager.cs:137–168).'
$body += ImageRun '04_game_state_machine.png' 3; $body += Para 'Gambar 2. State/flow aktual yang dapat ditelusuri. Rujukan: GameManager.cs:15–37,90–99; Timer.cs:119–138; LoseCondition.cs:47–62; ShopManager.cs:137–168.'
$body += Heading '3.4 Kondisi khusus dan kegagalan' 2; $body += Para 'Terdapat null check pada SaveManager, PassportScript.Instance, TicketScript.Instance, LuggageManager dan PhoneManager di beberapa alur. Event static umumnya dilepas pada OnDisable, misalnya PassportScript.cs:38–43 dan ModeGameSwitch.cs:34–41. Mode koper menolak perpindahan bila GameManager.isNpcInFront false (ModeGameSwitch.cs:67–86). Risiko aktual: GameManager dapat memperoleh ruleSet null untuk day > 3 lalu tetap memanggil ruleSet.GetRules (GameManager.cs:42–71); pembelian tiket menaikkan purchasedTickets setiap pemanggilan tanpa guard idempotensi (SaveManager.cs:188–199); ApplyData mengomentari restore penalty, trust, dan currentDay (SaveManager.cs:155–178).'

$body += Heading '4. Structural Design' 1; $body += Para 'Komponen utama menggunakan MonoBehaviour dengan referensi Inspector. Singleton dipakai oleh GameManager, SaveManager, EconomyManager, PassportScript, TicketScript, LuggageManager, StoryManager, RecapDayUI dan LoseCondition. GameEvent.cs menyediakan static Action sebagai event bus. ScriptableObject digunakan untuk StorySchema, DayRuleData, NamePool, LuggageItemPoolConfig, PhoneContactSO dan data chat.'
$body += ImageRun '02_inspection_components.png' 4; $body += Para 'Gambar 3. Komponen internal inspection. Rujukan: NpcEntranceManager.cs:7–410; PassportScript.cs:9–109; TicketScript.cs:14–155; ModeGameSwitch.cs:3–106; LuggageManager.cs:7–287; StampHybridController.cs:9–435.'
$body += ImageRun '03_persistence_components.png' 5; $body += Para 'Gambar 4. Kepemilikan state dan persistence. Rujukan: SaveManager.cs:15–252; GameSaveState.cs:17–29; EconomyManager.cs:6–118; RecapDayUI.cs:4–89; ShopManager.cs:7–168.'

$body += Heading '5. System Interaction & Dependencies' 1
$body += Para 'Mekanisme komunikasi adalah direct call antar singleton, static Action GameEvent, UnityEvent/Inspector callback, dan SceneManager.LoadScene. Data yang dipertukarkan meliputi PassportSchema, BoardingPassSchema, GameSaveState, integer cash/trust/penalty, serta daftar item koper.'
$body += Heading '5.1 Skenario start game dan NPC pertama' 2; $body += Para 'Menu memuat scene story; StoryManager mengambil StorySchema dan TypingText menampilkan daftar TextContentSchema. Setelah pre-day selesai, scene meja dimuat. NpcEntranceManager memicu event generate passport/boarding pass/NPC view; PassportScript dan TicketScript mengisi data serta memperbarui UI.'; $body += ImageRun '05_sequence_start.png' 6; $body += Para 'Gambar 5. Sequence start sampai NPC pertama. Rujukan: StoryManager.cs:55–107,197–236; TypingText.cs:129–175; GameEvent.cs:8–13; PassportScript.cs:57–109; TicketScript.cs:43–69.'
$body += Heading '5.2 Skenario inspeksi dokumen dan koper' 2; $body += Para 'Pemain memilih mode atau stamp. ModeGameSwitch memastikan NPC di depan, lalu mengaktifkan koper melalui GameEvent. LuggageManager menghitung berat dan item ilegal; StampHybridController menentukan reward/penalty dan meneruskannya ke EconomyManager serta PhoneManager untuk log violation.'; $body += ImageRun '06_sequence_inspection.png' 7; $body += Para 'Gambar 6. Sequence inspeksi aktual. Rujukan: ModeGameSwitch.cs:67–106; LuggageManager.cs:77–287; StampHybridController.cs:343–435.'
$body += Heading '5.3 Skenario akhir shift sampai hari berikutnya' 2; $body += Para 'Timer mematikan spawn ketika selesai. GameManager menyimpan data dan memuat recap. RecapDayUI membaca save untuk menampilkan cash, penalty, net money, trust dan day. ShopManager mengurangi uang, mencatat tiket atau item, menaikkan hari, menyimpan, dan memuat scene selanjutnya.'; $body += ImageRun '07_sequence_day_end.png' 8; $body += Para 'Gambar 7. Sequence end shift. Rujukan: Timer.cs:119–138; GameManager.cs:90–99; RecapDayUI.cs:39–71; ShopManager.cs:74–168.'

$body += Heading '6. Implementation Mapping' 1; $body += Table @('Sistem','Script/Class','Komponen engine','Fungsi kunci') @(
 @('Orchestration','GameManager','GameObject manager di scene','Awake, StartMyShift, DoViolationGenerateSetup, EndShiftAndLoadScene'),
 @('Persistence','SaveManager / GameSaveState','MonoBehaviour + JSON file','LoadSave, CaptureData, ApplyData, PurchaseTicket, AdvanceDay'),
 @('Story','StoryManager / TypingText / StorySchema','Scene story, Canvas/TMP, ScriptableObject','LoadStoryData, SetTextWithAudio, OnPreDayComplete'),
 @('Documents','PassportScript / TicketScript','Desk document GameObjects','GenerateData, GenerateData(PassportSchema), UpdateView'),
 @('NPC','NpcEntranceManager / ProceduralFace','NPC GameObjects','spawn/generate view/face'),
 @('Luggage','LuggageManager / LuggageItem','Desk/luggage GameObjects','GenerateBarangNPC, HitungBeratRealtime, EvaluasiInspeksi'),
 @('Decision','StampHybridController','Stamp UI + controller','Pilih, validation, economy outcome'),
 @('Daily rules','RuleViolation / DayRuleSet / DayRules','Pure C# runtime classes','Apply, GetActiveRules'),
 @('Economy','EconomyManager / LoseCondition','HUD/overlay GameObjects','TambahUang, KurangiTrust, CheckLoseCondition'),
 @('Transition','Timer / RecapDayUI / ShopManager','HUD/recap/shop scenes','EndTimer, DisplayRecapData, OnClickBuy')
)
$body += Para 'Alur entry point yang dapat ditelusuri: Unity scene memanggil Awake/Start manager; menu memuat scene pre-day; StoryManager membaca StorySchema dan TypingText menyelesaikan dialog; scene shift mengaktifkan GameManager dan NpcEntranceManager; GameEvent mengisi dokumen; pemain menjalankan inspeksi; Timer menghentikan spawn; SaveManager menangkap state; recap dan shop membaca/menulis state; AdvanceDay memuat scene berikutnya.'

$body += Heading '7. System Evaluation Report' 1
$body += Para 'Pembagian tanggung jawab cukup kohesif pada controller lokal: PassportScript fokus dokumen paspor, TicketScript tiket, LuggageManager koper, dan TypingText presentasi teks. Namun coupling tinggi karena banyak direct singleton access, static event global, dan controller yang sekaligus mengubah view serta state bisnis. SaveManager dan ShopManager juga menjadi penghubung lintas subsystem.'
$body += Table @('ID','Temuan dan lokasi','Dampak','Saran','Prioritas') @(
 @('F-01','GameManager.cs:40–71 hanya switch day 1–3; day >3 ruleSet null','Potensi NullReference dan campaign day 4–10 tidak berjalan dari facade ini','Gunakan DayRules.GetActiveRules sebagai satu entry point dan guard day invalid','Tinggi'),
 @('F-02','DayRuleSet.cs:41–49 tidak menambahkan NewRule_Day2','Bribery class ada tetapi tidak aktif melalui Day2RuleSet','Tambahkan rule dengan test day 2 atau dokumentasikan keputusan desain','Tinggi'),
 @('F-03','SaveManager.cs:155–178; ApplyData hanya efektif mengembalikan cash','Resume dapat kehilangan day, trust, penalty dan efek ticket','Aktifkan restore lengkap, validasi invariant, dan round-trip test','Tinggi'),
 @('F-04','SaveManager.cs:188–199','PurchaseTicket dapat menggandakan counter bila dipanggil ulang','Guard HasPurchasedTicket sebelum increment','Tinggi'),
 @('F-05','EditorBuildSettings.asset:5–45','Production, prototype dan sample bercampur di build','Tetapkan scene catalog/build profile produksi','Sedang'),
 @('F-06','SaveManager.cs:28; banyak manager tidak DontDestroyOnLoad','Singleton/state dapat hilang saat scene transition','Tetapkan lifetime manager dan satu owner state','Sedang'),
 @('F-07','DayRuleData.cs:16–25 vs LuggageManager.cs:226–287','Data rule koper lanjutan belum menjadi sumber eksekusi tunggal','Pilih asset atau factory sebagai authoritative rules engine','Sedang'),
 @('F-08','Schema.cs:194–200 vs SO/StorySchema.cs:14–21','Dokumentasi/schema lama dan class aktif berbeda fase story','Perbarui dokumen atau migrasikan dengan acceptance test','Rendah')
)
$body += Heading '8. Kesimpulan' 1; $body += Para 'Codebase telah memiliki vertical slice inspection yang nyata: story, NPC, passport/ticket, koper, ekonomi/trust, timer, recap, shop dan save JSON. Arsitekturnya berbasis komponen Unity dengan singleton dan static event bus. Kesiapan produksi masih dibatasi oleh persistence yang belum lengkap, rule progression yang tidak konsisten, build settings yang mencampur prototype, dan belum ditemukannya ending resolver. Fitur PLGDD seperti worker permit, medical check, X-Ray, clearance card, payment receipt dan multiple endings ditulis sebagai design/not found in implementation, bukan sebagai fitur runtime.'
$body += Heading 'Catatan ketidakpastian dan verifikasi manual' 1; $body += Para 'Kami tidak menemukan nama anggota kelompok, IDE yang digunakan, export logo PENS resmi, atau bukti Inspector reference lengkap untuk seluruh scene. Karena itu cover menandai nama anggota tidak ditemukan dan menggunakan logo placeholder yang tersedia di repository. Compile Unity dan smoke test runtime tidak dapat dijalankan pada environment ini karena Unity Editor tidak tersedia; line references dan scene/build configuration telah diperiksa secara statis.'

$document = "<?xml version='1.0' encoding='UTF-8' standalone='yes'?><w:document xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main' xmlns:r='http://schemas.openxmlformats.org/officeDocument/2006/relationships'><w:body>$body<w:sectPr><w:pgSz w:w='11906' w:h='16838'/><w:pgMar w:top='1134' w:right='1134' w:bottom='1134' w:left='1134'/><w:footerReference w:type='default' r:id='rIdFooter'/></w:sectPr></w:body></w:document>"
$styles = "<?xml version='1.0' encoding='UTF-8' standalone='yes'?><w:styles xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'><w:style w:type='paragraph' w:default='1' w:styleId='Normal'><w:name w:val='Normal'/><w:rPr><w:rFonts w:ascii='Times New Roman' w:hAnsi='Times New Roman'/><w:sz w:val='24'/></w:rPr><w:pPr><w:spacing w:line='276' w:lineRule='auto' w:after='120'/><w:jc w:val='both'/></w:pPr></w:style><w:style w:type='paragraph' w:styleId='Heading1'><w:name w:val='Heading 1'/><w:rPr><w:rFonts w:ascii='Times New Roman' w:hAnsi='Times New Roman'/><w:b/><w:sz w:val='28'/></w:rPr><w:pPr><w:spacing w:before='240' w:after='120'/></w:pPr></w:style><w:style w:type='paragraph' w:styleId='Heading2'><w:name w:val='Heading 2'/><w:rPr><w:rFonts w:ascii='Times New Roman' w:hAnsi='Times New Roman'/><w:b/><w:sz w:val='24'/></w:rPr></w:style></w:styles>"
$footer = "<?xml version='1.0' encoding='UTF-8' standalone='yes'?><w:ftr xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'><w:p><w:pPr><w:jc w:val='center'/></w:pPr><w:r><w:t>Halaman </w:t></w:r><w:fldSimple w:instr='PAGE'/></w:p></w:ftr>"
$rels = "<?xml version='1.0' encoding='UTF-8' standalone='yes'?><Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument' Target='word/document.xml'/><Relationship Id='rIdStyles' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles' Target='word/styles.xml'/><Relationship Id='rIdFooter' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer' Target='word/footer.xml'/></Relationships>"
$docRels = "<?xml version='1.0' encoding='UTF-8' standalone='yes'?><Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rIdStyles' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles' Target='styles.xml'/><Relationship Id='rIdFooter' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer' Target='footer.xml'/><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/image' Target='media/logo_pens_placeholder.png'/>"
$imgId=2; foreach($d in $diagrams){$docRels += "<Relationship Id='rId$($imgId)' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/image' Target='media/$([IO.Path]::GetFileName($d))'/>";$imgId++}; $docRels += '</Relationships>'
$ct = "<?xml version='1.0' encoding='UTF-8' standalone='yes'?><Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Default Extension='png' ContentType='image/png'/><Override PartName='/word/document.xml' ContentType='application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml'/><Override PartName='/word/styles.xml' ContentType='application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml'/><Override PartName='/word/footer.xml' ContentType='application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml'/></Types>"
$tmp = Join-Path $env:TEMP ('seybay_docx_'+[guid]::NewGuid()); New-Item -ItemType Directory -Force -Path (Join-Path $tmp 'word\media') | Out-Null
[IO.File]::WriteAllText((Join-Path $tmp '[Content_Types].xml'),$ct); New-Item -ItemType Directory -Force -Path (Join-Path $tmp '_rels'),(Join-Path $tmp 'word\_rels') | Out-Null
[IO.File]::WriteAllText((Join-Path $tmp '_rels\.rels'),$rels); [IO.File]::WriteAllText((Join-Path $tmp 'word\document.xml'),$document); [IO.File]::WriteAllText((Join-Path $tmp 'word\styles.xml'),$styles); [IO.File]::WriteAllText((Join-Path $tmp 'word\footer.xml'),$footer); [IO.File]::WriteAllText((Join-Path $tmp 'word\_rels\document.xml.rels'),$docRels)
$logo = Join-Path (Get-Location) 'outputs\diagrams\logo_pens_placeholder.png'; if(Test-Path $logo){Copy-Item $logo (Join-Path $tmp 'word\media\logo_pens_placeholder.png')}
$i=1; foreach($d in $diagrams){Copy-Item $d (Join-Path $tmp "word\media\$([IO.Path]::GetFileName($d))"); $i++}
$docx=Join-Path $out 'Laporan_System_Design_Seybay.docx'; if(Test-Path $docx){Remove-Item $docx -Force}; [IO.Compression.ZipFile]::CreateFromDirectory($tmp,$docx); Remove-Item $tmp -Recurse -Force
$sources = @(); foreach($d in $diagrams){$sources += "diagram source generated from code references: $([IO.Path]::GetFileName($d))"}; [IO.File]::WriteAllText((Join-Path $out 'Laporan_System_Design_Seybay_sources.txt'),(($sources -join "`r`n") + "`r`n`r`nReport source: Docs/tasks/generate_report.ps1"))
Write-Output $docx
