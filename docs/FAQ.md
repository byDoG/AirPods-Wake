# Frequently asked questions / Частые вопросы

## English

**Will this fix every AirPods or Bluetooth problem?** No. It targets a specific failure: AirPods are paired, Hands-Free microphone is selected, Windows opens the voice session, but the input is silent until Hands-Free playback starts. It will not repair a damaged microphone, missing Bluetooth adapter, failed pairing, blocked microphone permission, or wrong input device.

**Does this replace or modify a driver?** No. It is a small user-mode workaround. The driver investigation points to a voice-path initialization problem, but we have not proved whether the host stack, controller, firmware, or their interaction is at fault. No Microsoft binaries are included.

**Why 250 milliseconds?** This worked reproducibly on the reference PC. Creating a render stream without starting it did not help. Starting, stopping, and releasing a 250 ms silent render stream restored the existing input session. The minimum reliable pulse duration on other hardware is unknown. A short wait before speaking may help avoid clipping the first syllable.

**Can I have high-quality stereo and the AirPods microphone at the same time?** Not with the tested Windows 10 Bluetooth Classic profiles. A2DP is stereo playback; HFP provides voice input and mono playback. Use a separate microphone if you want to keep A2DP stereo while speaking. AirPods Wake does not defeat this limitation.

**Why are there three modes?** Auto is recommended for most people. Talk manually routes output to Hands-Free for games and conversations. Music selects Stereo and does not prime the mic; switch back to Auto or Talk for voice. If a third-party app still holds a voice session, the Music mode warns rather than forcibly terminating it. Close that app's conversation or microphone panel, then Stereo can return.

**Does the program record me?** No. It reads audio-session state and plays silent output for a short time. There is no capture stream, recording, voice analysis, telemetry, account requirement, or network access in the app. It does not change microphone permissions, install drivers, or disable devices.

**Is it portable and does it need administrator rights?** The normal Auto mode is portable and designed to run as the signed-in user. Start it from a stable, writable folder. This is an unsigned experimental EXE; build from the published source if you prefer. Do not disable Defender/SmartScreen to run unknown binaries.

**Can it start with Windows?** Yes, optionally. In the tray menu, check Start with Windows. This creates a normal per-user Startup folder shortcut to the exact running EXE. Unchecking removes only the shortcut created by AirPods Wake. It starts in Auto after logon. No service, scheduled task, admin rights, or boot-time driver is installed. It can also be disabled in Windows Task Manager -> Startup. The checkbox reflects whether the shortcut exists; Task Manager may separately disable it. From v0.5.3, after moving or renaming the portable EXE, launch it once from its new location. It refreshes its own existing shortcut automatically, without enabling startup if it was never selected and without changing Task Manager approval. v0.5.4 improves validation after moving across drives or into unusual paths.

**Why is my tray icon missing?** Click the arrow for hidden notification icons in Windows. Left or right click the AirPods Wake icon to open the menu. If an instance is already running, close it before starting a newer version.

**What else has actually been tested?** Windows 10 x64 build 19045, AirPods Pro first generation (A2084/6F21), LinQ BLV50 USB 33FA:0001. v0.5 passed ChatGPT dictation, WhatsApp voice message and a real two-way WhatsApp call, including automatic Stereo return. v0.5.2 was confirmed to start after reboot; voice input and Stereo return were checked on the same PC. v0.5.3 passed an isolated real file-move shortcut test. Other hardware, Windows 11, and reconnect behavior are not yet guaranteed.

**How can I report a bug without sending sensitive data?** Include OS build, adapter model and VID/PID, AirPods model and firmware (not serial or Bluetooth address), application name, mode, and what you observe before/during/after using the mic. Do not post microphone recordings, personal contacts, or credentials. See [test matrix](TESTING.md).

## Русский

