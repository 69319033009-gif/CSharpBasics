using CSharpBasics;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ขั้นตอนที่ 3: สร้างรายการอุปกรณ์ครบ 10 รายการ (4 ประเภท)
var items = new List<Equipment>
{
    new(1, "โน้ตบุ๊ก Dell Latitude", "คอมพิวเตอร์"),
    new(2, "โปรเจกเตอร์ Epson", "โสตทัศน์", false),
    new(3, "Arduino Uno", "ไมโครคอนโทรลเลอร์"),
    new(4, "เมาส์ไร้สาย Logitech", "คอมพิวเตอร์"),
    new(5, "คีย์บอร์ด Mechanical", "คอมพิวเตอร์", false),
    new(6, "ลำโพงบลูทูธ JBL", "โสตทัศน์"),
    new(7, "ไมโครโฟนไร้สาย Shure", "โสตทัศน์"),
    new(8, "ESP32 DevKit", "ไมโครคอนโทรลเลอร์"),
    new(9, "Raspberry Pi 4", "ไมโครคอนโทรลเลอร์", false),
    new(10, "เราเตอร์ Wi-Fi 6", "เครือข่าย")
};

Console.WriteLine("=== อุปกรณ์ทั้งหมด ===");
foreach (var e in items)
    Console.WriteLine(e);

// ขั้นตอนที่ 4: ใช้ LINQ จัดการข้อมูล
// 1) อุปกรณ์ที่ว่าง เรียงตามชื่อ
var available = items.Where(e => e.IsAvailable)
                     .OrderBy(e => e.Name);
Console.WriteLine("\n=== อุปกรณ์ที่ว่าง ===");
foreach (var e in available) Console.WriteLine(e);

// 2) นับจำนวนตามประเภท
var byCategory = items.GroupBy(e => e.Category)
                      .Select(g => new { Category = g.Key, Count = g.Count() });
Console.WriteLine("\n=== จำนวนตามประเภท ===");
foreach (var g in byCategory) Console.WriteLine($"{g.Category}: {g.Count} รายการ");

// 3) ค้นหาด้วยคำค้น
Console.Write("\nค้นหาชื่ออุปกรณ์: ");
string keyword = Console.ReadLine() ?? "";
var found = items.Where(e => e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
foreach (var e in found) Console.WriteLine(e);

// ขั้นตอนที่ 5: เขียนเมธอดแบบ async
Console.WriteLine("\nกำลังโหลดข้อมูล...");
int total = await CountFromServerAsync(items);
Console.WriteLine($"โหลดเสร็จ พบ {total} รายการ");

// ขั้นตอนที่ 6: งานเพิ่มเติม (หาอุปกรณ์ที่ถูกยืมทั้งหมด และแสดงชื่ออุปกรณ์ที่ยาวที่สุด)
var borrowed = items.Where(e => !e.IsAvailable);
Console.WriteLine("\n=== อุปกรณ์ที่ถูกยืมทั้งหมด ===");
foreach (var e in borrowed) Console.WriteLine(e);

var longestNameEquipment = items.OrderByDescending(e => e.Name.Length).FirstOrDefault();
Console.WriteLine("\n=== ชื่ออุปกรณ์ที่ยาวที่สุด ===");
if (longestNameEquipment != null)
{
    Console.WriteLine($"{longestNameEquipment.Name} (ความยาว {longestNameEquipment.Name.Length} ตัวอักษร)");
}

// เมธอด static ต้องเขียนไว้ท้ายไฟล์ ต่อจากคำสั่งอื่นทั้งหมด
static async Task<int> CountFromServerAsync(List<Equipment> list)
{
    await Task.Delay(2000); // จำลองการรอเครื่องแม่ข่าย
    return list.Count;
}