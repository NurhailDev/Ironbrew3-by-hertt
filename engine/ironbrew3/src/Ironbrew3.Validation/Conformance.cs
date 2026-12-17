// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using System.Reflection;

namespace Ironbrew3.Validation;

internal class Conformance
{
    private const string TestsDirectory = "Tests/Conformance/";

    [Test]
    public void All()
    {
        var failed = false;
        var testMax = 0;
        var testsPassed = 0;

        var testCount = Directory.GetFiles("Tests\\Conformance").Length;
        
        foreach (var file in Directory.GetFiles("Tests\\Conformance"))
        {
            if (file.Contains("knownIssues"))
                continue;
            
            Console.WriteLine("---------------------------");
            
            testMax++;
            
            var (passed, exception) = Testing.TestFile(file, testCount);

            if (passed)
            {
                testsPassed++;
                continue;
            }

            Console.WriteLine(exception);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("< TEST FAILED >");
            Console.ForegroundColor = Constants.DEFAULT_COLOR;
            
            failed = true;
        }

        if (!failed)
            Assert.Pass($"All tests passed {testsPassed}/{testMax}");
        else
            Assert.Fail($"All tests did not pass {testsPassed}/{testMax}");
    }
    
    [Test]
    public void assert()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void attrib()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void basic()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void bitwise()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void calls()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void clear()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void constructs()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void datetime()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void ifelseexpr()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void iter()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    //[Test]
    public void knownIssues()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void literals()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void math()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void move()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void pm()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void spack()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void strconv()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void utf8()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
    
    [Test]
    public void vararg()
    {
        var (passed, exception) = Testing.TestFile(Testing.Format(TestsDirectory, MethodBase.GetCurrentMethod()!.Name));

        if (passed)
        {
            Assert.Pass("Test passed");
        }
        else
        {
            Assert.Fail(exception);
        }
    }
}