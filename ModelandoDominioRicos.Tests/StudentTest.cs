namespace ModelandoDominioRicos.Tests;
using ModelandoDominioRicos.Domain.Entities;

[TestClass]
public sealed class StudentTest
{
    [TestMethod]
    public void TestMethod1()
    {
        var student = new Student("luis", "Felipe", "01213", "test");
    }
}