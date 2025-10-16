# PowerShell script to scaffold AthleteConnect solution

$basePath = "$(Get-Location)\AthleteConnect"
New-Item -ItemType Directory -Path $basePath -Force

# Creating structure for Application project
$projectPath = "$basePath\AthleteConnect.Application"
New-Item -ItemType Directory -Path $projectPath -Force
New-Item -ItemType Directory -Path $projectPath\Services -Force
Set-Content -Path $projectPath\Services\NotificationService.cs -Value "// Placeholder for NotificationService in Application"
New-Item -ItemType Directory -Path $projectPath\Models -Force
Set-Content -Path $projectPath\Models\NotificationModel.cs -Value "// Placeholder for NotificationModel in Application"
New-Item -ItemType Directory -Path $projectPath\DTOs -Force
Set-Content -Path $projectPath\DTOs\NotificationDto.cs -Value "// Placeholder for NotificationDto in Application"
New-Item -ItemType Directory -Path $projectPath\ChainOfResponsibility -Force
Set-Content -Path $projectPath\ChainOfResponsibility\ChainHandlerBase.cs -Value "// Placeholder for ChainHandlerBase in Application"

# Creating structure for Domain project
$projectPath = "$basePath\AthleteConnect.Domain"
New-Item -ItemType Directory -Path $projectPath -Force
New-Item -ItemType Directory -Path $projectPath\Services -Force
Set-Content -Path $projectPath\Services\NotificationService.cs -Value "// Placeholder for NotificationService in Domain"
New-Item -ItemType Directory -Path $projectPath\Models -Force
Set-Content -Path $projectPath\Models\NotificationModel.cs -Value "// Placeholder for NotificationModel in Domain"
New-Item -ItemType Directory -Path $projectPath\DTOs -Force
Set-Content -Path $projectPath\DTOs\NotificationDto.cs -Value "// Placeholder for NotificationDto in Domain"
New-Item -ItemType Directory -Path $projectPath\ChainOfResponsibility -Force
Set-Content -Path $projectPath\ChainOfResponsibility\ChainHandlerBase.cs -Value "// Placeholder for ChainHandlerBase in Domain"

# Creating structure for Infrastructure project
$projectPath = "$basePath\AthleteConnect.Infrastructure"
New-Item -ItemType Directory -Path $projectPath -Force
New-Item -ItemType Directory -Path $projectPath\Services -Force
Set-Content -Path $projectPath\Services\NotificationService.cs -Value "// Placeholder for NotificationService in Infrastructure"
New-Item -ItemType Directory -Path $projectPath\Models -Force
Set-Content -Path $projectPath\Models\NotificationModel.cs -Value "// Placeholder for NotificationModel in Infrastructure"
New-Item -ItemType Directory -Path $projectPath\DTOs -Force
Set-Content -Path $projectPath\DTOs\NotificationDto.cs -Value "// Placeholder for NotificationDto in Infrastructure"
New-Item -ItemType Directory -Path $projectPath\ChainOfResponsibility -Force
Set-Content -Path $projectPath\ChainOfResponsibility\ChainHandlerBase.cs -Value "// Placeholder for ChainHandlerBase in Infrastructure"

# Creating structure for Presentation project
$projectPath = "$basePath\AthleteConnect.Presentation"
New-Item -ItemType Directory -Path $projectPath -Force
New-Item -ItemType Directory -Path $projectPath\Services -Force
Set-Content -Path $projectPath\Services\NotificationService.cs -Value "// Placeholder for NotificationService in Presentation"
New-Item -ItemType Directory -Path $projectPath\Models -Force
Set-Content -Path $projectPath\Models\NotificationModel.cs -Value "// Placeholder for NotificationModel in Presentation"
New-Item -ItemType Directory -Path $projectPath\DTOs -Force
Set-Content -Path $projectPath\DTOs\NotificationDto.cs -Value "// Placeholder for NotificationDto in Presentation"
New-Item -ItemType Directory -Path $projectPath\ChainOfResponsibility -Force
Set-Content -Path $projectPath\ChainOfResponsibility\ChainHandlerBase.cs -Value "// Placeholder for ChainHandlerBase in Presentation"
