using DAL;

namespace BAL;

/// <summary>
/// Business logic layer coordinating database connectivity checks.
/// </summary>
public class BusinessLogic : IBusinessLogic
{
    private readonly IDatabaseRepository _databaseRepository;

    /// <summary>
    /// Initializes a new instance of <see cref="BusinessLogic"/>.
    /// </summary>
    public BusinessLogic(IDatabaseRepository databaseRepository)
    {
        _databaseRepository = databaseRepository;
    }

    /// <inheritdoc />
    public bool TestConnection(string connectionString)
    {
        return _databaseRepository.TestConnection(connectionString);
    }
}

