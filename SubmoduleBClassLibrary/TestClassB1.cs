namespace SubmoduleBClassLibrary;

public interface ITestClassB1
{
    string GetMyString();
}

public class TestClassB1: ITestClassB1
{
    public string GetMyString()
    {
        return "Hello from TestClassB1 in SubmoduleBClassLibrary";
    }
}