**Это исправляет все проблемы с AirPods/Bluetooth?** Нет. Утилита решает конкретный случай: AirPods сопряжены, Windows открывает Hands-Free микрофон, но он не передаёт голос до запуска выхода Hands-Free. Она не исправляет поломку микрофона, отсутствие адаптера, ошибку сопряжения, запрет доступа к микрофону или неверно выбранное устройство ввода.

**Заменяет или патчит драйвер?** Нет. Это обходной путь на уровне приложения. Исследование указывает на проблему инициализации голосового тракта; точный виновник между драйвером, контроллером и прошивкой пока не доказан. В проекте нет бинарных файлов Microsoft.

**Почему 250 мс?** Этого хватило на проверенном компьютере. Простая инициализация выхода без запуска не помогала. После короткого запуска, остановки и полного освобождения потока микрофон продолжал работать. Минимальная надёжная длительность на других системах неизвестна. Если начало фразы теряется, попробуйте сделать небольшую паузу после нажатия микрофона.

**Будет ли качественное стерео одновременно с микрофоном?** Нет, на проверенных профилях Bluetooth Classic в Windows 10 это невозможно: A2DP работает для стереозвука, HFP — для голоса и моно. Для стерео с голосовым чатом можно использовать отдельный микрофон. AirPods Wake не снимает это ограничение.

**Зачем три режима?** Большинству нужен только «Авто». «Разговор» вручную выбирает Hands-Free, например для игры. «Музыка» выбирает Stereo и не будит микрофон; для разговора вернитесь в «Авто» или «Разговор». Если другая программа удерживает HFP, утилита предупреждает об этом, но не закрывает её сессию принудительно. Завершите разговор или закройте панель записи.

**Программа записывает мой голос?** Нет. Она проверяет состояние аудиосессий и кратковременно воспроизводит абсолютную тишину. Не открывает захват микрофона, не читает аудиоданные, не отправляет телеметрию, не требует аккаунта или сети. Не меняет разрешения и не устанавливает драйверы.

**Нужны ли установка и администратор?** Нет, утилита портативная, Auto рассчитан на обычного пользователя. Запускайте EXE из постоянной папки. Пока это неподписанная экспериментальная сборка; при желании соберите её самостоятельно из исходников. Не отключайте защиту Windows ради чужих бинарников.

**Можно ли включить автозапуск?** Да, галочкой «Запуск с Windows» под режимами. Она создаёт обычный ярлык автозагрузки текущего пользователя, указывающий на запущенный EXE. Снятие галочки убирает только ярлык утилиты. После входа в Windows программа запустится в «Авто». Нет служб, планировщика, драйвера или прав администратора. Автозагрузку также можно отключить в Диспетчере задач. Галочка показывает наличие ярлыка; Windows может отдельно отключить его. Начиная с v0.5.3 после переноса или переименования EXE один раз запустите его на новом месте: утилита сама обновит существующий собственный ярлык. Если автозагрузка не включалась, новый ярлык не появится; состояние разрешения в диспетчере задач не меняется. v0.5.4 улучшает проверку ярлыка после переноса на другой диск.

**Не вижу значок.** Нажмите стрелку скрытых значков в трее. Левый или правый клик открывает меню. Перед новой версией завершите предыдущую.

**Что проверено?** Windows 10 x64 19045, AirPods Pro первого поколения A2084/6F21, LinQ BLV50 USB 33FA:0001. v0.5 прошла диктовку ChatGPT, голосовое WhatsApp и двусторонний звонок с возвратом Stereo. v0.5.2 проверена после перезагрузки: автозапуск, голос и возврат Stereo. v0.5.3 прошла изолированный тест переноса EXE. Другие адаптеры, Windows 11 и переподключение ещё не гарантированы.

**Как сообщить об ошибке?** Укажите сборку Windows, модель Bluetooth-адаптера и VID/PID (без серийного номера), модель AirPods и версию прошивки, приложение, режим и поведение до/во время/после использования микрофона. Не прикладывайте записи голоса, контакты, пароли или MAC-адрес. [Таблица тестов](TESTING.md).
