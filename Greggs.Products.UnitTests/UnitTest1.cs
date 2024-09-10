using System;
using Xunit;

namespace Greggs.Products.UnitTests;

public class UnitTest1
{
    [Fact(Skip = "this is default test and is being skipped")]
    public void Test1()
    {
        throw new NotImplementedException("We have no tests :-(");
    }
}