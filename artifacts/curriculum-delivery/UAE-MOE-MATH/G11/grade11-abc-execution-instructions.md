# Grade 11 A–B–C execution instructions

The owner-approved V2 Arabic unified index is the sole curriculum sequence: 130 lessons, 19 units. Grade 11 is a new unified course. Do not recover, compare or map retired Grade 11 lessons or their codes; no legacy migration is a prerequisite to authoring. Assign fresh identities from the approved index, one scope, Arabic RTL. Preserve work already authored for this new V2 course only. Use existing Edulytics engines and rendering infrastructure (Reuse → Extend → New Engine only when necessary).

Read attached PDF pages directly, newest applicable source first then older source for additional skills. Reuse the completed 13-book source inventory; do not hash or download again unless files change. No Desktop Commander for pages available in attachments; no TinyFish. Author original content, source evidence, skill contracts, teacher rubrics and targeted test specifications. Unavailable teacher-only Cool-down: independently author the equivalent. Do not run full build, tests or CI during A–B–C. Maintain true checkpoints and commit one completed lesson before moving to the next. Report at unit boundaries. No new conditions beyond the approved plan, no production deployment or database modification during A–B–C.

Owner clarified on 2026-11-28 that deletion of the previous catalog was deliberate and must not be treated as an obstacle. New code space UNIFIED is separate from previous catalogue; native runtime selection still must be wired for the new course, not a legacy recovery task.

## تعليمات التنفيذ الملزمة — 2026-11-30

هذه تعليمات كفاءة التنفيذ للخطة V2 المعتمدة، وليست خطة بديلة. لا تضيف شروط قبول ولا تلغي أي شرط إغلاق أصلي.

### آلية التنفيذ والتسلسل

1. استأنف من أول درس غير مغلق بعد آخر Checkpoint مثبت في GitHub، وفق الفهرس العربي الموحد 130 درسًا/19 وحدة.
2. افتح الدرس الموجود في النظام وصفحاته في الكتب الأصلية المرفقة؛ قارن العنوان والمحتوى والأهداف والمهارات والمفاهيم والأمثلة والأنشطة والرسوم والأسئلة.
3. أصلح الناقص والخاطئ فقط واحتفظ بالصحيح. صحح اسم الدرس عند الحاجة. لا تنشئ الدرس من الصفر إلا إذا كان غير موجود فعليًا في البرنامج ضمن نطاق V2 الجديد؛ لا تستعد الدروس القديمة المحذوفة.
4. نفذ A وB وC بصورة متصلة مع الفحوص الخفيفة وكتابة الاختبارات دون تشغيلها، وفق الخطة.
5. أغلق الدرس بأدلته وCheckpoint وCommit مثبت على GitHub ثم انتقل مباشرة إلى التالي. ممنوع الانتقال العشوائي أو تقديم درس لاحق على الحالي.
6. لا تعد فتح الدروس المغلقة أو إعادة فحصها دون سبب تقني واضح. استمر حتى آخر درس G11-130.

الدرس الموجود بالكامل من حيث الاسم قد لا يحقق الهدف التعليمي أو المهارة، فيصحح الناقص والخاطئ. الدرس الموجود جزئيًا قد يختلف اسمه أو يغطي بعض الأهداف والمهارات فقط، فيصحح اسمه ويستكمل مع حفظ الصحيح. الدرس المكتمل أكاديميًا يحتفظ بمحتواه. لا يعني اختلاف الاسم غياب الدرس ولا تطابق الاسم اكتماله.

قراءة محلية من الكتب المرفقة ← مقارنة ← تصحيح واستكمال ← كتابة الاختبارات والفحص الخفيف ← Evidence/Checkpoint/Commit على GitHub ← إغلاق الدرس ← الدرس التالي.

### المصادر والأدوات وكفاءة التنفيذ

