using QuantityMeasurementAppModelLayer.DTOs;

namespace QuantityMeasurementAppBusinessLayer.Interface
{
    public interface IAuthService
    {
        AuthResponseDTO Register(RegisterDTO dto);
        AuthResponseDTO Login(LoginDTO dto);
      
    }
}
