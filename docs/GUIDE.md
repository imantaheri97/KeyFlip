# راهنمای استفاده از KeyFlip

۱. از پوشه استخراج شده KeyFlip.exe را باز کنید. در اولین اجرا وضعیت میانبر را پایین پنجره ببینید. اگر تداخل گزارش شد، چرخ دنده را بزنید و به بخش میانبرهای سراسری بروید. داخل هر کادر ترکیب تازه را بزنید و ذخیره کنید. میانبر باید Ctrl یا Alt و یک حرف، رقم یا F1 تا F11 داشته باشد. Shift هم پذیرفته می شود. برخی ترکیب های اصلی ویرایش رزرو هستند. ویندوز تداخل سراسری را تشخیص می دهد ولی میانبرهای محلی برنامه ها همیشه قابل شناسایی نیستند.

۲. در برنامه مقصد فقط عبارت اشتباه را انتخاب کنید. Ctrl + Alt + K را فشار دهید و کلیدها را رها کنید. تا پایان جایگذاری، پنجره یا محل انتخاب را تغییر ندهید. اگر متن ترکیبی است پیش نمایش را بررسی کنید و در صورت نیاز جهت را عوض کنید. برای لغو Escape را بزنید.

۳. با Ctrl + Alt + F تبدیل به فارسی و با Ctrl + Alt + E تبدیل به انگلیسی انجام می شود. برای بازگردانی بلافاصله در همان کادر Ctrl + Alt + Z را بزنید. اگر مکان نما عوض شده است، خود نتیجه را دوباره انتخاب کنید. فقط متنی که با آخرین نتیجه در همان کادر یکسان باشد پذیرفته می شود.

۴. برای تبدیل دستی، Ctrl + Alt + O را بزنید و متن را در کادر اولیه قرار دهید. از فهرست تشخیص خودکار جهت را تعیین کنید و تبدیل متن یا Ctrl + Enter را بزنید. فلش وسط جهت و متن کادرها را جابجا می کند. دکمه کپی عمدا کلیپ بورد را تغییر می دهد. دکمه بازگردانی داخل پنجره مربوط به همان پنجره است.

۵. برای تایپ «پ»، از بک اسلش <code>\</code> یا بک تیک <code>&#96;</code> استفاده کنید. هر دو در مسیر تبدیل انگلیسی به فارسی فعال هستند. اگر در متن خود به نگاشت اصلی این کلیدها نیاز دارید، گزینه نگاشت ویژه «پ» و «ئ» را خاموش کنید. در حالت پیش فرض «پ» به بک اسلش برمی گردد و `m` و «ئ» به هم تبدیل می شوند.

در تنظیمات، فارسی استاندارد را برای ارقام فارسی انتخاب کنید. برای فارسی معمولی که «پ» روی کلید بک اسلش است آن را خاموش کنید. تغییر خودکار زبان تنها روی چیدمان های فعال ویندوز درخواست می شود. هیچ زبانی خودکار نصب نمی شود.

۶. محافظت از لینک و ایمیل به صورت پیش فرض فعال است. محافظت از عدد و واژه انگلیسی دلخواه است. برای حفظ عبارت های تخصصی واژه ها را با فاصله به فهرست شخصی اضافه کنید. نام فایل برنامه های مستثنا مانند chrome.exe و WINWORD.exe را با ویرگول انگلیسی جدا کنید.

۷. اگر ادامه کار کنار ساعت روشن است، بستن پنجره برنامه را پنهان می کند. دو بار روی آیکون کنار ساعت بزنید یا Ctrl + Alt + O را فشار دهید. برای پایان کامل از منوی آیکون خروج را بزنید یا در پنجره Ctrl + Q را بزنید. پیش از جابجایی فایل، اجرای خودکار را خاموش کنید. پس از انتقال می توانید دوباره آن را روشن کنید.

## داده های محلی

تنظیمات شامل واژه های شخصی و نام برنامه ها در `%LOCALAPPDATA%\KeyFlip\settings.json` است. گزینه اجرای خودکار فقط مقدار KeyFlip را در `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` مدیریت می کند. برای حذف، ابتدا آن گزینه را خاموش و از برنامه خارج شوید. سپس پوشه اجرا و در صورت تمایل پوشه تنظیمات را پاک کنید.

