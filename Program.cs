using System;
using System.Collections.Generic;
namespace TransportApp{
    // 1. الكلاس الأب: مركبة عامة (الفكرة اللي اقترحتها أنت)
    public class Vehicle
    {
        public string Name { get; set; }
        public decimal Height { get; set; }
        public decimal Width { get; set; }
        public decimal ConsumingByHour { get; set; } // معدل الاستهلاك

        // حطينا virtual عشان الأبناء يعدلوا عليها براحتهم (Override)
        public virtual decimal CalculateCost(decimal hours)
        {
            return hours * ConsumingByHour;
        }
    }
    
    // 2. الابن الأول: النقل البحري (الجدول الأول بتاعك)
    public class SeaTransport : Vehicle
    {
        public string MachineType { get; set; } // خاص بالبحر بس

        // عملنا override عشان نعدل الحسبة ونضيف رسوم الميناء
        public override decimal CalculateCost(decimal hours)
        {
            decimal baseCost = base.CalculateCost(hours); // حسبة الأب الافتراضية
            return baseCost + 500; // زودنا 500 جنيه رسوم ميناء
        }
    }
    
    // 3. الابن الثاني: النقل البري (عشان نثبت الـ Polymorphism مستقبلاً)
    public class LandTransport : Vehicle
    {
        // عملنا override عشان نعدل الحسبة ونضيف رسوم البوابات والكارتة
        public override decimal CalculateCost(decimal hours)
        {
            decimal baseCost = base.CalculateCost(hours); // حسبة الأب الافتراضية
            return baseCost + 100; // زودنا 100 جنيه كارتة
        }
    }
    
    // الكلاس الأساسي اللي الكومبيلر بيشغله
    class Program
    {
        static void Main(string[] args)
        {
            // لستة عامة شايلة كل أنواع المركبات تحت اسم الأب المشترك (Vehicle)
            List<Vehicle> myFleet = new List<Vehicle>();

            // ضفنا سفينة وضفنا تريلا
            myFleet.Add(new SeaTransport { Name = "سفينة الإسكندرية (Sea)", ConsumingByHour = 200 });
            myFleet.Add(new LandTransport { Name = "تريلا القاهرة (Land)", ConsumingByHour = 50 });

            Console.WriteLine("--- حساب تكاليف الأسطول لـ 5 ساعات تشغيل --- \n");

            // هنا السحر (الـ Polymorphism)
            // سطر واحد بيلف على الكل وكل مركبة بتحسب بطريقتها
            foreach (var vehicle in myFleet)
            {
                decimal totalCost = vehicle.CalculateCost(5); 
                
                Console.WriteLine($"المركبة: {vehicle.Name} -> التكلفة الكلية: {totalCost} جنيه");
            }
        }
    }
}