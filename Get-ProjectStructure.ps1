<#
.SYNOPSIS
    Generates a clean, production-ready project tree for a .NET solution.
.DESCRIPTION
    Recursively lists folders and files from the current directory,
    excluding common build and IDE artifacts, and outputs a tree-style
    structure to project-structure.txt.
#>

# Ensure we start in the script's directory
Set-Location -Path (Split-Path -Parent $MyInvocation.MyCommand.Path)

# Root path for the project
$root = Get-Location

# Folders to exclude (exact names)
$excludeDirs = @('bin', 'obj', '.git', '.vs', 'node_modules', 'TestResults')

function Show-Tree {
    param (
        [string]$Path,
        [string]$Indent = ''
    )

    # Get children, excluding unwanted directories
    $children = Get-ChildItem -LiteralPath $Path -Force |
        Where-Object { -not ($excludeDirs -contains $_.Name) } |
        Sort-Object { -not $_.PSIsContainer }, Name

    foreach ($child in $children) {
        Write-Output "$Indent+-- $($child.Name)"
        if ($child.PSIsContainer) {
            Show-Tree -Path $child.FullName -Indent "$Indent|   "
        }
    }
}

# Output file path
$outputFile = Join-Path $root "project-structure.txt"

# Generate tree and save to file
Show-Tree -Path $root | Out-File -FilePath $outputFile -Encoding utf8

Write-Host "✅ Project structure saved to $outputFile"
