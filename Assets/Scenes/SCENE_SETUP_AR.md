إعداد المشهد Main:
1) أنشئ Plane بمقياس 100×100 وأضف Collider.
2) أنشئ Vehicle عند (0, 1, 0)، أضف Rigidbody وVehicleController.
3) اجعل Rigidbody كتلة 1450، وأوقف Use Gravity؟ لا، اترك الجاذبية مفعلة.
4) أضف WheelUnit لأربعة GameObjects أبناء، مواضع تقريبية: X=±0.79، Z=±1.325، Y=0.45.
5) اجعل العجلتين الخلفيتين drivenWheel=true واربط العجلات بالـ VehicleController.
6) أضف مجسم السيارة المرئي كـ vehicleBody، وتأكد أن محور +Z هو الأمام.
7) أضف Camera مع VehicleCamera واربط target بجسم السيارة.
8) ضع Canvas مع أزرار لمس، واربط أحداث Pointer Down/Up بالدوال في MobileDriveInput.
9) أنشئ Build Android بعد ضبط Package Name وOrientation وMinimum API وفق الأجهزة المستهدفة.
