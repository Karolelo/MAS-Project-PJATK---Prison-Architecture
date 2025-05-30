namespace PrisonArchitecture.Interfaces;

public interface IDataBaseOperations
{
    void SaveToDatabase();
    void RemoveFromDatabase();
    void UpdateInDatabase();
}