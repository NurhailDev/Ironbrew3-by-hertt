// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace Ironbrew3.Validation;

internal class Staging
{
    private const string TestsDirectory = "Tests/Staging/";
    
    [Test]
    public void All()
    {
        var failed = false;
        var testMax = 0;
        var testsPassed = 0;

        var testCount = Directory.GetFiles("Tests\\Staging").Length;
        
        foreach (var file in Directory.GetFiles("Tests\\Staging"))
        {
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

    /* Separated tests */
    
    [Test]
    public void AndOr()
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
    public void Arithmetic()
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
    public void BasicJump()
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
    public void Booleans()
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
    public void Closure()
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
    public void Concat()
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
    public void Conditions()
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
    public void ForLoops()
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
    public void GenericFor()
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
    public void NumericFor()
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
    public void Globals()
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
    public void HelloWorld()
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
    public void LOADN()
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
    public void LOADNIL()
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
    public void Namecall()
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
    public void Returns()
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
    public void SetList()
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
    public void Tables()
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
    public void Unary()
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
    public void Varargs()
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
    public void WhileRepeat()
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
    public void FinalLoopTest()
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