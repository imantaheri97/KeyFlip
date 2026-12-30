# گزارش آزمون | Test record

محیط اجرا Windows 11 x64 بیلد 26300، SDK نسخه 10.0.405 و Windows Desktop Runtime نسخه 10.0.16 بود. این گزارش بر مبنای اجراهای محلی پروژه است. نتیجه آزمون در برنامه های دیگر مربوط به نسخه پوشه ای قبل از تغییر نهایی فونت است.

## نسخه ۱.۰.۱

۱۸ بررسی تازه برای دو کلید بک اسلش و بک تیک اضافه شد. تبدیل تکی در جهت خودکار و دستی، واژه «پدر»، وضعیت پیش نمایش و نگاشت برگشت در هر دو چیدمان تایید شدند. تست تطبیق دقیق جدول ویندوز با گزینه اضافی «پ» خاموش اجرا می شود. تست تعاملی برنامه های دیگر مربوط به نسخه قبلی است.

## آزمون خودکار

فرمان `dotnet run --project tests -c Release` پس از تغییر فونت و مرتب سازی کد با موفقیت پایان یافت.

```text
Classic: 95 forward + 96 canonical reverse positions passed.
sghl -> سلام
sghl hdlhk -> سلام ایمان
اثممخ -> hello
500 generated sentences checked in both directions.
Standard: 95 forward + 96 canonical reverse positions passed.
sghl -> سلام
sghl hdlhk -> سلام ایمان
اثممخ -> hello
500 generated sentences checked in both directions.
500 generated single tokens checked in both directions.
PASS: 3426 assertions
```

مرجع مستقل کلیدها با خواندن KBDUS، KBDFA و KBDFAR روی همین ویندوز تولید شد و در tests/keys.json قرار دارد. برای هر چیدمان ۴۸ جایگاه عادی و همان جایگاه ها با Shift بررسی شدند. دو حالت فاصله در سمت انگلیسی یک نویسه دارند. در جهت رفت ۹۵ نویسه متمایز و در جهت برگشت ۹۶ ورودی با قاعده انتخاب نخستین تطبیق سنجیده شد. آزمون جمله ها از یک مولد ثابت و فهرستی از واژه ها استفاده می کند. ۵۰۰ نمونه تک واژه ای ترکیب مصنوعی هستند. این اعداد شمار بررسی های نرم افزار هستند و میزان دقت روی زبان طبیعی را نشان نمی دهند.

موارد تکمیلی شامل متن ۱۰۰ هزار واحدی، متن خالی، اعداد، شکست خط، تب، فاصله تکراری، شکلک، نشانی ایمیل، لینک، واژه محافظت شده، تشخیص متن ترکیبی، تعیین جهت، ریال و نویسه های مشترک است.

## آزمون تعاملی

| محیط | آزمایش | نتیجه مشاهده شده |
| --- | --- | --- |
| Notepad | انتخاب sghl hdlhk و میانبر اصلی | سلام ایمان |
| Notepad | بازگردانی در محل مکان نما | sghl hdlhk |
| Notepad | میانبر بدون انتخاب | متن دست نخورده ماند |
| Chrome | کادر اول tests/Editor.html | سلام ایمان |
| Chrome | دو خط متن با یک خط خالی | انتخاب دوباره نتیجه، دو شکست خط را تایید کرد |
| Chrome | فیلد رمز آزمایشی | چهار علامت ماسک شده و انتخاب باقی ماندند. مقدار پنهان خوانده نشد |
| Word | سند موقت، تبدیل و انتخاب دوباره | سلام ایمان |
| Word | بازگردانی انتخاب | sghl hdlhk |
| Telegram Desktop | تلاش برای دسترسی آزمایشی | ابزار کنترل برنامه مجاز به دسترسی نبود. نتیجه تایید نشده است |
| KeyFlip | باز کردن تنظیمات و خاموش کردن ماندن در پس زمینه | ذخیره شد و بستن پنجره به خروج انجامید |
| KeyFlip | رندر واقعی نمای WPF با لاله زار در سه حالت | تصاویر در docs قرار دارند |

## اشکال های مشاهده شده

در نخستین آزمون Notepad، ارسال سریع نویسه های مجزا باعث تکرار حروف شد. به جای آن درج یکپارچه با کلیپ بورد پیاده شد. نسخه اولیه بررسی کلیپ بورد، تغییر شماره هنگام بستن را با کپی کاربر اشتباه گرفت و متوقف شد. در آن اجرا امکان باقی ماندن متن آزمایشی روی کلیپ بورد وجود داشت. نسخه اصلاح شده پس از بستن، مالک و شماره تغییر را بررسی می کند. آزمون های موفق بالا پس از اصلاح انجام شدند.

## موارد تایید نشده

ویندوز ۱۰، تلگرام، برنامه های دیگر، بازگردانی همه فرمت های کلیپ بورد، کپی همزمان کاربر، تعویض واقعی زبان پنجره، اجرای خودکار در ورود بعدی، تعارض با تمام میانبرها، اجرای GitHub Actions و اندازه گیری مصرف پردازنده در زمان انتظار جداگانه تایید نشده اند. اجرای تعاملی فایل تک تایی نهایی بعد از توقف کنترل پنجره ها تایید نشد. ساخت هر دو بسته انجام شد. پس از تغییر فونت، شاخه رندر رابط و آزمون های موتور اجرا شدند. این فایل گزارش سازگاری برای همه نسخه های یک نرم افزار نیست.

## English summary

The final engine suite passed 3,426 assertions against Windows layout fixtures, deterministic synthetic text, protections and edge cases. Folder-build integration checks before the final font change succeeded in Notepad, Chrome and Word, including the observed cases above. The Chrome masked-field observation did not inspect a password. Telegram was inaccessible. Windows 10, idle CPU, all clipboard formats and concurrent copying, startup, layout switching, full conflict coverage, hosted CI and interactive startup of the final bundled EXE remain unverified. Screenshots are actual WPF renders with synthetic text.