- جهز مصادر الوحدة كاملة مسبقًا، واقرأ المكونات والملفات المشتركة مرة واحدة ما دامت لم تتغير. اجمع القراءات المتاحة بالتوازي وأعد استخدام الأدلة التي سبق التحقق منها.
- استخدم الكتب المرفقة أولًا، والجهاز عبر Desktop Commander عند الحاجة إلى مصدر غير متاح في المرفقات. لا تستخدم TinyFish.
- نفذ التعديلات مباشرة على فرع GitHub النشط، وقلل استدعاءات الكتابة المتتابعة واجمع تعديلات كل درس قدر الإمكان في Commit إغلاق واحد واضح. لا تكرر تنزيل المصادر أو جردها أو فحص المكونات الموجودة دون داعٍ.
- Reuse: استخدم المحرك الموجود إذا دعم المهارة ونوع الإجابة والتصحيح. Extend: أضف عائلة تدريب أو قاعدة للمحرك الموجود عند نقص محدد. New Engine: محرك جديد فقط لآلية تعليمية مختلفة فعليًا لا تدعمها توسعة مناسبة.
- استخدم المكونات والرسوم المشتركة عندما تحقق الوظيفة التعليمية نفسها وتغطي عناصر المصدر. لا تخفف التغطية أو صحة الرياضيات لزيادة السرعة.
- عند تعذر الوصول إلى Cool-down الأصلي المخصص للمعلم، ألف Cool-down أصليًا من محتوى الدرس والهدف والمهارة دون ادعاء الاطلاع على الأصل، ولا تتوقف لهذا السبب.

### آلية الحفظ المجمّع على GitHub (ملزمة)

- جهّز تعديلات الدرس كاملة قبل الكتابة. للملفات الكبيرة أو التعديلات المتعددة، ارفع الملفات المتغيرة كـ Git Blobs منفصلة في دفعات متوازية مناسبة لحدود الأدوات، واحتفظ بمعرفات SHA الناتجة. لا ترسل محتويات الملفات الكبيرة كلها داخل طلب Tree واحد، ولا تتجاوز حد استدعاءات الأدوات في دفعة واحدة.
- اجمع مراجع Blobs في Git Tree مبني على آخر Commit للفرع النشط، ثم أنشئ Commit إغلاق واحد للدرس وحدّث مرجع الفرع دون force. أعد استخدام Blobs التي نجح رفعها بدل إعادة إرسالها. لا تعتبر الدرس مغلقًا إلا بعد نجاح تحديث الفرع وحفظ الأدلة والـCheckpoint وفق شروط الخطة.
- إذا فشل النقل، تحقق من حالة الفرع ومن نتائج عمليات الحفظ، ثم استأنف الجزء المتبقي فقط. لا تعِد قراءة المصادر أو إعادة توليد المحتوى أو تكرار الملفات المحفوظة بسبب خطأ اتصال. لا تنسب خطأ اتصال أو حد استدعاءات الأدوات إلى حصة GitHub دون دليل.
- هذه آلية نقل وحفظ فقط؛ لا تغير شروط الإغلاق أو تسلسل الدروس أو تأجيل تشغيل الاختبارات إلى Stage D. المستهدف التشغيلي متوسط ثلاث دقائق للدرس بعد تجهيز الوحدة، دون إغلاق ناقص أو ادعاء قياسات غير متاحة.

### الفحوص والاختبارات

- نفذ الفحوص الخفيفة المحددة في A–B–C: الصحة الرياضية والمنطقية، JSON schema والروابط والمفاتيح وبنية البيانات.
- اكتب الاختبارات المطلوبة وسجل WRITTEN_NOT_RUN. لا تشغل حزم الاختبارات أو Full Build أو CI أو Playwright أو Stage D في هذه المرحلة. لا تدع اجتياز اختبارات لم تشغل.
- لا مزامنة كاملة ولا فحوص متكررة دون سبب تقني واضح. أصلح الخطأ الحقيقي المكتشف الذي يمنع تشغيل الدرس.

### الاستمرارية والتقارير

- لا تتوقف بعد كل درس لإصدار تقرير أو انتظار أمر جديد؛ أغلق A–B–C وانتقل مباشرة إلى التالي. لا يوجد شرط جلسة واحدة = درس واحد.
- نفذ الوحدة كاملة بالتسلسل، وأصدر تقريرًا مختصرًا مجمعًا عند حدود الوحدة، ثم استمر إلى الوحدة التالية دون انتظار موافقة. استمر في الجلسة نفسها ما دام التنفيذ ممكنًا، حتى نهاية الصف.
- سجل StartedUtc وClosedUtc وDurationSeconds وDesktopCalls وGitHubCalls وModifiedPaths وTestsWritten وTestsRun بدقة. لا تخترع توقيتًا تاريخيًا. قس الأداء الحقيقي بعدد الدروس المغلقة والزمن والاستدعاءات.
- لا توقف اختياريًا، ولا خطوات أو متطلبات إضافية، ولا تخفيض لشروط الإغلاق. لا تبدأ Stage D أو النشر أو تعديل قاعدة الإنتاج ضمن A–B–C.

**التحضير على مستوى الوحدة، والتصحيح والإغلاق على مستوى الدرس، والتقرير على مستوى الوحدة، والاستمرار على مستوى الصف بالكامل.**