## محدودیت های عملی

- برای جلوگیری از جایگذاری بدون انتخاب، دسترسی به یک محدوده متن قابل ویرایش از طریق Windows UI Automation لازم است. سقف انتخاب خارجی ۱۰۰ هزار واحد UTF-16 است. برنامه مقصد باید Ctrl + V را بپذیرد. کنترل های اختصاصی، نشست راه دور، بعضی مرورگرها یا برنامه های دارای دسترسی بالاتر ممکن است کار نکنند.
- قبل از تغییر کلیپ بورد، برنامه نسخه ای از فرمت های قابل تکثیر می گیرد. اگر نتواند نسخه بگیرد، عملیات را متوقف می کند. پس از حدود ۴۲۰ میلی ثانیه فقط در صورت ثابت بودن مالکیت و شماره تغییر، بازیابی را انجام می دهد. فرمت های خصوصی، داده های تولید شده با تاخیر، وقفه برنامه یا ابزارهای مدیریت کلیپ بورد ممکن است مانع بازیابی شوند. ابزارهای دیگر ویندوز می توانند محتویات کلیپ بورد را ببینند. حفاظت در برابر رقابت زمانی تضمین مطلق ندارد.
- در فارسی استاندارد، Shift+B و Shift+Space هر دو نیم فاصله می سازند. در مسیر برگشت، B انتخاب می شود. در جهت رفت نمی توان فاصله ساده را از Shift+Space انگلیسی تشخیص داد. برای «ط» کلید x اولویت دارد. در چیدمان معمولی Shift+R و در استاندارد Shift+4 رشته ریال می سازند و همان رشته در برگشت یک کلید فرض می شود. Caps Lock و محل فیزیکی کلیدهای دارای خروجی مشترک از روی متن معلوم نیستند.

# English quick guide

1. Open KeyFlip.exe and check the shortcut indicator. The gear opens settings. Turn on English with the first switch. To change shortcuts, focus a shortcut field and press Ctrl or Alt with a letter, digit or F1–F11. Shift is optional. Conflicts are checked through Windows registration. Local shortcuts in another app may still overlap.
2. Select editable text and release Ctrl + Alt + K. Keep focus in place until the paste completes. Review mixed selections, reverse direction if needed and confirm or press Escape. Use Ctrl + Alt + F for Persian and Ctrl + Alt + E for English. Ctrl + Alt + Z verifies the last result in the same field. Reselect it if the caret moved.
3. Ctrl + Alt + O opens the editor. Choose a direction, press Ctrl + Enter, then copy. The middle button swaps direction and populated fields. The editor has its own one-step undo. The explicit Copy action replaces the clipboard.
4. Lowercase m and ئ map to each other. Backslash and backtick produce پ, which maps back to backslash. Disable the extra mapping for exact Windows key positions. Choose Persian Standard for Persian digits with the standard layout. Turn it off for classic Persian. Automatic layout requests use installed active keyboards only. Link protection is on by default. Optional number and English protection use patterns and a limited word list. Add extra words separated by spaces. Exclude apps by comma-separated executable names.
5. Double-click the tray icon to reopen. Choose Exit or press Ctrl + Q in the main window to quit. Disable launch at sign-in before moving or deleting the executable. Settings including custom vocabulary are kept in the user's LocalAppData KeyFlip folder. Launch at sign-in uses the current user's Run key.
6. Only a single accessible text selection of up to 100,000 UTF-16 units is supported externally. Password fields flagged by Windows are skipped. The target must accept plain-text paste. Clipboard restoration after roughly 420 ms requires unchanged ownership and sequence. Private data formats, locked clipboards and slow targets can prevent restoration or replacement. Other clipboard software might see temporary text. Formatted selections may lose styling. Shared key outputs, Caps Lock and Shift+Space cannot be uniquely reconstructed. For ambiguous output the first matching position is preferred.
