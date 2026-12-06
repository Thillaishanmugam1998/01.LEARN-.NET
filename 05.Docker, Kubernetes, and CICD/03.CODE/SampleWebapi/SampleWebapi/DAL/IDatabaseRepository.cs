namespace DAL;

public interface IDatabaseRepository
{
    bool TestConnection(string connectionString);
}

