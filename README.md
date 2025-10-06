# MaxPayne-like Stage Pack (Scripts + Data)
این بسته شامل اسکریپت‌های پایه و یک فایل داده (JSON) برای اضافه کردن ۶ مرحله پیشنهادی به پروژه Unity شماست.

## محتویات
- Assets/Scripts/Levels/LevelData.cs
- Assets/Scripts/Levels/LevelManager.cs
- Assets/Scripts/Combat/BulletTime.cs
- Assets/Scripts/Enemies/EnemyBasic.cs
- Assets/Data/levels.json

## نحوه استفاده
1. این پوشه را در ریشه پروژه Unity خود کپی کنید (مسیر `Assets/...` حفظ شود).
2. در یونیتی صحنه‌هایی با نام‌های ذکرشده در `levels.json` بسازید یا نام‌ها را به نام صحنه‌های خود تغییر دهید.
3. برای Spawn Points در هر صحنه، یک GameObject بسازید و چند Transform فرزند اضافه کنید. سپس در Inspector آن Transformها را به `SpawnGroup.spawnPoints` پیوند دهید.
4. برای استفاده از `LevelData` به‌صورت ScriptableObject می‌توانید از فایل `LevelData.cs` استفاده کنید یا JSON را در قالب دلخواه خود بخوانید و مپ کنید.
5. یک GameObject جدید بسازید و `LevelManager` را به آن اضافه کنید (یا از Prefab استفاده کنید). این آبجکت را در صحنه Main Menu قرار دهید و `DontDestroyOnLoad` را بررسی کنید (کد این کار را انجام می‌دهد).
6. برای BulletTime یک GameObject خالی بسازید و کامپوننت `BulletTime` را اضافه کنید. برای فعال‌سازی آن از `BulletTime.Instance.TriggerBulletTime()` استفاده کنید.

## نکات
- این اسکریپت‌ها نمونه‌های پایه‌ای هستند و ممکن است بسته به معماری پروژه‌تان نیاز به سازگارسازی داشته باشند.
- برای بهبود عملکرد از Object Pooling برای دشمنان استفاده کنید.
- پیشنهاد می‌کنم از Timeline و Cinemachine برای سینماتیک‌ها و Post-Processing برای جلوه‌های ذهنی استفاده کنید.

اگر می‌خواهی، من همین الان:
- این بسته را به صورت Pull Request آماده کنم (راهنمایی برای چگونگی ارسال PR را هم می‌دهم)،
- یا فایل ZIP برای دانلود می‌سازم (همین الان ایجاد شد).
