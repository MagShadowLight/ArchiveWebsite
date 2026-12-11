using ArchiveWebsite_Server.Enums;
using ArchiveWebsite_Server.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiveWebsite_Server.Data;

public class SeedData
{
    public static void Populate(DbContext context, bool isSeedData)
    {
        
        if (!isSeedData)
            return;
        bool isDataExists = CheckDataExists(context);
        if (isDataExists)
            return;
        
        // Seed ID
        var Software1Id = Guid.Parse("237bfa93-2625-4651-b227-01e15c3da197");
        var Software2Id = Guid.Parse("5a1ce126-c974-4e90-9f49-c9564c9491d4");
        var Software3Id = Guid.Parse("5903b9ff-8488-4794-b2e1-eddf6130b7c6");
        
        var Version1Id = Guid.Parse("51a98b8b-fc66-4e37-9f2b-490452a40cfa");
        var Version2Id = Guid.Parse("227ed8b6-1ec5-4212-bd07-c56cf1f761a3");
        var Version3Id = Guid.Parse("ca7ed936-f26d-4415-b346-310115477482");

        var File1Id = Guid.Parse("2ed617b3-0d2f-419c-86c4-1e49cfb7cb62");
        var File2Id = Guid.Parse("6ca48e77-ea58-4436-909f-07716e42e8fe");
        var File3Id = Guid.Parse("36bdcac3-c96a-4e73-914a-1815afdcbdcc");
        
        var Screenshot1Id = Guid.Parse("f319b968-8568-4644-99a1-64efebff646a");
        var Screenshot2Id = Guid.Parse("a19291ba-0934-46f4-b7f0-162a643ce382");
        var Screenshot3Id = Guid.Parse("5b131ef2-cf3d-47ba-a2e0-207eb4d800da");
        
        var Category1Id = Guid.Parse("e0e98c65-16de-4f2d-b2d8-731266f0d2d5");
        var Category2Id = Guid.Parse("2d5b3540-16ad-45b1-9dd0-59d75933730f");
        var Category3Id = Guid.Parse("858b8131-d426-486b-8d5b-f8c7feb348f5");
        
        var createdAtSoftware1 = DateTime.UtcNow;
        var createdAtSoftware2 = DateTime.UtcNow;
        var createdAtSoftware3 = DateTime.UtcNow;
        var updatedAtSoftware1 = DateTime.UtcNow;
        var updatedAtSoftware2 = DateTime.UtcNow;
        var updatedAtSoftware3 = DateTime.UtcNow;
        var createdAtVersion1 = DateTime.UtcNow;
        var createdAtVersion2 = DateTime.UtcNow;
        var createdAtVersion3 = DateTime.UtcNow;
        
        
        
        
        // Seed Data
        context.Set<Category>().AddRange(
            new Category
            {
                Id = Category1Id,
                Name = "Category1",
                Description = "Description of Category1",
                BackgroundColor = "#0D21E0",
                TextColor = "#FFFFFF",
                ParentCategoryId = null,
            },
            new Category
            {
                Id = Category2Id,
                Name = "Category2",
                Description = "Description of Category2",
                BackgroundColor = "#C98EED",
                TextColor = "#000000",
                ParentCategoryId = null,
            },
            new Category
            {
                Id = Category3Id,
                Name = "Category3",
                Description = "Description of Category3",
                BackgroundColor = "#87007E",
                TextColor = "#000000",
                ParentCategoryId = null,
            });
        context.Set<Software>().AddRange(
            new Software()
            {
                Id = Software1Id,
                Name = "Software1",
                Slug = "software1",
                ShortDescription = "Short description for Software1",
                Description = "Description for Software1",
                SourceCodeUrl = "https://www.github.com/MagShadowLight/Software1",
                License = "MIT",
                CreatedAt = createdAtSoftware1,
                UpdatedAt = updatedAtSoftware1,
            },
            new Software()
            {
                Id = Software2Id,
                Name = "Software2",
                Slug = "software2",
                ShortDescription = "Short description for Software2",
                Description = "Description for Software2",
                SourceCodeUrl = "https://www.github.com/MagShadowLight/Software2",
                License = "MIT",
                CreatedAt = createdAtSoftware2,
                UpdatedAt = updatedAtSoftware2,
            },
            new Software()
            {
                Id = Software3Id,
                Name = "Software3",
                Slug = "software3",
                ShortDescription = "Short description for Software3",
                Description = "Description for Software3",
                SourceCodeUrl = "https://www.github.com/MagShadowLight/Software3",
                License = "MIT",
                CreatedAt = createdAtSoftware3,
                UpdatedAt = updatedAtSoftware3,
            }
            );
        context.Set<Screenshot>().AddRange(
            new Screenshot()
            {
                Id = Screenshot1Id,
                Path = "./Software1.png",
                Alt = "Software1 Screenshot",
                SoftwareId = Software1Id,
            },
            new Screenshot()
            {
                Id = Screenshot2Id,
                Path = "./Software2.png",
                Alt = "Software2 Screenshot",
                SoftwareId = Software2Id,
            },
            new Screenshot()
            {
                Id = Screenshot3Id,
                Path = "./Software3.png",
                Alt = "Software3 Screenshot",
                SoftwareId = Software3Id,
            }
            );
        context.Set<SoftwareVersion>().AddRange(
            new SoftwareVersion
                    {
                        Id = Version1Id,
                        VersionNumber = "1.0.3",
                        ReleaseNote = "<h2>Software1 v1.0.3</h2>\n<p><strong>Release Date:</strong> October 10, 2026</p>\n\n<p>\n    Software1 v1.0.3 is a maintenance update focused on improving\n    application stability, fixing reported issues, and introducing\n    several quality-of-life improvements.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>File Preview:</strong> Added support for previewing text files directly within the application.</li>\n    <li><strong>Recent Activity:</strong> Added a recent activity panel to help users track their latest actions.</li>\n    <li><strong>Export Settings:</strong> Users can now export application settings to a JSON file.</li>\n    <li><strong>Dark Mode:</strong> Introduced an experimental dark theme.</li>\n</ul>\n\n<h3>Improvements</h3>\n<ul>\n    <li>Improved application startup performance.</li>\n    <li>Reduced memory consumption when processing large files.</li>\n    <li>Updated the navigation menu for better usability.</li>\n    <li>Improved error messages to provide more helpful information.</li>\n    <li>Optimized database queries for faster data retrieval.</li>\n</ul>\n\n<h3>Bug Fixes</h3>\n<ul>\n    <li>Fixed an issue where the application could freeze when opening multiple files.</li>\n    <li>Fixed incorrect timestamps displayed in the activity history.</li>\n    <li>Resolved an issue where settings were not saved after restarting the application.</li>\n    <li>Fixed a layout issue affecting smaller screen resolutions.</li>\n    <li>Fixed an occasional crash when exporting data.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Dark Mode may not display correctly on certain older displays.</li>\n    <li>Exporting extremely large files may take longer than expected.</li>\n    <li>Recent Activity may occasionally display duplicate entries.</li>\n</ul>\n\n<h3>Installation</h3>\n<ol>\n    <li>Download Software1 v1.0.3 from the official distribution page.</li>\n    <li>Close any currently running instances of Software1.</li>\n    <li>Run the installer and follow the installation instructions.</li>\n    <li>Launch Software1 after installation completes.</li>\n</ol>\n\n<p>\n    <strong>Upgrade Recommendation:</strong>\n    Users running Software1 v1.0.0 through v1.0.2 are encouraged\n    to upgrade to v1.0.3.\n</p>\n",
                        ReleaseNotePath = "file/software1/v1-0-3/releasenote.md",
                        ReleaseDate = new DateTime(2026, 10, 10),
                        CreatedAt = createdAtVersion1,
                        SoftwareId = Software1Id,
                    },
                    new SoftwareVersion
                    {
                        Id = Version2Id,
                        VersionNumber = "2.0.1",
                        ReleaseNote = "<h2>Software2 v2.0.1</h2>\n<p><strong>Release Date:</strong> September 20, 2025</p>\n\n<p>\n    Software2 v2.0.1 introduces several improvements to the application's\n    performance, reliability, and user experience. This release also\n    addresses issues reported by users following the 2.0.0 release.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>Workspace Management:</strong> Added the ability to create, rename, and organize multiple workspaces.</li>\n    <li><strong>Quick Search:</strong> Introduced a global search feature for quickly locating files and records.</li>\n    <li><strong>Custom Themes:</strong> Added support for custom accent colors.</li>\n    <li><strong>Import Support:</strong> Added support for importing CSV and JSON files.</li>\n</ul>\n\n<h3>Improvements</h3>\n<ul>\n    <li>Redesigned the dashboard for improved navigation.</li>\n    <li>Improved application startup time by optimizing background initialization.</li>\n    <li>Reduced memory consumption when switching between workspaces.</li>\n    <li>Improved accessibility across menus and interactive components.</li>\n    <li>Updated the internal logging system to provide more detailed diagnostic information.</li>\n</ul>\n\n<h3>Bug Fixes</h3>\n<ul>\n    <li>Fixed an issue where workspace changes were not immediately reflected in the dashboard.</li>\n    <li>Resolved an error that occurred when importing CSV files containing empty columns.</li>\n    <li>Fixed incorrect sorting behavior in the file management panel.</li>\n    <li>Resolved an issue where application preferences could reset after an unexpected shutdown.</li>\n    <li>Fixed several minor UI rendering issues.</li>\n</ul>\n\n<h3>Security Updates</h3>\n<ul>\n    <li>Improved validation of imported file contents.</li>\n    <li>Updated internal dependencies to address known security vulnerabilities.</li>\n    <li>Improved session handling and authentication error reporting.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Custom themes may not immediately apply to certain legacy interface components.</li>\n    <li>Large CSV imports may temporarily affect application responsiveness.</li>\n    <li>Global Search currently does not include archived workspaces.</li>\n</ul>\n\n<h3>Upgrade Notes</h3>\n<ul>\n    <li>Users upgrading from Software2 v2.0.0 can install this update directly.</li>\n    <li>Existing workspace configurations will be preserved during the upgrade.</li>\n    <li>A backup of application data is recommended before upgrading.</li>\n</ul>\n\n<p>\n    <strong>Upgrade Recommendation:</strong>\n    All Software2 v2.0.0 users are encouraged to upgrade to v2.0.1\n    to benefit from the latest fixes and security improvements.\n</p>\n",
                        ReleaseNotePath = "file/software2/v2-0-1/releasenote.md",
                        ReleaseDate = new DateTime(2025, 9, 20),
                        CreatedAt = createdAtVersion2,
                        SoftwareId = Software2Id,
                    },
                    new SoftwareVersion
                    {
                        Id = Version3Id,
                        VersionNumber = "0.1.0",
                        ReleaseNote = "<h2>Software3 v0.1.0</h2>\n<p><strong>Release Date:</strong> October 20, 2026</p>\n\n<p>\n    We are pleased to announce the initial release of Software3 v0.1.0.\n    This release introduces the application's core functionality,\n    providing users with a foundation for managing projects, organizing\n    information, and customizing their workspace.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>Project Management:</strong> Added the ability to create, edit, and delete projects.</li>\n    <li><strong>Dashboard:</strong> Introduced a centralized dashboard for viewing project information and recent activity.</li>\n    <li><strong>File Management:</strong> Added basic file organization and management capabilities.</li>\n    <li><strong>User Preferences:</strong> Introduced configurable application settings.</li>\n    <li><strong>Search Functionality:</strong> Added basic keyword searching across projects and records.</li>\n    <li><strong>Data Export:</strong> Added support for exporting project information in JSON format.</li>\n</ul>\n\n<h3>Initial Features</h3>\n<ul>\n    <li>Implemented the initial application navigation system.</li>\n    <li>Added a basic user interface with responsive layout support.</li>\n    <li>Introduced local data storage for application information.</li>\n    <li>Added basic input validation for project creation and editing.</li>\n    <li>Implemented application logging for troubleshooting.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Search results may not update immediately after modifying existing records.</li>\n    <li>Large project collections may cause slower dashboard loading times.</li>\n    <li>Some interface elements may not display correctly on smaller screens.</li>\n    <li>Exported JSON files do not currently include user preferences.</li>\n    <li>Automatic backups are not currently supported.</li>\n</ul>\n\n<h3>Limitations</h3>\n<ul>\n    <li>Cloud synchronization is not available in this release.</li>\n    <li>Multiple-user collaboration is not currently supported.</li>\n    <li>Importing previously exported project data is not yet available.</li>\n</ul>\n\n<h3>Installation</h3>\n<ol>\n    <li>Download Software3 v0.1.0 from the official distribution page.</li>\n    <li>Run the installer and follow the installation instructions.</li>\n    <li>Launch Software3 after installation completes.</li>\n    <li>Configure your initial application preferences.</li>\n    <li>Create your first project to get started.</li>\n</ol>\n\n<p>\n    <strong>First Release:</strong>\n    Software3 v0.1.0 is the first publicly available version of the\n    application. Users are encouraged to report bugs and provide\n    feedback to help guide future development.\n</p>\n",
                        ReleaseNotePath = "file/software3/v0-1-0/releasenote.md",
                        ReleaseDate = new DateTime(2026, 10, 20),
                        CreatedAt = createdAtVersion3,
                        SoftwareId = Software3Id,
                    });
        context.Set<VersionFile>().AddRange(
            new VersionFile
            {
                Id = File1Id,
                SoftwareVersionId = Version1Id,
                FileSize = 100,
                FileName = "test.txt",
                FilePath = "file/software1/v1-0-3/test.txt",
                CheckSumPath = "file/software1/v1-0-3/checksum.txt",
                Platform = Platform.Linux
            },
            new VersionFile
            {
                Id = File2Id,
                SoftwareVersionId = Version2Id,
                FileSize = 500,
                FileName = "test2.txt",
                FilePath = "file/software2/v2-0-1/test2.txt",
                CheckSumPath = "file/software2/v2-0-1/checksum.txt",
                Platform = Platform.Windows
            },
            new VersionFile
            {
                Id = File3Id,
                SoftwareVersionId = Version3Id,
                FileSize = 100,
                FileName = "test3.txt",
                FilePath = "file/software3/v0-1-0/test3.txt",
                CheckSumPath = "file/software3/v0-1-0/checksum.txt",
                Platform = Platform.Android
            }
            );
        context.Set<SoftwareCategory>().AddRange(
            new SoftwareCategory()
            {
                SoftwareId = Software1Id,
                CategoryId = Category1Id,
            },
            new SoftwareCategory()
            {
                SoftwareId = Software2Id,
                CategoryId = Category2Id,
            },
            new SoftwareCategory()
            {
                SoftwareId = Software3Id,
                CategoryId = Category3Id,
            }
            );
        
        context.SaveChanges();
    }

    private static bool CheckDataExists(DbContext context)
    {
        if (!context.Set<Software>().Any() && 
            !context.Set<SoftwareVersion>().Any() && 
            !context.Set<VersionFile>().Any() && 
            !context.Set<SoftwareCategory>().Any() &&
            !context.Set<Screenshot>().Any() &&
            !context.Set<Category>().Any())
        {
            return false;
        }

        return true;
    }
}