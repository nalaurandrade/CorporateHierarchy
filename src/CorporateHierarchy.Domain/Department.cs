namespace CorporateHierarchy.Domain;

public class Department
{
    public Department(string name)
    {
        Name = name;
    }

    public string Name { get; set; }

    public Department? Left { get; set; }

    public Department? Right { get; set; }
}
