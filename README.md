# EnterprisePOS Single-File Publish Project

This project is prepared to produce a single-file, self-contained executable (EnterprisePOS.exe) via Visual Studio Publish.

Steps to produce the single EXE:
1. Open this folder in Visual Studio 2022/2023.
2. Restore NuGet packages (Right-click project -> Restore NuGet Packages).
3. Open **Publish** (Right-click project -> Publish...). Select the `SingleFile` profile or open `Properties/PublishProfiles/SingleFile.pubxml`.
4. Click **Publish**. Visual Studio will run the publish profile and generate the single EXE at:
   `bin\Release\SingleFile\win-x64\publish\EnterprisePOS.exe`
5. If you embedded resources (appsettings/db) via Resources, they will be created on first run.
Notes:
- The publish is configured as self-contained (win-x64) and may produce a large EXE (100+ MB).
- To produce x86 as well, create another publish profile with RuntimeIdentifier win-x86.