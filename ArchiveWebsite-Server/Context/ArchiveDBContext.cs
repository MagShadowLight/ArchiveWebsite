using System;
using System.Collections.Generic;
using ArchiveWebsite_Server.Data;
using ArchiveWebsite_Server.Enums;
using ArchiveWebsite_Server.Migrations;
using ArchiveWebsite_Server.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiveWebsite_Server.Context;

public partial class ArchiveDBContext : DbContext
{
    public ArchiveDBContext()
    {
    }

    public ArchiveDBContext(DbContextOptions<ArchiveDBContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<SoftwareCategory>()
            .HasKey(sc => new { sc.SoftwareId, sc.CategoryId });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

public DbSet<ArchiveWebsite_Server.Models.Software> Software { get; set; } = default!;

public DbSet<ArchiveWebsite_Server.Models.SoftwareVersion> SoftwareVersion { get; set; } = default!;

public DbSet<ArchiveWebsite_Server.Models.Screenshot> Screenshot { get; set; } = default!;

public DbSet<ArchiveWebsite_Server.Models.Category> Category { get; set; } = default!;

public DbSet<ArchiveWebsite_Server.Models.VersionFile> VersionFile { get; set; } = default!;
}
