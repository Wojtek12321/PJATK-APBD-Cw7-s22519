using WebApplication7.DTOs;

namespace WebApplication7.Services;

public interface IZadanieService
{
    Task<IEnumerable<GetAllResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<GetByIdResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<PostResponse> CreateAsync(PostRequest request, CancellationToken cancellationToken);
    
    Task UpdateAsync(int id, PutRequest request, CancellationToken cancellationToken);
    
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}