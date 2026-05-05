using CorporateHierarchy.Application;
using CorporateHierarchy.Domain;

IHierarchyAnalyzer analyzer = new HierarchyAnalyzer();

var root = new Department("CEO")
{
    Left = new Department("TI")
    {
        Left = new Department("Dev"),
        Right = new Department("Ops")
    },
    Right = new Department("RH")
    {
        Left = new Department("Recrutamento")
    }
};

Console.WriteLine("Analise de Hierarquia Corporativa");
Console.WriteLine("---------------------------------");
Console.WriteLine($"Profundidade maxima: {analyzer.GetMaxDepth(root)}");
Console.WriteLine($"Total de departamentos: {analyzer.CountDepartments(root)}");
Console.WriteLine($"Departamento com mais subordinados diretos: {analyzer.FindDepartmentWithMostDirectReports(root)}");
