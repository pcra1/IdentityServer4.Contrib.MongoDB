<#
.SYNOPSIS
Restores the Cake tool and runs build.cake.

.PARAMETER Script
The build script to execute.
.PARAMETER Target
The build script target to run.
.PARAMETER Configuration
The build configuration to use.
.PARAMETER Verbosity
Specifies the amount of information to be displayed.
.PARAMETER WhatIf
Performs a dry run of the build script.
.PARAMETER ScriptArgs
Remaining arguments are passed to Cake.
#>

[CmdletBinding()]
Param(
    [string]$Script = "build.cake",
    [string]$Target = "Default",
    [ValidateSet("Release", "Debug")]
    [string]$Configuration = "Release",
    [ValidateSet("Quiet", "Minimal", "Normal", "Verbose", "Diagnostic")]
    [string]$Verbosity = "Normal",
    [Alias("DryRun","Noop")]
    [switch]$WhatIf,
    [Parameter(Position=0,Mandatory=$false,ValueFromRemainingArguments=$true)]
    [string[]]$ScriptArgs
)

$CakeArgs = @($Script, "--target=$Target", "--configuration=$Configuration", "--verbosity=$Verbosity")
if ($WhatIf.IsPresent) { $CakeArgs += "--dryrun" }
if ($ScriptArgs) { $CakeArgs += $ScriptArgs }

Push-Location $PSScriptRoot
try {
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    dotnet cake @CakeArgs
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
