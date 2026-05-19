using Cw7.DTOs;
using Cw7.Exceptions;
using Cw7.Infrastructure;
using Cw7.Models;
using Microsoft.EntityFrameworkCore;

namespace Cw7.Services;

public class PcService (DatabaseContext ctx): IPcService
{
    public async Task<IEnumerable<PcResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.Pcs
            .Select(p => new PcResponse(
                p.Id,
                p.Name,
                p.Weight,
                p.Warranty,
                p.CreatedAt,
                p.Stock
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<PcDetailsResponse> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken)
    {
        return await ctx.Pcs
            .Where(p => p.Id == id)
            .Select(p => new PcDetailsResponse(
                p.Id,
                p.Name,
                p.Weight,
                p.Warranty,
                p.CreatedAt,
                p.Stock,
                p.PcComponents.Select(pc => new ComponentResponse(pc.ComponentCode, pc.Component.Name, pc.Amount))
            ))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"PC with id {id} not found");
    }

    public async Task<PcResponse> AddAsync(CreatePcRequest request, CancellationToken cancellationToken)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        ctx.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PcResponse(pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock);
    }

    public async Task UpdateAsync(int id, UpdatePcRequest request, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.Pcs
            .Where(p => p.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.Name, request.Name)
                .SetProperty(p => p.Weight, request.Weight)
                .SetProperty(p => p.Warranty, request.Warranty)
                .SetProperty(p => p.CreatedAt, request.CreatedAt)
                .SetProperty(p => p.Stock, request.Stock),
                cancellationToken
            );

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.Pcs
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {id} not found");
        }
    }
}