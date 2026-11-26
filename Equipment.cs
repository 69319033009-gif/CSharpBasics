namespace CSharpBasics;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public bool IsAvailable { get; set; }

    public Equipment(int id, string name, string category, bool isAvailable = true)
    {
        Id = id;
        Name = name;
        Category = category;
        IsAvailable = isAvailable;
    }

    public override string ToString() =>
        $"{Id,3} | {Name,-25} | {Category,-12} | {(IsAvailable ? "ว่าง" : "ถูกยืม")}";
}
