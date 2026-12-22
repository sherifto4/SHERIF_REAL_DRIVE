# إعداد بناء SHERIF REAL DRIVE على GitHub Actions

## ما الذي يفعله البناء؟
- يشغّل Unity 6.0.32f1 على Runner سحابي من GitHub عبر GameCI.
- ينشئ مشهد الاختبار Main تلقائيًا عند فتح المشروع في Unity Editor.
- يضبط معرّف Android إلى `com.sherifto.sherifrealdrive` واتجاه اللعبة أفقيًا.
- يرفع ملف APK كـ Artifact في صفحة Actions بعد نجاح البناء.

## شرط الترخيص (ضروري)
GitHub Actions لا يأتي بترخيص Unity. يجب إضافة أسرار Unity Personal التالية من إعدادات المستودع: Settings → Secrets and variables → Actions → New repository secret:

- `UNITY_LICENSE`: محتوى ملف ترخيص Unity Personal بصيغة `.ulf`.
- `UNITY_EMAIL`: البريد المستخدم في حساب Unity.
- `UNITY_PASSWORD`: كلمة مرور حساب Unity.

لا تضع هذه القيم في ملفات المشروع أو في المحادثة أو في أي commit. أضفها كـ GitHub Secrets فقط. إذا كان نوع الترخيص Professional فطريقة التفعيل مختلفة ولا تستخدم تعليمات Personal.

## ملاحظة مهمة بخصوص الهاتف فقط
إنشاء ملف `.ulf` لترخيص Personal يتطلب تفعيل Unity Personal عبر Unity Hub وفق تعليمات GameCI الحالية. Unity Hub لا يعمل على Android/Termux؛ لذلك قد تحتاج استخدام جهاز كمبيوتر موثوق مرة واحدة لتفعيل الرخصة واستخراج الملف، أو ترتيب الوصول إلى ملف الترخيص من جهاز موثوق. لا يمكن تخطي شرط الترخيص بطريقة آمنة أو قانونية من GitHub Actions.

## تشغيل البناء
بعد إضافة الأسرار الثلاثة:
1. افتح تبويب Actions في المستودع.
2. اختر `SHERIF REAL DRIVE - Android APK`.
3. اضغط `Run workflow`.
4. عند النجاح افتح تشغيل الـ workflow ثم قسم Artifacts ونزّل `SHERIF-REAL-DRIVE-Android-APK`.

## حدود النسخة
هذا أول بناء اختبار Greybox، وليس إصدارًا نهائيًا أو محاكاة قيادة مكتملة. لم يتم تأكيد نجاح التجميع أو تشغيل APK على جهاز فعلي بعد. يجب فحص سجلات Actions وإصلاح أي أخطاء Unity/Android تظهر هناك.

## مصادر الإعداد
- GameCI Builder: https://game.ci/docs/github/builder/
- GameCI Activation: https://game.ci/docs/github/activation/
