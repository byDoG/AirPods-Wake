# Short GitHub description

AirPods microphone silent on Windows 10? AirPods Wake primes Bluetooth Hands-Free with a brief 250 ms silent output pulse, then releases it. Lightweight portable tray tool; no audio recording, driver patching, or permission changes.

## Release description (English)

AirPods Wake is a small portable Windows tray utility for a specific Bluetooth Hands-Free issue: the headset is connected, but the mic produces silence until the Hands-Free output is started.

In Auto mode the app detects a new microphone session, starts a 250 ms silent HFP output stream, then stops and releases it. Windows can return to Stereo when the voice app closes its session.

- Auto by default; manual Talk and Music modes.
- Optional per-user Startup shortcut; automatic path repair after moving the EXE and launching it once.
- System display language: 14 supported languages, English fallback.
- No capture or audio recording, no driver patching, no microphone permission changes, no telemetry.
- The tested v0.5 workaround passed ChatGPT dictation, WhatsApp voice messages, two-way WhatsApp calls and automatic Stereo return on Windows 10 19045 + AirPods Pro gen 1 + LinQ BLV50. Other hardware remains unverified.

This is not a solution for simultaneous high-quality A2DP stereo and HFP microphone. See README, FAQ and the technical diagnosis for setup and limitations.

## Описание релиза (русский)

AirPods Wake — маленькая портативная утилита для Windows. Она помогает, если AirPods подключены, но микрофон Hands-Free молчит, пока не запустить выход Hands-Free.

Утилита замечает новую голосовую сессию, запускает тихий выход HFP на 250 мс, затем полностью освобождает его. После завершения голосовой сессии Windows может вернуть Stereo.

- «Авто» по умолчанию, ручные режимы «Разговор» и «Музыка».
- Опциональная галочка запуска с Windows; после переноса EXE и первого запуска ярлык обновится автоматически.
- 14 языков, автоматический выбор языка системы, английский запасной вариант.
- Нет записи голоса, патча драйвера, изменения разрешений или телеметрии.
- На проверенной конфигурации Windows 10 19045 + AirPods Pro 1 + LinQ BLV50 v0.5 прошла диктовку ChatGPT, голосовые WhatsApp и реальный двусторонний звонок. Остальные конфигурации требуют проверки.

Это не способ получить высококачественное стерео и встроенный микрофон одновременно. Инструкция, FAQ и результаты исследования находятся в репозитории.

## v0.5.4 maintenance update / Обновление

Improved Startup shortcut verification after relocating the portable EXE. Normalized paths, combined read-back and bounded retries; actual updated shortcut verified on the reference PC. No change to the audio algorithm.

Улучшена проверка ярлыка автозагрузки после переноса EXE, в том числе на другой диск. Нормализация пути, единая проверка и ограниченный повтор чтения. Новый ярлык проверен на тестовом ПК. Звуковой алгоритм не менялся.
