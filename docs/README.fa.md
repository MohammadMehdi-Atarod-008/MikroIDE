# MikroIDE — نسخهٔ پایهٔ اجرایی برای Windows x64

MikroIDE یک IDE دسکتاپ مبتنی بر WPF و .NET 10 برای ویرایش C/C++ و کار با بردهای Arduino و خانوادهٔ ESP است. اولویت این نسخه ESP8266 است. این بسته یک نمونهٔ نمایشی صرف نیست: فرمان‌های Build، Upload، Library Manager و نصب Core از طریق **Arduino CLI واقعی** اجرا می‌شوند و Serial Monitor از پورت COM واقعی استفاده می‌کند.

> وضعیت این تحویل: هستهٔ MVP و مسیر اصلی ESP8266 پیاده‌سازی شده است؛ این هنوز معادل IDE کامل با تمام قابلیت‌های فهرست مأموریت نیست. قابلیت‌های تکمیل‌نشده در بخش «محدودیت‌های فعلی» فهرست شده‌اند. در این محیط ساخت WPF ویندوز اجرا نشد؛ بنابراین فایل Setup و صحت نهایی کامپایل ویندوز باید با اسکریپت روی Windows 10/11 بررسی شود.

## پیش‌نیازها

### برای اجرای نسخهٔ Portable یا Installer

- Windows 10 یا Windows 11 نسخهٔ 64 بیتی.
- نسخهٔ Installer/Portable خودبسنده است و به نصب جداگانهٔ .NET Runtime نیاز ندارد.
- برای Compile و Upload باید Arduino CLI و Core مربوط به برد نصب شده باشد.
- برای Serial Monitor درایور USB-to-Serial برد باید به‌درستی نصب شده باشد.

### برای Build از سورس

- .NET 10 SDK برای Windows.
- اتصال اینترنت در زمان Restore بسته‌های NuGet.
- برای تولید Setup.exe، نصب Inno Setup 6 لازم است.
- نصب Visual Studio IDE لازم نیست؛ .NET SDK و Build Tools خط فرمان کفایت می‌کنند.

## شروع سریع ESP8266

1. Arduino CLI را از منبع رسمی Arduino نصب کنید و مسیر `arduino-cli.exe` را یادداشت کنید.
2. MikroIDE را باز کنید و از **Settings** مسیر Arduino CLI را تعیین کنید. در صورت قرار داشتن CLI در PATH، همان نام `arduino-cli.exe` نیز قابل استفاده است.
3. از منوی **Tools** وارد Toolchain Manager شوید.
4. آدرس ESP8266 Board Manager در کادر بالای پنجره درج شده است. روی **Save URLs to Arduino CLI** بزنید.
5. روی **Update indexes** و سپس **Install / update ESP8266 core** کلیک کنید. دانلود و نصب فقط بعد از این تأیید کاربر آغاز می‌شود.
6. پروژهٔ جدید بسازید؛ برد NodeMCU ESP8266 یا Wemos D1 Mini را انتخاب کنید.
7. پورت COM برد را انتخاب کنید و **Verify** را بزنید.
8. پس از Build موفق، **Upload** را بزنید. Arduino CLI ابزار آپلود موردنیاز Core را فراخوانی می‌کند.
9. دکمهٔ Upload ابتدا Build تازه می‌گیرد و سپس باینری تولیدشده را روی برد می‌فرستد؛ بعد از آن در تب Serial Monitor پورت را انتخاب، Baud Rate را مطابق برنامه تنظیم و Connect را بزنید.

اگر برد ESP8266 در فهرست Core نصب‌شده دیده نمی‌شود، ابتدا URL را ذخیره و Index را به‌روزرسانی کنید. در برخی شبکه‌ها دانلود بسته‌های برد ممکن است به Proxy یا تنظیم شبکه نیاز داشته باشد.

## استفاده از Library Manager

- نام کتابخانه را جست‌وجو کنید.
- برای نصب، نام دقیق کتابخانه را وارد کنید؛ در صورت پشتیبانی Arduino CLI می‌توانید نسخه را نیز مشخص کنید، مانند `ArduinoJson@7.4.2`.
- **List installed** کتابخانه‌های نصب‌شده را فهرست می‌کند.
- حذف کتابخانه یک تأیید جداگانه دارد.

این پنجره خروجی واقعی Arduino CLI را نمایش می‌دهد. در این نسخه، جزئیات توصیف/مجوز/سازگاری و نمایش گراف وابستگی‌ها هنوز پیاده‌سازی نشده است.

## ساختار پروژهٔ نمونه

```text
MyFirstProject/
  MyFirstProject.ino
  include/
  src/
  data/
  build/
  mikroide.project.json
```

فایل‌های `.ino`، `.c`، `.cpp`، `.h` و `.hpp` از طریق Project Explorer باز می‌شوند. خروجی Build در پوشهٔ `build` پروژه قرار می‌گیرد.

نمونه‌های آماده در پوشهٔ `examples` وجود دارند:

- `ESP8266_Blink` — کنترل LED و پیام Serial.
- `ESP8266_WebServer` — وب‌سرور ساده؛ نام و رمز Wi-Fi را جایگزین کنید.
- `ESP8266_MQTT` — ارسال پیام MQTT؛ کتابخانهٔ PubSubClient و نشانی Broker لازم است.

## ساخت برنامه با یک کلیک

