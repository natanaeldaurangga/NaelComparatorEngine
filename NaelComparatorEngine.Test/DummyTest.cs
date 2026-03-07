using System.Linq.Expressions;

namespace NaelComparatorEngine.Test;


public class DummyTest
{

    // private static string 

    [Fact]
    public void TestObject()
    {
        var parameter = Expression.Parameter(typeof(DateTime), "x");
        // TODO: gunakan Expression builder untuk Comparator
        var constant = Expression.Constant(
            new DateTime(2024,1,1),
            typeof(DateTime));

        var body = Expression.GreaterThan(parameter, constant);

        var lambda = Expression.Lambda<Func<DateTime ,bool>>(body, parameter);
        var predicate = lambda.Compile();
        Assert.True(predicate(DateTime.Now));
        Assert.False(predicate(DateTime.Now.AddYears(-5)));
    }
}
