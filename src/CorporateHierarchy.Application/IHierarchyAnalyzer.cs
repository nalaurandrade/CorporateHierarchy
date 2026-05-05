using CorporateHierarchy.Domain;

namespace CorporateHierarchy.Application;

public interface IHierarchyAnalyzer
{
    int GetMaxDepth(Department? root);

    int CountDepartments(Department? root);

    string? FindDepartmentWithMostDirectReports(Department? root);
}
