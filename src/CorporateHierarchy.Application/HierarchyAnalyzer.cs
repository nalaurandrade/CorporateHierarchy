using CorporateHierarchy.Domain;

namespace CorporateHierarchy.Application;

public class HierarchyAnalyzer : IHierarchyAnalyzer
{
    public int GetMaxDepth(Department? root)
    {
        if (root is null)
        {
            return 0;
        }

        return 1 + Math.Max(GetMaxDepth(root.Left), GetMaxDepth(root.Right));
    }

    public int CountDepartments(Department? root)
    {
        if (root is null)
        {
            return 0;
        }

        return 1 + CountDepartments(root.Left) + CountDepartments(root.Right);
    }

    public string? FindDepartmentWithMostDirectReports(Department? root)
    {
        if (root is null)
        {
            return null;
        }

        var bestDepartment = root;
        var bestDirectReports = CountDirectReports(root);

        Traverse(root);

        return bestDepartment.Name;

        void Traverse(Department department)
        {
            var directReports = CountDirectReports(department);

            if (directReports > bestDirectReports)
            {
                bestDepartment = department;
                bestDirectReports = directReports;
            }

            if (department.Left is not null)
            {
                Traverse(department.Left);
            }

            if (department.Right is not null)
            {
                Traverse(department.Right);
            }
        }
    }

    private static int CountDirectReports(Department? department)
    {
        if (department is null)
        {
            return 0;
        }

        var count = 0;

        if (department.Left is not null)
        {
            count++;
        }

        if (department.Right is not null)
        {
            count++;
        }

        return count;
    }
}
