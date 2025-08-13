<# 
  Analyze-ApiIncidentes.v2.ps1
  Uso:
    1) Set-ExecutionPolicy -Scope Process Bypass
    2) .\Analyze-ApiIncidentes.v2.ps1 -Build
#>

param(
  [string]$Root = ".",
  [string]$Out = "api-audit-report.txt",
  [switch]$Build
)

$ErrorActionPreference = "SilentlyContinue"

function Write-Section($title) {
  Add-Content -Path $Out -Value ""
  Add-Content -Path $Out -Value ("=" * 100)
  Add-Content -Path $Out -Value ("=  " + $title)
  Add-Content -Path $Out -Value ("=" * 100)
}

# limpiar reporte previo
if (Test-Path $Out) { Remove-Item $Out -Force }

Add-Content $Out ("API INCIDENTES - AUDITORÍA DE PROYECTO (V2)")
Add-Content $Out ("Fecha: {0:yyyy-MM-dd HH:mm:ss}" -f (Get-Date))
Add-Content $Out ("Raíz analizada: {0}" -f (Resolve-Path $Root))
Add-Content $Out ""

# -------------------------------------------------------------------
Write-Section "Entorno .NET (dotnet --info)"
try {
  $dotnetInfo = (& dotnet --info) 2>&1
  Add-Content $Out $dotnetInfo
} catch {
  Add-Content $Out "No se pudo ejecutar 'dotnet --info'."
}

# -------------------------------------------------------------------
Write-Section "Solución/Proyectos (.sln / .csproj encontrados)"
Get-ChildItem -Path $Root -Recurse -Include *.sln,*.csproj |
  ForEach-Object { Add-Content $Out $_.FullName }

# -------------------------------------------------------------------
Write-Section "Paquetes NuGet por proyecto"
Get-ChildItem -Path $Root -Recurse -Include *.csproj | ForEach-Object {
  Add-Content $Out ""
  Add-Content $Out ("[Proyecto] " + $_.FullName)
  try {
    $xml = [xml](Get-Content $_.FullName)
    $refs = $xml.Project.ItemGroup.PackageReference
    if ($refs) {
      $refs | ForEach-Object {
        Add-Content $Out (" - {0} ({1})" -f $_.Include, $_.Version)
      }
    } else {
      Add-Content $Out " - (Sin PackageReference)"
    }
  } catch {
    Add-Content $Out " - (No se pudo leer el csproj)"
  }
}

# -------------------------------------------------------------------
Write-Section "Árbol de directorios (solo .cs, .json, .sql)"
Get-ChildItem -Path $Root -Recurse -Include *.cs,*.json,*.sql |
  Sort-Object FullName |
  ForEach-Object {
    $rel = $_.FullName.Replace((Resolve-Path $Root), ".")
    Add-Content $Out $rel
  }

# -------------------------------------------------------------------
Write-Section "Namespaces y tipos (clases / interfaces) detectados"
$typesFound = @()
$currNs = ""
Get-ChildItem -Path $Root -Recurse -Include *.cs | ForEach-Object {
  $file = $_.FullName
  $lines = Get-Content $file -Raw -ErrorAction SilentlyContinue -Encoding UTF8
  if (-not $lines) { return }
  foreach ($line in ($lines -split "`r?`n")) {
    if ($line -match '^\s*namespace\s+(.+)$') {
      $currNs = $Matches[1].Trim()
    } elseif ($line -match '^\s*(public|internal)?\s*(partial\s+)?(class|interface)\s+([A-Za-z_][A-Za-z0-9_]*)') {
      $kind = $Matches[3]; $name = $Matches[4]
      $typesFound += [PSCustomObject]@{ Namespace=$currNs; Name=$name; Kind=$kind; File=$file }
      Add-Content $Out ("{0} :: {1} ({2}) :: {3}" -f $currNs, $name, $kind, $file)
    }
  }
}

# -------------------------------------------------------------------
Write-Section "Clases/Interfaces duplicadas por nombre"
$dups = $typesFound | Group-Object Name | Where-Object { $_.Count -gt 1 }
if ($dups) {
  foreach ($g in $dups) {
    Add-Content $Out ("DUPLICADO: {0}" -f $g.Name)
    $g.Group | ForEach-Object { Add-Content $Out ("  - " + $_.File) }
  }
} else {
  Add-Content $Out "No se detectaron tipos duplicados."
}

