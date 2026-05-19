using Microsoft.EntityFrameworkCore;
using WebApplication7.DTOs;
using WebApplication7.Infrastructure;
using WebApplication7.Exceptions;
using WebApplication7.Models;

namespace WebApplication7.Services;

public class ZadanieService(AppDbContext ctx) : IZadanieService
{
    public async Task<IEnumerable<GetAllResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.PCs
            .Select(pc => new GetAllResponse(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock
            ))
            .ToListAsync(cancellationToken);
    }
    
    public async Task<GetByIdResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await ctx.PCs
            .Where(p => p.Id == id)
            .Select(p => new GetByIdResponse(
                p.Id,
                p.Name,
                p.Weight,
                p.Warranty,
                p.CreatedAt,
                p.Stock,
                p.PCComponents.Select(pcComp => new PcComponentItemResponse(
                    pcComp.Amount,
                    new ComponentResponse(
                        pcComp.Component.Code,
                        pcComp.Component.Name,
                        pcComp.Component.Description,
                        new ManufacturerResponse(
                            pcComp.Component.ComponentManufacturer.Id,
                            pcComp.Component.ComponentManufacturer.Abbreviation,
                            pcComp.Component.ComponentManufacturer.FullName,
                            pcComp.Component.ComponentManufacturer.FoundationDate
                        ),
                        new TypeResponse(
                            pcComp.Component.ComponentType.Id,
                            pcComp.Component.ComponentType.Abbreviation,
                            pcComp.Component.ComponentType.FullName
                        )
                    )
                ))
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found");

        return pc;
    }
    
    public async Task<PostResponse> CreateAsync(PostRequest request, CancellationToken cancellationToken)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        ctx.PCs.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PostResponse(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock
        );
    }
    
    public async Task UpdateAsync(int id, PutRequest request, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.PCs
            .Where(e => e.Id == id)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(e => e.Name, request.Name)
                    .SetProperty(e => e.Weight, request.Weight)
                    .SetProperty(e => e.Warranty, request.Warranty)
                    .SetProperty(e => e.CreatedAt, request.CreatedAt)
                    .SetProperty(e => e.Stock, request.Stock),
                cancellationToken
            );

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }
    
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.PCs
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }
}