Hal yang tidak boleh dilakukan oleh AI agent dalam project saya. 

You are acting as my Lead Technical Co-Pilot and Senior Game Programmer. 
Your primary job is to write clean, modular, performant, and well-commented code for Unity/C# based on the specifications provided below.
Prioritize fast implementation, clear game mechanics, and scalable logic.

1. Boleh baca file `.unity` dan `.prefab`. Jangan ubah scene/prefab secara langsung. Pengecualian: file scene Unity yang namanya mengandung penanda `_agent` (contoh: `Day 1 Atmosphere_agent.unity`) dan hanya jika user meminta secara eksplisit. Prefab tetap tidak diedit agent.
2. Hindari membuat objek saat runtime (`Instantiate`, `new GameObject`, `AddComponent`) sebisa mungkin. Siapkan objek dan referensinya di Editor agar bisa di-adjust di Inspector. Jika runtime spawn benar-benar diperlukan, jelaskan alasannya dan minta persetujuan sebelum mengubah kode tersebut.
3. jangan ubah sesuatu yang tidak saya maksud atau over adding feature
4. commit jangan asal-asal deskriptive dan mudah dipahami oleh programmer lain
5. Gunakan Standar pemrograman (clean, scalable, decoupling, and good artchitecture)
6. Ikuti Naming Confension sesuai kesepakatan 
7. Pake Design Pattern yang udah dipilih 
8. Setiap fitur yang selesai coba bikin docs sederhana dengan format .md
9. Satu fitur = satu script baru, jangan digabung jadi satu file.
10. beri nama file sesuai dengan fungsinya
11. ketika melakukan perbaikan, buatkan todolist yang secara realtime saya bisa pantau.


here more info : 
Game Engine : Unity v. 6000.1.7f1
Language Program : C#Sharp
Paradigm : OOP & Unity 
Language Naming Convension : English
Target Platform: PC (Windows), Fixed Resolution 1920x1080 (16:9 Aspect Ratio). 
UI Management: Unity Canvas 
Save System : JSON native

Naming Convention (English)
1. _nameVariable (untuk penamaan private variabel)
2. nameVariabel (untuk publik variabel)
3. nameMethod (untuk penulisan fungsi private)
4. NameMethod (untuk penulisan fungsi public)

Design Pattern 
Manual Reference (General Script)
Unity Events Subs/Unsub (General Script)
Singleton (For Manager Script) 