# -------------------------------------------------------------------
Write-Section "Program.cs – Usings y registros de DI esperados (búsqueda textual)"
$program = Get-ChildItem -Path $Root -Recurse -Include Program.cs | Select-Object -First 1
if ($program) {
  Add-Content $Out ("Archivo: " + $program.FullName)
  $progText = Get-Content $program.FullName -Raw -Encoding UTF8

  $checks = @(
    'using ApiIncidentes.Services.Interfaces',
    'using ApiIncidentes.Repositories.Interfaces',
    'builder.Services.AddScoped<IIncidenteService, IncidenteService>',
    'builder.Services.AddScoped<IIncidenteRepository, IncidenteRepository>',
    'builder.Services.AddSingleton<IMySqlConnectionFactory, MySqlConnectionFactory>',
    'AddSwaggerGen',
    'AddEndpointsApiExplorer'
  )

  foreach ($c in $checks) {
    $found = $progText -like "*$c*"
    Add-Content $Out (("{0} {1}" -f ($(if($found){"[OK]"}else{"[FALTA]"}), $c)))
  }
} else {
  Add-Content $Out "Program.cs no encontrado."
}

# -------------------------------------------------------------------
Write-Section "Búsqueda de SPs y SQL relevantes en código"
$patterns = @("SP_PrimerGuardado","SP_GenerarFolio","ExecuteAsync","ExecuteScalar","LAST_INSERT_ID","UPDATE incidentes SET folio")
Get-ChildItem -Path $Root -Recurse -Include *.cs,*.sql | ForEach-Object {
  $file = $_.FullName
  $text = Get-Content $file -Raw -ErrorAction SilentlyContinue -Encoding UTF8
  if (-not $text) { return }
  foreach ($p in $patterns) {
    if ($text -like "*$p*") {
      Add-Content $Out ("{0} :: {1}" -f $file, $p)
    }
  }
}

# -------------------------------------------------------------------
Write-Section "appsettings.json – ConnectionStrings"
Get-ChildItem -Path $Root -Recurse -Include appsettings*.json | ForEach-Object {
  Add-Content $Out ("Archivo: " + $_.FullName)
  try {
    $json = Get-Content $_.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    $conn = $json.ConnectionStrings
    if ($conn) {
      $conn.PSObject.Properties | ForEach-Object {
        Add-Content $Out (" - {0}: {1}" -f $_.Name, $_.Value)
      }
    } else {
      Add-Content $Out " - (Sin ConnectionStrings)"
    }
  } catch {
    Add-Content $Out " - (No se pudo leer JSON)"
  }
}

# -------------------------------------------------------------------
if ($Build) {
  Write-Section "Compilación (dotnet clean / restore / build)"
  try {
    $clean = (& dotnet clean) 2>&1
    Add-Content $Out $clean
    $restore = (& dotnet restore) 2>&1
    Add-Content $Out $restore
    $build = (& dotnet build -v minimal) 2>&1
    Add-Content $Out $build
  } catch {
    Add-Content $Out "Error al ejecutar build."
  }
}

# -------------------------------------------------------------------
Write-Section "Resumen rápido de problemas potenciales"
$problems = @()

if ($dups) { $problems += "Hay clases/interfaces DUPLICADAS. Revisa la sección anterior." }

if ($program) {
  foreach ($c in $checks) {
    if (-not ($progText -like "*$c*")) { $problems += ("Falta en Program.cs: {0}" -f $c) }
  }
}

if ($problems.Count -eq 0) {
  Add-Content $Out "No se detectaron problemas evidentes en esta auditoría."
} else {
  $problems | ForEach-Object { Add-Content $Out (" - " + $_) }
}

Add-Content $Out ""
Add-Content $Out ">>> FIN DEL REPORTE: $Out"

Write-Host ""
Write-Host ("Reporte generado: {0}" -f (Resolve-Path $Out).Path)
Write-Host "Ábrelo y pégame aquí la sección 'Resumen rápido de problemas potenciales' y cualquier [FALTA] / DUPLICADO."
