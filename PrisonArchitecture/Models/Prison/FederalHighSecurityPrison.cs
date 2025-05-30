namespace PrisonArchitecture.Models.Prison;

public class FederalHighSecurityPrison(string name, int capacity) : FederalPrison(name, capacity), IHighSecurityPrison
{
    public void SetSecurityLevel()
    {
        throw new NotImplementedException();
    }
}