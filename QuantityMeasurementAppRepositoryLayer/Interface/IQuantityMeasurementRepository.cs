using QuantityMeasurementAppModelLayer.Entity;

namespace QuantityMeasurementAppRepositoryLayer.Interface
{
    public interface IQuantityMeasurementRepository
    {
        void Register(UserEntity user);
        void UpdateUser(UserEntity user);
        UserEntity? GetUserbyName(string name);
        UserEntity? GetUserByEmail(string email);
        UserEntity? GetUserByGoogleId(string googleId);
        IEnumerable<QuantityMeasurementEntity> GetMyDatabase(int userId);
        void SaveToDatabase(QuantityMeasurementEntity quantity);
    }
}
