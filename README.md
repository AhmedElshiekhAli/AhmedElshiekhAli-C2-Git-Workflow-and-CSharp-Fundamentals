# AhmedElshiekhAli-C2-Git-Workflow-and-CSharp-Fundamentals
Assignment repo for assignment/1-16 ([C2] Git Workflow and CSharp Fundamentals)
## فكره المشروع 
يستقبل البرنامج بيانات الموظف الشهرية (الاسم، الراتب الأساسي، إجمالي المبيعات، قيمة المرتجعات، والمستهدف الشهري)، ثم يطبق قواعد العمل المعتمدة للتحقق من البيانات وإصدار تقرير مالي وتقييم أداء واضح للموظف.
-------------------------------
## قواعد التحقق من المدخلات (Data Validation)
يتم فحص المدخلات بالترتيب التالي، وعند وجود أي قيمة غير صالحة يطبع البرنامج رسالة الخطأ المحددة ويتوقف دون طباعة التقرير:

1. **الراتب الأساسي أقل من صفر:** `Error: Basic salary cannot be negative.`
2. **إجمالي المبيعات أقل من صفر:** `Error: Gross sales cannot be negative.`
3. **قيمة المرتجعات أقل من صفر:** `Error: Returned products value cannot be negative.`
4. **قيمة المرتجعات أكبر من إجمالي المبيعات:** `Error: Returned products value cannot exceed gross sales.`
5. **المستهدف الشهري أقل من أو يساوي صفر:** `Error: Monthly target must be greater than zero.`
-----------------------------------
## BusinessRules
![photo](Evidence/BusinessRules.png)
-----------------------------
## How Work 
## command = dotnet run in power shell 
------------------------------------


