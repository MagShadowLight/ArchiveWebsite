using System.ComponentModel;
using ArchiveWebsite_Server.Context;
using ArchiveWebsite_Server.DTO;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace ArchiveWebsite_Server.Tools;

[McpServerToolType]
public class SoftwareTools
{
    private ArchiveDBContext _context;

    public SoftwareTools(ArchiveDBContext context)
    {
        _context = context;
    }
    [McpServerTool(Name = "Get_All_Softwares")]
    [Description("Get all softwares from the database")]
    public async Task<List<SoftwareDTO>> GetAllSoftwares(CancellationToken ct)
    {
        try
        {
            return await _context.Software
                .AsNoTracking()
                .Select(s => new SoftwareDTO(
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.ShortDescription,
                    s.Description,
                    s.SourceCodeUrl,
                    s.License,
                    s.CreatedAt,
                    s.UpdatedAt,
                    s.Versions.Select(v => new SoftwareVersionDTO(
                        v.Id,
                        v.VersionNumber,
                        v.ReleaseNote,
                        v.ReleaseDate)).ToList(),
                    s.SoftwareCategories.Select(sc => new CategoryDTO(
                        sc.Category.Id,
                        sc.Category.Name,
                        sc.Category.Description,
                        sc.Category.BackgroundColor,
                        sc.Category.TextColor,
                        sc.Category.ParentCategoryId)).ToList()))
                .ToListAsync(ct);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null!;
        }
    }

    [McpServerTool(Name = "Get_Software_By_Name")]
    [Description("Get software by name")]
    public async Task<SoftwareDTO> GetSoftwareByName(CancellationToken ct, string name)
    {
        try
        {
            return await _context.Software
                .AsNoTracking()
                .Where(s => s.Name == name)
                .Select(s => new SoftwareDTO(
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.ShortDescription,
                    s.Description,
                    s.SourceCodeUrl,
                    s.License,
                    s.CreatedAt,
                    s.UpdatedAt,
                    s.Versions.Select(v => new SoftwareVersionDTO(
                        v.Id,
                        v.VersionNumber,
                        v.ReleaseNote,
                        v.ReleaseDate)).ToList(),
                    s.SoftwareCategories.Select(sc => new CategoryDTO(
                        sc.Category.Id,
                        sc.Category.Name,
                        sc.Category.Description,
                        sc.Category.BackgroundColor,
                        sc.Category.TextColor,
                        sc.Category.ParentCategoryId)).ToList()))
                .FirstOrDefaultAsync(ct);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null!;
        }
    }

    [McpServerTool(Name = "Get_Software_By_Keywords")]
    [Description("Get softwares by keywords")]
    public async Task<SoftwareDTO> GetSoftwareByKeywords(CancellationToken ct, string keywords)
    {
        try
        {
            return await _context.Software
                .Select(s => new SoftwareDTO(
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.ShortDescription,
                    s.Description,
                    s.SourceCodeUrl,
                    s.License,
                    s.CreatedAt,
                    s.UpdatedAt,
                    s.Versions.Select(v => new SoftwareVersionDTO(
                        v.Id,
                        v.VersionNumber,
                        v.ReleaseNote,
                        v.ReleaseDate)).ToList(),
                    s.SoftwareCategories.Select(sc => new CategoryDTO(
                        sc.Category.Id,
                        sc.Category.Name,
                        sc.Category.Description,
                        sc.Category.BackgroundColor,
                        sc.Category.TextColor,
                        sc.Category.ParentCategoryId)).ToList()))
                .Where(s => s.Description.Contains(keywords))
                .FirstOrDefaultAsync(ct)!;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null!;
        }
    }

    [McpServerTool(Name = "Get_Recent_Softwares")]
    [Description("Get recent softwares")]
    public async Task<List<SoftwareDTO>> GetRecentSoftware(CancellationToken ct)
    {
        try
        {
            return await _context.Software
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new SoftwareDTO(
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.ShortDescription,
                    s.Description,
                    s.SourceCodeUrl,
                    s.License,
                    s.CreatedAt,
                    s.UpdatedAt,
                    s.Versions.Select(v => new SoftwareVersionDTO(
                        v.Id,
                        v.VersionNumber,
                        v.ReleaseNote,
                        v.ReleaseDate)).ToList(),
                    s.SoftwareCategories.Select(sc => new CategoryDTO(
                        sc.Category.Id,
                        sc.Category.Name,
                        sc.Category.Description,
                        sc.Category.BackgroundColor,
                        sc.Category.TextColor,
                        sc.Category.ParentCategoryId)).ToList()))
                .ToListAsync(ct);
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null!;
        }
    }

    [McpServerTool(Name = "Get_Software_By_Category")]
    [Description("Get software by category")]
    public async Task<List<SoftwareDTO>> GetSoftwareByCategory(string categoryName, CancellationToken ct)
    {
        return await _context.Software
            .Where(s => s.SoftwareCategories.Any(sc => sc.Category.Name == categoryName))
            .Select(s => new SoftwareDTO(
                s.Id,
                s.Name,
                s.Slug,
                s.ShortDescription,
                s.Description,
                s.SourceCodeUrl,
                s.License,
                s.CreatedAt,
                s.UpdatedAt,
                s.Versions.Select(v => new SoftwareVersionDTO(
                    v.Id,
                    v.VersionNumber,
                    v.ReleaseNote,
                    v.ReleaseDate)).ToList(),
                s.SoftwareCategories.Select(sc => new CategoryDTO(
                    sc.Category.Id,
                    sc.Category.Name,
                    sc.Category.Description,
                    sc.Category.BackgroundColor,
                    sc.Category.TextColor,
                    sc.Category.ParentCategoryId)).ToList()))
            .ToListAsync(ct);
    }
    
}