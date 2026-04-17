using QuantityMeasurementAppModelLayer.Entity;
using QuantityMeasurementAppRepositoryLayer.Data;
using QuantityMeasurementAppRepositoryLayer.Interface;

namespace QuantityMeasurementAppRepositoryLayer.Database;

public class QuantityMeasurementRepository : IQuantityMeasurementRepository
{
    private readonly UserDbContext _context;

    public QuantityMeasurementRepository(UserDbContext context)
    {
        _context = context;
    }

    public void Register(UserEntity user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public void UpdateUser(UserEntity user)
    {
        _context.Users.Update(user);
        _context.SaveChanges();
    }

    public UserEntity? GetUserbyName(string name)
        => _context.Users.FirstOrDefault(u => u.UserName == name);

    public UserEntity? GetUserByEmail(string email)
        => _context.Users.FirstOrDefault(u => u.Email == email);

    public UserEntity? GetUserByGoogleId(string googleId)
        => _context.Users.FirstOrDefault(u => u.GoogleId == googleId);

    public void SaveToDatabase(QuantityMeasurementEntity quantity)
    {
        _context.Quantity.Add(quantity);
        _context.SaveChanges();
    }

    public IEnumerable<QuantityMeasurementEntity> GetMyDatabase(int userId)
        => _context.Quantity.Where(u => u.UserId == userId).ToList();
}