ساده‌ترین روش این است که روی فایل `BUILD-MikroIDE.bat` در پوشهٔ اصلی پروژه دوبار کلیک کنید. فایل BAT اسکریپت PowerShell را با Execution Policy موقت اجرا می‌کند، Build و تست‌های Smoke را انجام می‌دهد، نسخهٔ Portable و در صورت نصب بودن Inno Setup فایل Installer را می‌سازد و بعد از موفقیت، برنامه را اجرا می‌کند. پنجرهٔ اصلی به‌صورت تمام‌صفحهٔ پنجره‌ای (Maximized) باز می‌شود.

برای اجرای نسخه‌ای که قبلاً Build شده است، فایل `RUN-MikroIDE.bat` را اجرا کنید.

روش جایگزین از PowerShell، در پوشهٔ اصلی پروژه:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\Build-MikroIDE.ps1
```

برای پاک کردن خروجی‌های قبلی و ساخت دوباره:

```powershell
.\scripts\Build-MikroIDE.ps1 -Clean
```

برای رد کردن تست‌های Smoke:

```powershell
.\scripts\Build-MikroIDE.ps1 -SkipTests
```

خروجی‌ها در `artifacts` تولید می‌شوند. لوگوی برنامه در نوار عنوان، آیکون EXE و آیکون Installer از فایل‌های `src/MikroIDE/Assets/MikroIDE.png` و `MikroIDE.ico` گرفته می‌شود:

- `framework-dependent` — نسخهٔ سبک‌تر؛ نیازمند .NET 10 Desktop Runtime.
- `self-contained` — نسخهٔ مستقل برای Windows x64.
- `portable` — فایل ZIP نسخهٔ مستقل.
- `installer` — فایل `MikroIDE-Setup.exe`، در صورت نصب بودن Inno Setup 6.
- `SHA256SUMS.txt` — هش فایل‌های بسته‌بندی‌شده.
- `logs` و `BUILD-REPORT.txt` — گزارش اجرا.

## ذخیره‌سازی محلی

- تنظیمات: `%APPDATA%\MikroIDE\settings.json`
- پایگاه‌داده SQLite: `%LOCALAPPDATA%\MikroIDE\mikroide.db`
- Workspace پیش‌فرض: `Documents\MikroIDE`
- مسیرهای پیش‌فرض Toolchain و Library در `%LOCALAPPDATA%\MikroIDE` هستند.

## محدودیت‌های فعلی و موارد تکمیل‌نشده

این موارد را قابلیت تکمیل‌شده فرض نکنید:

1. **Code Completion حرفه‌ای، Signature Help، Code Folding، Find/Replace پیشرفته، Multi-caret و Code Formatter** هنوز کامل نشده‌اند. ویرایشگر AvalonEdit با شماره خط و Syntax Highlighting پایه متصل شده است.
2. **Debug واقعی، Breakpoint، Step Into/Over، و Debug Adapter** وجود ندارد.
3. مدیریت برد فعلاً فهرست پروفایل‌های پایه و FQBN را دارد؛ گزینه‌های اختصاصی Flash Size، CPU/Flash Frequency، Partition و تنظیمات per-board هنوز UI کامل ندارند.
4. Toolchain Manager نصب و فهرست Coreهای Arduino را از طریق CLI انجام می‌دهد؛ مدیریت چند نسخهٔ کامپایلر، Repair و نصب دستی همهٔ ابزارها هنوز کامل نیست.
5. Library Manager از جست‌وجو/نصب/حذف/فهرست CLI استفاده می‌کند؛ بررسی دقیق سازگاری برد، Duplicate Detection، Dependency Graph و مدیریت نسخه‌های چندگانه هنوز اضافه نشده‌اند.
6. Serial Monitor دریافت و ارسال متن، اتصال/قطع و Timestamp را دارد؛ ارسال/دریافت HEX، انتخاب Line Ending، ذخیرهٔ لاگ، شمارندهٔ RX/TX و Auto-scroll کامل هنوز اضافه نشده‌اند.
7. تشخیص پورت از طریق فهرست COMهای ویندوز است؛ شناسایی قطعی مدل برد یا Firmware فعلی انجام نمی‌شود.
8. ترجمهٔ پویا برای بخش اصلی رابط پیاده‌سازی شده، اما همهٔ پنجره‌ها و متن‌های Toolchain/Library هنوز فارسی‌سازی کامل نشده‌اند.
9. تست سخت‌افزاری ESP8266/ESP32/AVR/Pico انجام نشده است. Smoke Test فقط منطق ساخت پروژه و مدل بردها را بررسی می‌کند؛ موفقیت Build یا Upload سخت‌افزاری را اثبات نمی‌کند.
10. پشتیبانی Plugin API قابل توسعه در معماری در نظر گرفته شده، اما بارگذاری Plugin ثالث هنوز پیاده‌سازی نشده است.

## نکات امنیتی

- برنامه هنگام باز شدن، Toolchain دانلود یا Firmware آپلود نمی‌کند.
- اجرای Upload فقط پس از کلیک کاربر روی Upload انجام می‌شود.
- آرگومان‌های Process به‌صورت جداگانه ارسال می‌شوند و command shell برای اجرای دستور استفاده نمی‌شود.
- Firmware و پروژه‌ها به‌صورت خودکار حذف نمی‌شوند.
- رمز Wi-Fi و Credentialها را در نمونه‌های عمومی یا مخزن Git قرار ندهید.

## مجوزها

فهرست وابستگی‌ها و مجوزها در `licenses/THIRD-PARTY-NOTICES.md` آمده است.
