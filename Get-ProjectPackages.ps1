param(
    [string]$SolutionRoot = "."
)

Write-Host "Scanning for project packages under $SolutionRoot..."

# Find all .csproj files
$projects = Get-ChildItem -Path $SolutionRoot -Recurse -Filter *.csproj

$allPackages = @()

foreach ($proj in $projects) {
    [xml]$xml = Get-Content $proj.FullName
    $packageRefs = $xml.Project.ItemGroup.PackageReference
    foreach ($pkg in $packageRefs) {
        $allPackages += [PSCustomObject]@{
            Project = $proj.BaseName
            Package = $pkg.Include
            Version = $pkg.Version
        }
    }
}

# Group by package to see all versions in use
$allPackages |
    Sort-Object Package, Version |
    Format-Table -AutoSize

# Optionally export to CSV for auditing
$allPackages | Export-Csv -Path "packages.csv" -NoTypeInformation
