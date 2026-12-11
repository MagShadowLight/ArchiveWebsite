using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class Temp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Screenshot",
                keyColumn: "Id",
                keyValue: new Guid("5b131ef2-cf3d-47ba-a2e0-207eb4d800da"));

            migrationBuilder.DeleteData(
                table: "Screenshot",
                keyColumn: "Id",
                keyValue: new Guid("a19291ba-0934-46f4-b7f0-162a643ce382"));

            migrationBuilder.DeleteData(
                table: "Screenshot",
                keyColumn: "Id",
                keyValue: new Guid("f319b968-8568-4644-99a1-64efebff646a"));

            migrationBuilder.DeleteData(
                table: "SoftwareCategory",
                keyColumns: new[] { "CategoryId", "SoftwareId" },
                keyValues: new object[] { new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"), new Guid("237bfa93-2625-4651-b227-01e15c3da197") });

            migrationBuilder.DeleteData(
                table: "SoftwareCategory",
                keyColumns: new[] { "CategoryId", "SoftwareId" },
                keyValues: new object[] { new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"), new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6") });

            migrationBuilder.DeleteData(
                table: "SoftwareCategory",
                keyColumns: new[] { "CategoryId", "SoftwareId" },
                keyValues: new object[] { new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"), new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4") });

            migrationBuilder.DeleteData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("2ed617b3-0d2f-419c-86c4-1e49cfb7cb62"));

            migrationBuilder.DeleteData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("36bdcac3-c96a-4e73-914a-1815afdcbdcc"));

            migrationBuilder.DeleteData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("6ca48e77-ea58-4436-909f-07716e42e8fe"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"));

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"));

            migrationBuilder.DeleteData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"));

            migrationBuilder.DeleteData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"));

            migrationBuilder.DeleteData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"));

            migrationBuilder.DeleteData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"));

            migrationBuilder.DeleteData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"));

            migrationBuilder.DeleteData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "BackgroundColor", "Description", "Name", "ParentCategoryId", "TextColor" },
                values: new object[,]
                {
                    { new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"), "#C98EED", "Description of Category2", "Category2", new Guid("00000000-0000-0000-0000-000000000000"), "#000000" },
                    { new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"), "#87007E", "Description of Category3", "Category3", new Guid("00000000-0000-0000-0000-000000000000"), "#000000" },
                    { new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"), "#0D21E0", "Description of Category1", "Category1", new Guid("00000000-0000-0000-0000-000000000000"), "#FFFFFF" }
                });

            migrationBuilder.InsertData(
                table: "Software",
                columns: new[] { "Id", "CreatedAt", "Description", "License", "Name", "ShortDescription", "Slug", "SourceCodeURL", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("237bfa93-2625-4651-b227-01e15c3da197"), new DateTime(2026, 11, 5, 15, 59, 58, 881, DateTimeKind.Local).AddTicks(6227), "Description for Software1", "MIT", "Software1", "Short description for Software1", "software1", "https://www.github.com/MagShadowLight/Software1", new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(6947) },
                    { new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"), new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7740), "Description for Software3", "MIT", "Software3", "Short description for Software3", "software3", "https://www.github.com/MagShadowLight/Software3", new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7742) },
                    { new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"), new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7734), "Description for Software2", "MIT", "Software2", "Short description for Software2", "software2", "https://www.github.com/MagShadowLight/Software2", new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7737) }
                });

            migrationBuilder.InsertData(
                table: "Screenshot",
                columns: new[] { "Id", "Alt", "Path", "SoftwareId" },
                values: new object[,]
                {
                    { new Guid("5b131ef2-cf3d-47ba-a2e0-207eb4d800da"), "Software3 Screenshot", "./Software3.png", new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6") },
                    { new Guid("a19291ba-0934-46f4-b7f0-162a643ce382"), "Software2 Screenshot", "./Software2.png", new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4") },
                    { new Guid("f319b968-8568-4644-99a1-64efebff646a"), "Software1 Screenshot", "./Software1.png", new Guid("237bfa93-2625-4651-b227-01e15c3da197") }
                });

            migrationBuilder.InsertData(
                table: "SoftwareCategory",
                columns: new[] { "CategoryId", "SoftwareId" },
                values: new object[,]
                {
                    { new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"), new Guid("237bfa93-2625-4651-b227-01e15c3da197") },
                    { new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"), new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6") },
                    { new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"), new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4") }
                });

            migrationBuilder.InsertData(
                table: "SoftwareVersion",
                columns: new[] { "Id", "CreatedAt", "ReleaseDate", "ReleaseNote", "ReleaseNotePath", "SoftwareId", "VersionNumber" },
                values: new object[,]
                {
                    { new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"), new DateTime(2026, 11, 5, 15, 59, 58, 889, DateTimeKind.Local).AddTicks(111), new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "<h2>Software2 v2.0.1</h2>\n<p><strong>Release Date:</strong> September 20, 2025</p>\n\n<p>\n    Software2 v2.0.1 introduces several improvements to the application's\n    performance, reliability, and user experience. This release also\n    addresses issues reported by users following the 2.0.0 release.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>Workspace Management:</strong> Added the ability to create, rename, and organize multiple workspaces.</li>\n    <li><strong>Quick Search:</strong> Introduced a global search feature for quickly locating files and records.</li>\n    <li><strong>Custom Themes:</strong> Added support for custom accent colors.</li>\n    <li><strong>Import Support:</strong> Added support for importing CSV and JSON files.</li>\n</ul>\n\n<h3>Improvements</h3>\n<ul>\n    <li>Redesigned the dashboard for improved navigation.</li>\n    <li>Improved application startup time by optimizing background initialization.</li>\n    <li>Reduced memory consumption when switching between workspaces.</li>\n    <li>Improved accessibility across menus and interactive components.</li>\n    <li>Updated the internal logging system to provide more detailed diagnostic information.</li>\n</ul>\n\n<h3>Bug Fixes</h3>\n<ul>\n    <li>Fixed an issue where workspace changes were not immediately reflected in the dashboard.</li>\n    <li>Resolved an error that occurred when importing CSV files containing empty columns.</li>\n    <li>Fixed incorrect sorting behavior in the file management panel.</li>\n    <li>Resolved an issue where application preferences could reset after an unexpected shutdown.</li>\n    <li>Fixed several minor UI rendering issues.</li>\n</ul>\n\n<h3>Security Updates</h3>\n<ul>\n    <li>Improved validation of imported file contents.</li>\n    <li>Updated internal dependencies to address known security vulnerabilities.</li>\n    <li>Improved session handling and authentication error reporting.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Custom themes may not immediately apply to certain legacy interface components.</li>\n    <li>Large CSV imports may temporarily affect application responsiveness.</li>\n    <li>Global Search currently does not include archived workspaces.</li>\n</ul>\n\n<h3>Upgrade Notes</h3>\n<ul>\n    <li>Users upgrading from Software2 v2.0.0 can install this update directly.</li>\n    <li>Existing workspace configurations will be preserved during the upgrade.</li>\n    <li>A backup of application data is recommended before upgrading.</li>\n</ul>\n\n<p>\n    <strong>Upgrade Recommendation:</strong>\n    All Software2 v2.0.0 users are encouraged to upgrade to v2.0.1\n    to benefit from the latest fixes and security improvements.\n</p>\n", "file/software2/v2-0-1/releasenote.md", new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"), "2.0.1" },
                    { new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"), new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(9726), new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "<h2>Software1 v1.0.3</h2>\n<p><strong>Release Date:</strong> October 10, 2026</p>\n\n<p>\n    Software1 v1.0.3 is a maintenance update focused on improving\n    application stability, fixing reported issues, and introducing\n    several quality-of-life improvements.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>File Preview:</strong> Added support for previewing text files directly within the application.</li>\n    <li><strong>Recent Activity:</strong> Added a recent activity panel to help users track their latest actions.</li>\n    <li><strong>Export Settings:</strong> Users can now export application settings to a JSON file.</li>\n    <li><strong>Dark Mode:</strong> Introduced an experimental dark theme.</li>\n</ul>\n\n<h3>Improvements</h3>\n<ul>\n    <li>Improved application startup performance.</li>\n    <li>Reduced memory consumption when processing large files.</li>\n    <li>Updated the navigation menu for better usability.</li>\n    <li>Improved error messages to provide more helpful information.</li>\n    <li>Optimized database queries for faster data retrieval.</li>\n</ul>\n\n<h3>Bug Fixes</h3>\n<ul>\n    <li>Fixed an issue where the application could freeze when opening multiple files.</li>\n    <li>Fixed incorrect timestamps displayed in the activity history.</li>\n    <li>Resolved an issue where settings were not saved after restarting the application.</li>\n    <li>Fixed a layout issue affecting smaller screen resolutions.</li>\n    <li>Fixed an occasional crash when exporting data.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Dark Mode may not display correctly on certain older displays.</li>\n    <li>Exporting extremely large files may take longer than expected.</li>\n    <li>Recent Activity may occasionally display duplicate entries.</li>\n</ul>\n\n<h3>Installation</h3>\n<ol>\n    <li>Download Software1 v1.0.3 from the official distribution page.</li>\n    <li>Close any currently running instances of Software1.</li>\n    <li>Run the installer and follow the installation instructions.</li>\n    <li>Launch Software1 after installation completes.</li>\n</ol>\n\n<p>\n    <strong>Upgrade Recommendation:</strong>\n    Users running Software1 v1.0.0 through v1.0.2 are encouraged\n    to upgrade to v1.0.3.\n</p>\n", "file/software1/v1-0-3/releasenote.md", new Guid("237bfa93-2625-4651-b227-01e15c3da197"), "1.0.3" },
                    { new Guid("ca7ed936-f26d-4415-b346-310115477482"), new DateTime(2026, 11, 5, 15, 59, 58, 889, DateTimeKind.Local).AddTicks(116), new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "<h2>Software3 v0.1.0</h2>\n<p><strong>Release Date:</strong> October 20, 2026</p>\n\n<p>\n    We are pleased to announce the initial release of Software3 v0.1.0.\n    This release introduces the application's core functionality,\n    providing users with a foundation for managing projects, organizing\n    information, and customizing their workspace.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>Project Management:</strong> Added the ability to create, edit, and delete projects.</li>\n    <li><strong>Dashboard:</strong> Introduced a centralized dashboard for viewing project information and recent activity.</li>\n    <li><strong>File Management:</strong> Added basic file organization and management capabilities.</li>\n    <li><strong>User Preferences:</strong> Introduced configurable application settings.</li>\n    <li><strong>Search Functionality:</strong> Added basic keyword searching across projects and records.</li>\n    <li><strong>Data Export:</strong> Added support for exporting project information in JSON format.</li>\n</ul>\n\n<h3>Initial Features</h3>\n<ul>\n    <li>Implemented the initial application navigation system.</li>\n    <li>Added a basic user interface with responsive layout support.</li>\n    <li>Introduced local data storage for application information.</li>\n    <li>Added basic input validation for project creation and editing.</li>\n    <li>Implemented application logging for troubleshooting.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Search results may not update immediately after modifying existing records.</li>\n    <li>Large project collections may cause slower dashboard loading times.</li>\n    <li>Some interface elements may not display correctly on smaller screens.</li>\n    <li>Exported JSON files do not currently include user preferences.</li>\n    <li>Automatic backups are not currently supported.</li>\n</ul>\n\n<h3>Limitations</h3>\n<ul>\n    <li>Cloud synchronization is not available in this release.</li>\n    <li>Multiple-user collaboration is not currently supported.</li>\n    <li>Importing previously exported project data is not yet available.</li>\n</ul>\n\n<h3>Installation</h3>\n<ol>\n    <li>Download Software3 v0.1.0 from the official distribution page.</li>\n    <li>Run the installer and follow the installation instructions.</li>\n    <li>Launch Software3 after installation completes.</li>\n    <li>Configure your initial application preferences.</li>\n    <li>Create your first project to get started.</li>\n</ol>\n\n<p>\n    <strong>First Release:</strong>\n    Software3 v0.1.0 is the first publicly available version of the\n    application. Users are encouraged to report bugs and provide\n    feedback to help guide future development.\n</p>\n", "file/software3/v0-1-0/releasenote.md", new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"), "0.1.0" }
                });

            migrationBuilder.InsertData(
                table: "VersionFile",
                columns: new[] { "Id", "CheckSumPath", "FileName", "FilePath", "FileSize", "Platform", "SoftwareVersionsId" },
                values: new object[,]
                {
                    { new Guid("2ed617b3-0d2f-419c-86c4-1e49cfb7cb62"), "file/software1/v1-0-3/checksum.txt", "test.txt", "file/software1/v1-0-3/test.txt", 100L, 1, new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa") },
                    { new Guid("36bdcac3-c96a-4e73-914a-1815afdcbdcc"), "file/software3/v0-1-0/checksum.txt", "test3.txt", "file/software3/v0-1-0/test3.txt", 100L, 3, new Guid("ca7ed936-f26d-4415-b346-310115477482") },
                    { new Guid("6ca48e77-ea58-4436-909f-07716e42e8fe"), "file/software2/v2-0-1/checksum.txt", "test2.txt", "file/software2/v2-0-1/test2.txt", 500L, 0, new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3") }
                });
        }
    }
}
