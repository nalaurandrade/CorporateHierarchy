using CorporateHierarchy.Application;
using CorporateHierarchy.Domain;

namespace CorporateHierarchy.Tests;

public class HierarchyAnalyzerTests
{
    private readonly IHierarchyAnalyzer _analyzer = new HierarchyAnalyzer();

    [Fact]
    public void GetMaxDepth_NullRoot_ReturnsZero()
    {
        Department? root = null;

        var result = _analyzer.GetMaxDepth(root);

        Assert.Equal(0, result);
    }

    [Fact]
    public void GetMaxDepth_SingleNode_ReturnsOne()
    {
        var root = new Department("CEO");

        var result = _analyzer.GetMaxDepth(root);

        Assert.Equal(1, result);
    }

    [Fact]
    public void GetMaxDepth_BalancedTree_ReturnsCorrectDepth()
    {
        var root = new Department("CEO")
        {
            Left = new Department("TI"),
            Right = new Department("RH")
        };

        var result = _analyzer.GetMaxDepth(root);

        Assert.Equal(2, result);
    }

    [Fact]
    public void GetMaxDepth_UnbalancedTree_ReturnsMaxPath()
    {
        var root = new Department("CEO")
        {
            Left = new Department("TI")
            {
                Left = new Department("DevOps")
            },
            Right = new Department("RH")
        };

        var result = _analyzer.GetMaxDepth(root);

        Assert.Equal(3, result);
    }

    [Fact]
    public void GetMaxDepth_DegradedTree_ReturnsLinearDepth()
    {
        var root = new Department("CEO")
        {
            Right = new Department("TI")
            {
                Right = new Department("DevOps")
                {
                    Right = new Department("SysAdmin")
                }
            }
        };

        var result = _analyzer.GetMaxDepth(root);

        Assert.Equal(4, result);
    }

    [Fact]
    public void CountDepartments_NullRoot_ReturnsZero()
    {
        Department? root = null;

        var result = _analyzer.CountDepartments(root);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CountDepartments_SingleNode_ReturnsOne()
    {
        var root = new Department("CEO");

        var result = _analyzer.CountDepartments(root);

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountDepartments_BalancedTree_ReturnsCorrectCount()
    {
        var root = new Department("CEO")
        {
            Left = new Department("TI"),
            Right = new Department("RH")
        };

        var result = _analyzer.CountDepartments(root);

        Assert.Equal(3, result);
    }

    [Fact]
    public void CountDepartments_ComplexTree_ReturnsCorrectCount()
    {
        var root = new Department("CEO")
        {
            Left = new Department("TI")
            {
                Left = new Department("Dev"),
                Right = new Department("Ops")
            },
            Right = new Department("RH")
        };

        var result = _analyzer.CountDepartments(root);

        Assert.Equal(5, result);
    }

    [Fact]
    public void FindDepartmentWithMostDirectReports_NullRoot_ReturnsNull()
    {
        Department? root = null;

        var result = _analyzer.FindDepartmentWithMostDirectReports(root);

        Assert.Null(result);
    }

    [Fact]
    public void FindDepartmentWithMostDirectReports_SingleNode_ReturnsThatNode()
    {
        var root = new Department("CEO");

        var result = _analyzer.FindDepartmentWithMostDirectReports(root);

        Assert.Equal("CEO", result);
    }

    [Fact]
    public void FindDepartmentWithMostDirectReports_BalancedTree_ReturnsRoot()
    {
        var root = new Department("CEO")
        {
            Left = new Department("TI"),
            Right = new Department("RH")
        };

        var result = _analyzer.FindDepartmentWithMostDirectReports(root);

        Assert.Equal("CEO", result);
    }

    [Fact]
    public void FindDepartmentWithMostDirectReports_ComplexTree_ReturnsFirstMaxDepartment()
    {
        var root = new Department("CEO")
        {
            Left = new Department("TI")
            {
                Left = new Department("Dev"),
                Right = new Department("Ops")
            },
            Right = new Department("RH")
            {
                Left = new Department("Recruiter")
            }
        };

        var result = _analyzer.FindDepartmentWithMostDirectReports(root);

        Assert.Equal("CEO", result);
    }
}
