using System;

public class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;
        Console.WriteLine(username == null ? "Username is not available" : username);
        Console.WriteLine(username ?? "Username is not available (checked using ??)");
        username ??= "DefaultUser";
        Console.WriteLine("Updated username: " + username);
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        NullOperations obj = new NullOperations();
        obj.PerformNullChecks();
    }
}

