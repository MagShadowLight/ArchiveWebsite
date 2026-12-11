using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class AddedReleaseNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReleaseNote",
                table: "SoftwareVersion",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 992, DateTimeKind.Local).AddTicks(9800), new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4087), new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4088) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4082), new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4084) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                columns: new[] { "CreatedAt", "ReleaseNote" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(6058), "<h2>Software2 v2.0.1</h2>\n<p><strong>Release Date:</strong> September 20, 2025</p>\n\n<p>\n    Software2 v2.0.1 introduces several improvements to the application's\n    performance, reliability, and user experience. This release also\n    addresses issues reported by users following the 2.0.0 release.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>Workspace Management:</strong> Added the ability to create, rename, and organize multiple workspaces.</li>\n    <li><strong>Quick Search:</strong> Introduced a global search feature for quickly locating files and records.</li>\n    <li><strong>Custom Themes:</strong> Added support for custom accent colors.</li>\n    <li><strong>Import Support:</strong> Added support for importing CSV and JSON files.</li>\n</ul>\n\n<h3>Improvements</h3>\n<ul>\n    <li>Redesigned the dashboard for improved navigation.</li>\n    <li>Improved application startup time by optimizing background initialization.</li>\n    <li>Reduced memory consumption when switching between workspaces.</li>\n    <li>Improved accessibility across menus and interactive components.</li>\n    <li>Updated the internal logging system to provide more detailed diagnostic information.</li>\n</ul>\n\n<h3>Bug Fixes</h3>\n<ul>\n    <li>Fixed an issue where workspace changes were not immediately reflected in the dashboard.</li>\n    <li>Resolved an error that occurred when importing CSV files containing empty columns.</li>\n    <li>Fixed incorrect sorting behavior in the file management panel.</li>\n    <li>Resolved an issue where application preferences could reset after an unexpected shutdown.</li>\n    <li>Fixed several minor UI rendering issues.</li>\n</ul>\n\n<h3>Security Updates</h3>\n<ul>\n    <li>Improved validation of imported file contents.</li>\n    <li>Updated internal dependencies to address known security vulnerabilities.</li>\n    <li>Improved session handling and authentication error reporting.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Custom themes may not immediately apply to certain legacy interface components.</li>\n    <li>Large CSV imports may temporarily affect application responsiveness.</li>\n    <li>Global Search currently does not include archived workspaces.</li>\n</ul>\n\n<h3>Upgrade Notes</h3>\n<ul>\n    <li>Users upgrading from Software2 v2.0.0 can install this update directly.</li>\n    <li>Existing workspace configurations will be preserved during the upgrade.</li>\n    <li>A backup of application data is recommended before upgrading.</li>\n</ul>\n\n<p>\n    <strong>Upgrade Recommendation:</strong>\n    All Software2 v2.0.0 users are encouraged to upgrade to v2.0.1\n    to benefit from the latest fixes and security improvements.\n</p>\n" });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                columns: new[] { "CreatedAt", "ReleaseNote" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(5730), "<h2>Software1 v1.0.3</h2>\n<p><strong>Release Date:</strong> October 10, 2026</p>\n\n<p>\n    Software1 v1.0.3 is a maintenance update focused on improving\n    application stability, fixing reported issues, and introducing\n    several quality-of-life improvements.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>File Preview:</strong> Added support for previewing text files directly within the application.</li>\n    <li><strong>Recent Activity:</strong> Added a recent activity panel to help users track their latest actions.</li>\n    <li><strong>Export Settings:</strong> Users can now export application settings to a JSON file.</li>\n    <li><strong>Dark Mode:</strong> Introduced an experimental dark theme.</li>\n</ul>\n\n<h3>Improvements</h3>\n<ul>\n    <li>Improved application startup performance.</li>\n    <li>Reduced memory consumption when processing large files.</li>\n    <li>Updated the navigation menu for better usability.</li>\n    <li>Improved error messages to provide more helpful information.</li>\n    <li>Optimized database queries for faster data retrieval.</li>\n</ul>\n\n<h3>Bug Fixes</h3>\n<ul>\n    <li>Fixed an issue where the application could freeze when opening multiple files.</li>\n    <li>Fixed incorrect timestamps displayed in the activity history.</li>\n    <li>Resolved an issue where settings were not saved after restarting the application.</li>\n    <li>Fixed a layout issue affecting smaller screen resolutions.</li>\n    <li>Fixed an occasional crash when exporting data.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Dark Mode may not display correctly on certain older displays.</li>\n    <li>Exporting extremely large files may take longer than expected.</li>\n    <li>Recent Activity may occasionally display duplicate entries.</li>\n</ul>\n\n<h3>Installation</h3>\n<ol>\n    <li>Download Software1 v1.0.3 from the official distribution page.</li>\n    <li>Close any currently running instances of Software1.</li>\n    <li>Run the installer and follow the installation instructions.</li>\n    <li>Launch Software1 after installation completes.</li>\n</ol>\n\n<p>\n    <strong>Upgrade Recommendation:</strong>\n    Users running Software1 v1.0.0 through v1.0.2 are encouraged\n    to upgrade to v1.0.3.\n</p>\n" });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                columns: new[] { "CreatedAt", "ReleaseNote" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(6062), "<h2>Software3 v0.1.0</h2>\n<p><strong>Release Date:</strong> October 20, 2026</p>\n\n<p>\n    We are pleased to announce the initial release of Software3 v0.1.0.\n    This release introduces the application's core functionality,\n    providing users with a foundation for managing projects, organizing\n    information, and customizing their workspace.\n</p>\n\n<h3>New Features</h3>\n<ul>\n    <li><strong>Project Management:</strong> Added the ability to create, edit, and delete projects.</li>\n    <li><strong>Dashboard:</strong> Introduced a centralized dashboard for viewing project information and recent activity.</li>\n    <li><strong>File Management:</strong> Added basic file organization and management capabilities.</li>\n    <li><strong>User Preferences:</strong> Introduced configurable application settings.</li>\n    <li><strong>Search Functionality:</strong> Added basic keyword searching across projects and records.</li>\n    <li><strong>Data Export:</strong> Added support for exporting project information in JSON format.</li>\n</ul>\n\n<h3>Initial Features</h3>\n<ul>\n    <li>Implemented the initial application navigation system.</li>\n    <li>Added a basic user interface with responsive layout support.</li>\n    <li>Introduced local data storage for application information.</li>\n    <li>Added basic input validation for project creation and editing.</li>\n    <li>Implemented application logging for troubleshooting.</li>\n</ul>\n\n<h3>Known Issues</h3>\n<ul>\n    <li>Search results may not update immediately after modifying existing records.</li>\n    <li>Large project collections may cause slower dashboard loading times.</li>\n    <li>Some interface elements may not display correctly on smaller screens.</li>\n    <li>Exported JSON files do not currently include user preferences.</li>\n    <li>Automatic backups are not currently supported.</li>\n</ul>\n\n<h3>Limitations</h3>\n<ul>\n    <li>Cloud synchronization is not available in this release.</li>\n    <li>Multiple-user collaboration is not currently supported.</li>\n    <li>Importing previously exported project data is not yet available.</li>\n</ul>\n\n<h3>Installation</h3>\n<ol>\n    <li>Download Software3 v0.1.0 from the official distribution page.</li>\n    <li>Run the installer and follow the installation instructions.</li>\n    <li>Launch Software3 after installation completes.</li>\n    <li>Configure your initial application preferences.</li>\n    <li>Create your first project to get started.</li>\n</ol>\n\n<p>\n    <strong>First Release:</strong>\n    Software3 v0.1.0 is the first publicly available version of the\n    application. Users are encouraged to report bugs and provide\n    feedback to help guide future development.\n</p>\n" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReleaseNote",
                table: "SoftwareVersion");

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 13, 30, 25, 70, DateTimeKind.Local).AddTicks(2410), new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(4612) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5494), new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5496) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5487), new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5492) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(7915));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(7523));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(7919));
        }
    }
}
